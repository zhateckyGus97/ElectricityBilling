CREATE OR REPLACE FUNCTION testrsch.get_apartment_cost(param_account_number TEXT, param_start_period DATE, param_end_period DATE)
RETURNS NUMERIC
AS $$
	SELECT (p_end."Показания" - p_start."Показания") * t."Ставка"
	FROM testrsch."Лицевые Счета" ls
	JOIN testrsch."Показания" p_start
		ON ls."Ид Лицевого" = p_start."Ид Лицевого"
	    AND p_start."Дата" >= param_start_period
	    AND p_start."Дата" < param_start_period + INTERVAL '1 month'
	JOIN testrsch."Показания" p_end
		ON ls."Ид Лицевого" = p_end."Ид Лицевого"
	    AND p_end."Дата" >= param_end_period
	    AND p_end."Дата" < param_end_period + INTERVAL '1 month'
	JOIN testrsch."Тарифы" t ON ls."Ид Тарифа" = t."Ид Тарифа"
	WHERE ls."Номер Лицевого" = param_account_number AND ls."Тип Лицевого" = 1
$$ LANGUAGE SQL;