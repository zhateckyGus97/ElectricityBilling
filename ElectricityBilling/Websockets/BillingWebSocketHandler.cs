using ElectricityBilling.Contracts;
using ElectricityBilling.Services;
using Npgsql;
using System.Globalization;
using System.Net.WebSockets;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace ElectricityBilling.Websockets
{
    public sealed class BillingWebSocketHandler
    {
        private readonly BillingService _billingService;
        private readonly ILogger<BillingWebSocketHandler> _logger;

        private const int BufferSize = 4096;
        private const int MaxMessageSize = 16 * 1024;

        private static readonly JsonSerializerOptions JsonOptions = new(
        JsonSerializerDefaults.Web)
        {
            Encoder = JavaScriptEncoder.Create(
            UnicodeRanges.BasicLatin,
            UnicodeRanges.Cyrillic)
        };

        public BillingWebSocketHandler(BillingService billingService, ILogger<BillingWebSocketHandler> logger)
        {
            _billingService = billingService;
            _logger = logger;
        }

        public async Task HandleAsync(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            _logger.LogInformation("WebSocket connection established.");

            var cancellationToken = context.RequestAborted;
            var buffer = new byte[BufferSize];

            try
            {
                while (webSocket.State == WebSocketState.Open)
                {
                    using var message = new MemoryStream();

                    WebSocketReceiveResult receiveResult;

                    do
                    {
                        receiveResult = await webSocket.ReceiveAsync(
                            new ArraySegment<byte>(buffer),
                            cancellationToken
                        );

                        if (receiveResult.MessageType == WebSocketMessageType.Close)
                        {
                            await webSocket.CloseAsync(
                                WebSocketCloseStatus.NormalClosure,
                                null,
                                cancellationToken
                            );

                            return;
                        }

                        if (receiveResult.MessageType != WebSocketMessageType.Text)
                        {
                            await webSocket.CloseOutputAsync(
                                WebSocketCloseStatus.InvalidMessageType,
                                "Only text messages are supported.",
                                cancellationToken
                            );

                            return;
                        }

                        if (message.Length + receiveResult.Count > MaxMessageSize)
                        {
                            await webSocket.CloseOutputAsync(
                                WebSocketCloseStatus.MessageTooBig,
                                "Message is too large.",
                                cancellationToken
                            );

                            return;
                        }

                        message.Write(buffer, 0, receiveResult.Count);

                    } while (!receiveResult.EndOfMessage);

                    var response = await ProcessMessageAsync(
                        message.ToArray(),
                        cancellationToken
                    );

                    byte[] responseBytes = JsonSerializer.SerializeToUtf8Bytes(
                        response,
                        response.GetType(),
                        JsonOptions
                    );

                    await webSocket.SendAsync(
                        new ArraySegment<byte>(responseBytes),
                        WebSocketMessageType.Text,
                        true,
                        cancellationToken
                    );
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                _logger.LogDebug("WebSocket operation cancelled.");
            }
            catch (WebSocketException ex)
            {
                _logger.LogWarning(ex, "WebSocket connection interrupted.");
            }
            finally
            {
                _logger.LogInformation("WebSocket connection closed.");
            }
        }

        private async Task<object> ProcessMessageAsync(
            byte[] message,
            CancellationToken cancellationToken)
        {
            BillingRequest? request;

            try
            {
                request = JsonSerializer.Deserialize<BillingRequest>(
                    message,
                    JsonOptions
                );
            }
            catch (JsonException)
            {
                return new ErrorResponse
                {
                    ErrorCode = "INVALID_JSON",
                    Message = "Некорректный формат JSON."
                };
            }

            if (request is null || string.IsNullOrWhiteSpace(request.AccountNumber))
            {
                return new ErrorResponse
                {
                    ErrorCode = "INVALID_ACCOUNT_NUMBER",
                    Message = "Не указан номер лицевого счёта."
                };
            }

            if (!TryParsePeriod(request.StartPeriod, out var startPeriod) ||
                !TryParsePeriod(request.EndPeriod, out var endPeriod) ||
                startPeriod >= endPeriod)
            {
                return new ErrorResponse
                {
                    ErrorCode = "INVALID_PERIOD",
                    Message = "Некорректный расчётный период."
                };
            }

            try
            {
                var response = await _billingService.CalculateAsync(
                request.AccountNumber,
                startPeriod,
                endPeriod,
                cancellationToken
            );

                if (response is null)
                {
                    return new ErrorResponse
                    {
                        ErrorCode = "BILLING_DATA_NOT_FOUND",
                        Message = "Данные для расчёта не найдены."
                    };
                }

                return response;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NpgsqlException ex)
            {
                _logger.LogError(ex, "Database operation failed.");

                return new ErrorResponse
                {
                    ErrorCode = "DATABASE_ERROR",
                    Message = "Ошибка при обращении к базе данных."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected billing calculation error.");

                return new ErrorResponse
                {
                    ErrorCode = "INTERNAL_ERROR",
                    Message = "Внутренняя ошибка сервера."
                };
            }
        }

        private static bool TryParsePeriod(
            string? value,
            out DateOnly period)
        {
            return DateOnly.TryParseExact(
                $"{value}-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out period
            );
        }
    }
}
