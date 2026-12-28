BEGIN;

CREATE TABLE incentive_types(
    incentive_name text PRIMARY KEY
);

CREATE TABLE units_of_measure(
    unit_of_measure text PRIMARY KEY
);

CREATE TABLE rebates (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    rebate_identifier uuid NOT NULL DEFAULT uuidv7() UNIQUE,
    incentive_type TEXT NOT NULL REFERENCES incentive_types (incentive_name) ON DELETE RESTRICT,
    amount numeric NOT NULL,
    percentage numeric NOT NULL,
    CONSTRAINT chk_rebates_amount CHECK (amount >= 0),
    CONSTRAINT chk_rebates_percentage CHECK (percentage >= 0 and percentage <= 1)
);

CREATE TABLE products (
    id	bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    product_identifier uuid NOT NULL DEFAULT uuidv7() UNIQUE,
    price numeric not null,
    uom text NOT NULL references units_of_measure(unit_of_measure) ON DELETE RESTRICT,
    CONSTRAINT chk_products_price CHECK (price >= 0)
);

create index ix_products_product_identifier on products(product_identifier);

CREATE TABLE product_incentives(
    product_id bigint NOT NULL REFERENCES products (id) ON DELETE RESTRICT,
    product_incentive text NOT NULL REFERENCES incentive_types (incentive_name) ON DELETE RESTRICT,
    PRIMARY KEY (product_id, product_incentive)
);

CREATE TABLE rebate_calculations(
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    rebate_calculation_identifier uuid not null default uuidv7() UNIQUE,
    rebate_identifier uuid NOT NULL references rebates(rebate_identifier) ON DELETE RESTRICT,
    product_identifier uuid NOT NULL REFERENCES products(product_identifier) ON DELETE RESTRICT,
    rebate_calculation_incentive text not null references incentive_types(incentive_name) ON DELETE RESTRICT,
    amount numeric not null,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT chk_rebate_calculations_amount CHECK (amount > 0)
);

CREATE INDEX ix_rebate_calculations_rebate_identifier on rebate_calculations (rebate_identifier);

COMMIT;