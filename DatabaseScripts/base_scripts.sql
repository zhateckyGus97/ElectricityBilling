SELECT testrsch.get_apartment_cost(
    (
        SELECT "Номер Лицевого"
        FROM testrsch."Лицевые Счета"
        WHERE "Адрес" = 'ул. Ленина, 1, кв. 1'
    ),
    '2026-02-01',
    '2026-03-01'
);

SELECT testrsch.get_total_apartments_cost(
    1,
    '2026-02-01',
    '2026-03-01'
);

SELECT *
FROM testrsch.get_billing_data(
    (
        SELECT "Номер Лицевого"
        FROM testrsch."Лицевые Счета"
        WHERE "Адрес" = 'ул. Ленина, 1, кв. 1'
    ),
    '2026-02-01',
    '2026-03-01'
);