-- 1. Фильтрация и сортировка.
SELECT style_name, price, is_active
FROM public.dance_styles
WHERE is_active = TRUE
ORDER BY price ASC;

-- 2. Добавление, изменение и удаление тестовой записи.
BEGIN;

INSERT INTO public.dance_styles (style_name, price, is_active)
VALUES ('Salsa', 600.00, TRUE);

UPDATE public.dance_styles
SET price = 750.00
WHERE style_name = 'Salsa'
RETURNING *;

DELETE FROM public.dance_styles
WHERE style_name = 'Salsa'
RETURNING *;

COMMIT;

-- 3. Группировка и левое соединение.
SELECT
    g.group_name,
    COUNT(e.student_id) AS student_count
FROM public.dance_groups AS g
LEFT JOIN public.enrollments AS e
    ON g.group_id = e.group_id
GROUP BY g.group_id, g.group_name
ORDER BY student_count DESC, g.group_name ASC;

-- 4. Правое соединение.
SELECT
    s.style_name,
    g.group_name
FROM public.dance_groups AS g
RIGHT JOIN public.dance_styles AS s
    ON g.style_id = s.style_id
ORDER BY s.style_name;

-- 5. Пересечение: ученики двух групп.
SELECT s.first_name, s.last_name, s.student_id
FROM public.students AS s
JOIN public.enrollments AS e
    ON s.student_id = e.student_id
JOIN public.dance_groups AS g
    ON e.group_id = g.group_id
WHERE g.group_name = 'Hip-Hop Beginners'

INTERSECT

SELECT s.first_name, s.last_name, s.student_id
FROM public.students AS s
JOIN public.enrollments AS e
    ON s.student_id = e.student_id
JOIN public.dance_groups AS g
    ON e.group_id = g.group_id
WHERE g.group_name = 'Contemporary Start';

-- 6. Проверка индексов.
SELECT indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
    AND tablename = 'dance_styles';

-- 7. Проверка количества записей после импорта.
SELECT 'dance_styles' AS table_name, COUNT(*) AS row_count
FROM public.dance_styles
UNION ALL
SELECT 'trainers', COUNT(*) FROM public.trainers
UNION ALL
SELECT 'students', COUNT(*) FROM public.students
UNION ALL
SELECT 'dance_groups', COUNT(*) FROM public.dance_groups
UNION ALL
SELECT 'enrollments', COUNT(*) FROM public.enrollments;
