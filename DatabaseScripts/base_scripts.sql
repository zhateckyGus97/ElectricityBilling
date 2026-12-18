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



SELECT * FROM testrsch."Тип Лицевого";
SELECT * FROM testrsch."Тарифы";
SELECT * FROM testrsch."Лицевые Счета";
SELECT * FROM testrsch."Показания";



CREATE ROLE electricity_billing
WITH
    LOGIN
    PASSWORD 'electricity_billing01'
    NOSUPERUSER
    NOCREATEDB
    NOCREATEROLE
    NOREPLICATION
    NOBYPASSRLS;

GRANT CONNECT ON DATABASE test_db
TO electricity_billing;

GRANT USAGE ON SCHEMA testrsch
TO electricity_billing;

GRANT SELECT ON TABLE
    testrsch."Лицевые Счета",
    testrsch."Показания",
    testrsch."Тарифы"
TO electricity_billing;

GRANT EXECUTE ON FUNCTION
    testrsch.get_apartment_cost(TEXT, DATE, DATE),
    testrsch.get_total_apartments_cost(INTEGER, DATE, DATE),
    testrsch.get_billing_data(TEXT, DATE, DATE)
TO electricity_billing;