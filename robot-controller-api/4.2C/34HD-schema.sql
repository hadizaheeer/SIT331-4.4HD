DROP TABLE IF EXISTS robot_commands;
DROP TABLE IF EXISTS maps;

CREATE TABLE robot_commands (
    id SERIAL PRIMARY KEY,
    name VARCHAR NOT NULL UNIQUE,
    description VARCHAR,
    is_move_command BOOLEAN NOT NULL DEFAULT FALSE,
    created_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    modified_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE maps (
    id SERIAL PRIMARY KEY,
    name VARCHAR NOT NULL UNIQUE,
    description VARCHAR,
    columns INTEGER NOT NULL,
    rows INTEGER NOT NULL,
    created_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    modified_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO robot_commands (name, description, is_move_command)
VALUES
('LEFT', 'Turn robot left', TRUE),
('RIGHT', 'Turn robot right', TRUE),
('MOVE', 'Move robot forward', TRUE),
('PLACE', 'Place robot on map', FALSE);

INSERT INTO maps (name, description, columns, rows)
VALUES
('MOON', 'Square moon map', 5, 5),
('DEAKIN', 'Square campus map', 8, 8),
('MARS', 'Mars exploration map', 12, 12);