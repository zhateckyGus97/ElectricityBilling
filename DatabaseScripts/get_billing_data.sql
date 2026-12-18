CREATE OR REPLACE FUNCTION testrsch.get_billing_data(
    param_account_number TEXT,
    param_start_period DATE,
    param_end_period DATE
)
RETURNS TABLE(
    account_number TEXT,
    address TEXT,
    apartment_cost NUMERIC,
    total_apartments_cost NUMERIC,
    apartment_count BIGINT,
    house_start_reading NUMERIC,
    house_end_reading NUMERIC,
    tariff_value NUMERIC
)
AS $$
	SELECT
    apartment."Номер Лицевого",
    apartment."Адрес",

    testrsch.get_apartment_cost(
        apartment."Номер Лицевого",
        param_start_period,
        param_end_period
    ),

    testrsch.get_total_apartments_cost(
        house."Ид Лицевого",
        param_start_period,
        param_end_period
    ),

    (
        SELECT COUNT(*)
        FROM testrsch."Лицевые Счета" ls
        WHERE ls."Ид Лицевого Дома" = house."Ид Лицевого"
            AND ls."Тип Лицевого" = 1
    ),

    p_start."Показания",
    p_end."Показания",
    t."Ставка"

	FROM testrsch."Лицевые Счета" apartment
	JOIN testrsch."Лицевые Счета" house
	    ON apartment."Ид Лицевого Дома" = house."Ид Лицевого"
	    AND house."Тип Лицевого" = 0
	JOIN testrsch."Показания" p_start
	    ON house."Ид Лицевого" = p_start."Ид Лицевого"
	    AND p_start."Дата" >= param_start_period
	    AND p_start."Дата" < param_start_period + INTERVAL '1 month'
	JOIN testrsch."Показания" p_end
	    ON house."Ид Лицевого" = p_end."Ид Лицевого"
	    AND p_end."Дата" >= param_end_period
	    AND p_end."Дата" < param_end_period + INTERVAL '1 month'
	JOIN testrsch."Тарифы" t
	    ON house."Ид Тарифа" = t."Ид Тарифа"
	WHERE apartment."Номер Лицевого" = param_account_number
	    AND apartment."Тип Лицевого" = 1;
		
$$ LANGUAGE SQL;