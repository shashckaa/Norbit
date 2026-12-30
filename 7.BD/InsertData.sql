-- Вымышленные тестовые данные. Выполнять один раз после CreateTables.sql.
BEGIN;

INSERT INTO public.dance_styles (style_name, price, is_active)
VALUES
    ('Hip-Hop', 700.00, TRUE),
    ('Contemporary', 900.00, TRUE),
    ('High Heels', 850.00, TRUE),
    ('Jazz-Funk', 800.00, TRUE),
    ('Ballet', 1000.00, FALSE);

INSERT INTO public.trainers (first_name, last_name)
VALUES
    ('Анна', 'Иванова'),
    ('Мария', 'Петрова'),
    ('Александр', 'Смирнов');

INSERT INTO public.students (first_name, last_name, phone)
VALUES
    ('Екатерина', 'Соколова', '00000000001'),
    ('Дарья', 'Волкова', '00000000002'),
    ('Алина', 'Морозова', '00000000003'),
    ('София', 'Лебедева', '00000000004');

INSERT INTO public.dance_groups
    (group_name, style_id, trainer_id, lesson_date)
VALUES
    ('Hip-Hop Beginners', 1, 1, '2026-12-25 16:00'),
    ('Contemporary Start', 2, 2, '2026-12-25 18:00'),
    ('High Heels Start', 3, 2, '2026-12-26 17:00'),
    ('Jazz-Funk Start', 4, 3, '2026-12-26 19:00');

INSERT INTO public.enrollments (student_id, group_id)
SELECT student_id, 1
FROM public.students
WHERE phone IN ('00000000001', '00000000002');

INSERT INTO public.enrollments (student_id, group_id)
SELECT student_id, 2
FROM public.students
WHERE phone IN ('00000000001', '00000000003');

INSERT INTO public.enrollments (student_id, group_id)
SELECT student_id, 3
FROM public.students
WHERE phone = '00000000004';

COMMIT;
