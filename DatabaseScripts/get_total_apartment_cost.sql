CREATE OR REPLACE FUNCTION testrsch.get_total_apartments_cost(
    param_house_id INTEGER,
    param_start_period DATE,
    param_end_period DATE
)
RETURNS NUMERIC
AS $$
	SELECT SUM(
	    testrsch.get_apartment_cost(
	        ls."Номер Лицевого",
	        param_start_period,
	        param_end_period
	    )
	)
	FROM testrsch."Лицевые Счета" ls
	WHERE ls."Ид Лицевого Дома" = param_house_id
	    AND ls."Тип Лицевого" = 1;
$$ LANGUAGE SQL;