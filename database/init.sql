CREATE TABLE IF NOT EXISTS teams (
    id            integer GENERATED ALWAYS AS IDENTITY,
    name          varchar(120) NOT NULL,
    points        integer NOT NULL DEFAULT 0,
    played        integer NOT NULL DEFAULT 0,
    wins          integer NOT NULL DEFAULT 0,
    draws         integer NOT NULL DEFAULT 0,
    losses        integer NOT NULL DEFAULT 0,
    goals_for     integer NOT NULL DEFAULT 0,
    goals_against integer NOT NULL DEFAULT 0,
    CONSTRAINT pk_teams PRIMARY KEY (id),
    CONSTRAINT ux_teams_name UNIQUE (name),
    CONSTRAINT ck_teams_non_negative CHECK (
        points >= 0 AND played >= 0 AND wins >= 0 AND draws >= 0 AND
        losses >= 0 AND goals_for >= 0 AND goals_against >= 0),
    CONSTRAINT ck_teams_played_limit CHECK (played <= 38),
    CONSTRAINT ck_teams_match_totals CHECK (played = wins + draws + losses),
    CONSTRAINT ck_teams_points CHECK (points = wins * 3 + draws)
);
