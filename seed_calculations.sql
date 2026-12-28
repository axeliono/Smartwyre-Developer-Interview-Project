BEGIN;

truncate rebate_calculations;

INSERT INTO rebate_calculations (rebate_identifier, product_identifier, rebate_calculation_incentive, amount, created_at)
SELECT r.rebate_identifier,
       p.product_identifier,
       r.incentive_type,
       round(CASE r.incentive_type
           WHEN 'FixedRateRebate' THEN p.price * r.percentage * (random() * 50 + 1)::numeric
           WHEN 'AmountPerUom'    THEN r.amount * (random() * 50 + 1)::numeric
           WHEN 'FixedCashAmount' THEN r.amount
       END, 2) AS amount,
       now() - random() * interval '730 days' AS created_at
FROM rebates r
JOIN product_incentives pin ON pin.product_incentive = r.incentive_type
JOIN products p ON p.id = pin.product_id
WHERE random() < 0.02;

COMMIT;

ANALYZE rebate_calculations;