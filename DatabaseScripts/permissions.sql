CREATE ROLE electricity_billing
WITH
    LOGIN
    PASSWORD 'ПАРОЛЬ'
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