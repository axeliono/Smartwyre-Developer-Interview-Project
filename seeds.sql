BEGIN;

TRUNCATE products, rebates RESTART IDENTITY CASCADE;

INSERT INTO incentive_types VALUES ('FixedRateRebate'), ('AmountPerUom'), ('FixedCashAmount') ON CONFLICT DO NOTHING;

INSERT INTO units_of_measure VALUES ('eaches'), ('tons') ON CONFLICT DO NOTHING;

--insert products
INSERT INTO PRODUCTS (price, uom)
SELECT round((random() * 100 + 1)::numeric, 2), t.uom
from (
		SELECT (ARRAY['eaches', 'tons'])[1 + floor(random() * 2)::int] AS uom
		FROM generate_series(1,10000)
	) AS t;

--insert valid incentives for products in join table
INSERT INTO product_incentives (product_id, incentive_type)
SELECT p.id, i.incentive_type
from products p
cross join incentive_types i
where random() < 0.5;

--insert rebates
INSERT INTO rebates (incentive_type, amount, percentage)
SELECT t.incentive_type, 
	CASE 
		WHEN t.incentive_type in ('AmountPerUom','FixedCashAmount') THEN round((random() * 100 + 10)::numeric, 2)
		WHEN t.incentive_type = 'FixedRateRebate' then 0
	END,
	CASE
		WHEN t.incentive_type = 'FixedRateRebate' THEN round((random() * .65 + .1)::numeric, 2)
		WHEN t.incentive_type in ('AmountPerUom','FixedCashAmount') THEN 0
	END
FROM (
    SELECT r.names[1 + floor(random() * cardinality(r.names))::int] AS incentive_type
    FROM generate_series(1, 10000)
    CROSS JOIN (SELECT array_agg(incentive_type) AS names FROM incentive_types) AS r
) AS t;

COMMIT;

ANALYZE;