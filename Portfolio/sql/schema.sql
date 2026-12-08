DROP SCHEMA IF EXISTS portfolio CASCADE;
CREATE SCHEMA portfolio;

CREATE TABLE portfolio.course (
    course_id    BIGINT GENERATED ALWAYS AS IDENTITY,
    course_code  VARCHAR(20)  NOT NULL,
    course_title VARCHAR(150) NOT NULL,
    units        INTEGER      NOT NULL DEFAULT 3,
    term_taken   VARCHAR(40)  NOT NULL,
    CONSTRAINT pk_course PRIMARY KEY (course_id),
    CONSTRAINT uq_course_code UNIQUE (course_code),
    CONSTRAINT chk_course_units CHECK (units BETWEEN 1 AND 10)
);

CREATE TABLE portfolio.project (
    project_id   BIGINT GENERATED ALWAYS AS IDENTITY,
    course_id    BIGINT       NOT NULL,
    title        VARCHAR(150) NOT NULL,
    description  TEXT         NOT NULL,
    video_url    VARCHAR(255),
    CONSTRAINT pk_project PRIMARY KEY (project_id),
    CONSTRAINT fk_project_course FOREIGN KEY (course_id)
        REFERENCES portfolio.course (course_id) ON DELETE RESTRICT,
    CONSTRAINT chk_project_video CHECK (
        video_url IS NULL OR video_url ~* '^https?://(www\.)?(youtube\.com|youtu\.be)/.+'
    )
);

CREATE TABLE portfolio.project_image (
    project_id BIGINT       NOT NULL,
    image_url  VARCHAR(500) NOT NULL,
    CONSTRAINT pk_project_image PRIMARY KEY (project_id, image_url),
    CONSTRAINT fk_project_image_project FOREIGN KEY (project_id)
        REFERENCES portfolio.project (project_id) ON DELETE CASCADE,
    CONSTRAINT chk_project_image_url CHECK (image_url ~* '^https?://.+')
);
