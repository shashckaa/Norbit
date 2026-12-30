-- PostgreSQL 16. Выполнять в пустой базе dance_school_db.
BEGIN;

CREATE TABLE public.dance_styles (
    style_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    style_name VARCHAR(100) NOT NULL,
    price DECIMAL(10, 2) NOT NULL CHECK (price > 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE public.trainers (
    trainer_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL
);

CREATE TABLE public.students (
    student_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    phone VARCHAR(20) NOT NULL
);

CREATE TABLE public.dance_groups (
    group_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    group_name VARCHAR(100) NOT NULL,
    style_id INT NOT NULL REFERENCES public.dance_styles(style_id),
    trainer_id INT NOT NULL REFERENCES public.trainers(trainer_id),
    lesson_date TIMESTAMP NOT NULL
);

CREATE TABLE public.enrollments (
    student_id UUID REFERENCES public.students(student_id),
    group_id INT REFERENCES public.dance_groups(group_id),
    enrollment_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (student_id, group_id)
);

-- Исключает повторяющиеся названия направлений.
CREATE UNIQUE INDEX ux_dance_styles_name
ON public.dance_styles(style_name);

COMMIT;
