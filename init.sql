\connect grape_db;

CREATE TABLE IF NOT EXISTS grapes (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    description TEXT,
    amountofstocks INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS harvests (
    id SERIAL PRIMARY KEY,
    weight DOUBLE PRECISION NOT NULL,
    harvest_date TIMESTAMP NOT NULL,
    grape_id INTEGER NOT NULL REFERENCES grapes(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS juices (
    id SERIAL PRIMARY KEY,
    production_date TIMESTAMP NOT NULL,
    volume DOUBLE PRECISION NOT NULL,
    juice_type INTEGER NOT NULL,
    grape_id INTEGER NOT NULL REFERENCES grapes(id) ON DELETE CASCADE,
    harvest_id INTEGER NOT NULL REFERENCES harvests(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS wines (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255),
    vintage_year INTEGER NOT NULL,
    volume DOUBLE PRECISION NOT NULL
);

CREATE TABLE IF NOT EXISTS wine_compositions (
    id SERIAL PRIMARY KEY,
    wine_id INTEGER NOT NULL REFERENCES wines(id) ON DELETE CASCADE,
    juice_id INTEGER NOT NULL REFERENCES juices(id) ON DELETE CASCADE,
    percentage INTEGER NOT NULL,
    UNIQUE (wine_id, juice_id)
);

CREATE TABLE IF NOT EXISTS wine_juices (
    id SERIAL PRIMARY KEY,
    volume DOUBLE PRECISION NOT NULL,
    percentage DOUBLE PRECISION NOT NULL,
    juice_id INTEGER NOT NULL REFERENCES juices(id) ON DELETE CASCADE
);

INSERT INTO grapes (name, description, amountofstocks) VALUES
    ('Pinot Noir', 'Classic red wine grape with light tannins', 120),
    ('Chardonnay', 'White wine grape with citrus flavor', 95),
    ('Merlot', 'Smooth and fruity red wine grape', 80)
ON CONFLICT DO NOTHING;

INSERT INTO harvests (weight, harvest_date, grape_id) VALUES
    (1450.5, '2025-09-20 08:00:00', 1),
    (980.0, '2025-09-22 09:30:00', 2),
    (1100.0, '2025-09-25 07:45:00', 3)
ON CONFLICT DO NOTHING;

INSERT INTO juices (production_date, volume, juice_type, grape_id, harvest_id) VALUES
    ('2025-09-21 10:00:00', 850.0, 1, 1, 1),
    ('2025-09-23 11:15:00', 650.0, 1, 2, 2),
    ('2025-09-26 09:00:00', 720.0, 1, 3, 3)
ON CONFLICT DO NOTHING;

INSERT INTO wines (name, vintage_year, volume) VALUES
    ('Sunrise Pinot', 2025, 10),
    ('Golden Chardonnay', 2025, 50)
ON CONFLICT DO NOTHING;

INSERT INTO wine_juices (volume, percentage, juice_id) VALUES
    (300.0, 40.0, 1),
    (550.0, 60.0, 1),
    (650.0, 100.0, 2)
ON CONFLICT DO NOTHING;

INSERT INTO wine_compositions (wine_id, juice_id, percentage) VALUES
    (1, 1, 40),
    (1, 2, 60),
    (2, 2, 100)
ON CONFLICT DO NOTHING;

