--
-- PostgreSQL database dump
--

\restrict JrZXsc99cH7cuHfCcBKNY1cE6fcapCmdkl9Y37s61hOJh2AIEUJrdiCdRRz1whI

-- Dumped from database version 16.15
-- Dumped by pg_dump version 16.15

-- Started on 2026-12-25 03:17:23

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 6 (class 2615 OID 16402)
-- Name: dance; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA dance;


ALTER SCHEMA dance OWNER TO postgres;

--
-- TOC entry 897 (class 1247 OID 16487)
-- Name: t_coach; Type: TYPE; Schema: dance; Owner: postgres
--

CREATE TYPE dance.t_coach AS (
	id bigint,
	first_name character varying(30),
	last_name character varying(30),
	experience_years integer
);


ALTER TYPE dance.t_coach OWNER TO postgres;

--
-- TOC entry 242 (class 1255 OID 16483)
-- Name: delete_dance_style(bigint); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.delete_dance_style(_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
begin
    delete from dance.dance_style where id = _id;
exception
    when foreign_key_violation then
        raise exception 'Невозможно удалить, так как есть внешние ссылки.';
end;
$$;


ALTER FUNCTION dance.delete_dance_style(_id bigint) OWNER TO postgres;

--
-- TOC entry 248 (class 1255 OID 16506)
-- Name: delete_group_class(bigint); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.delete_group_class(_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
BEGIN
    DELETE FROM dance.group_class WHERE id = _id;
EXCEPTION
    WHEN foreign_key_violation THEN
        RAISE EXCEPTION 'Невозможно выполнить удаление, так как есть внешние ссылки.';
END;
$$;


ALTER FUNCTION dance.delete_group_class(_id bigint) OWNER TO postgres;

--
-- TOC entry 244 (class 1255 OID 16488)
-- Name: filter_array_of_coaches(dance.t_coach[], integer); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.filter_array_of_coaches(arr dance.t_coach[], filter_var integer) RETURNS dance.t_coach[]
    LANGUAGE plpgsql
    AS $$
begin
    return array(
        select (id, first_name, last_name, experience_years)::dance.t_coach
        from unnest(arr)
        where experience_years >= filter_var
    );
end;
$$;


ALTER FUNCTION dance.filter_array_of_coaches(arr dance.t_coach[], filter_var integer) OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 219 (class 1259 OID 16413)
-- Name: coach; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.coach (
    id bigint NOT NULL,
    first_name character varying(30) NOT NULL,
    last_name character varying(30) NOT NULL,
    phone character varying(12),
    email character varying(100) NOT NULL,
    experience_years integer NOT NULL,
    CONSTRAINT coach_experience_years_check CHECK ((experience_years > 0))
);


ALTER TABLE dance.coach OWNER TO postgres;

--
-- TOC entry 243 (class 1255 OID 16484)
-- Name: filter_coach_by_experience(integer); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.filter_coach_by_experience(min_val integer) RETURNS SETOF dance.coach
    LANGUAGE plpgsql
    AS $$
begin
    return query (
        select * from dance.coach
        where experience_years >= min_val
    );
end;
$$;


ALTER FUNCTION dance.filter_coach_by_experience(min_val integer) OWNER TO postgres;

--
-- TOC entry 246 (class 1255 OID 16504)
-- Name: get_value_by_id(character varying, character varying, bigint); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.get_value_by_id(table_name character varying, column_name character varying, id_val bigint) RETURNS text
    LANGUAGE plpgsql
    AS $_$
declare
    result text;
begin
    execute 'select ' || column_name || ' from ' || table_name || ' where id = $1'
    using id_val into result;
    return result;
end;
$_$;


ALTER FUNCTION dance.get_value_by_id(table_name character varying, column_name character varying, id_val bigint) OWNER TO postgres;

--
-- TOC entry 241 (class 1255 OID 16482)
-- Name: save_coach(bigint, character varying, character varying, character varying, character varying, integer); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.save_coach(_id bigint, _first_name character varying, _last_name character varying, _phone character varying, _email character varying, _experience_years integer) RETURNS bigint
    LANGUAGE plpgsql
    AS $$
declare
    used_id bigint;
begin
    if _id is null then
        insert into dance.coach(first_name, last_name, phone, email, experience_years)
        values(_first_name, _last_name, _phone, _email, _experience_years)
        returning id into used_id;
    else
        update dance.coach
        set first_name = _first_name,
            last_name = _last_name,
            phone = _phone,
            email = _email,
            experience_years = _experience_years
        where id = _id;
        used_id := _id;
    end if;
    return used_id;
end;
$$;


ALTER FUNCTION dance.save_coach(_id bigint, _first_name character varying, _last_name character varying, _phone character varying, _email character varying, _experience_years integer) OWNER TO postgres;

--
-- TOC entry 247 (class 1255 OID 16505)
-- Name: save_group_class(bigint, character varying, character varying, bigint, bigint); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.save_group_class(_id bigint, _name character varying, _schedule character varying, _dance_style_id bigint, _coach_id bigint) RETURNS bigint
    LANGUAGE plpgsql
    AS $$
DECLARE
    used_id BIGINT;
BEGIN
    IF _id IS NULL THEN
        INSERT INTO dance.group_class(name, schedule, dance_style_id, coach_id)
        VALUES(_name, _schedule, _dance_style_id, _coach_id)
        RETURNING id INTO used_id;
    ELSE
        UPDATE dance.group_class
        SET name = _name, schedule = _schedule, 
            dance_style_id = _dance_style_id, coach_id = _coach_id
        WHERE id = _id;
        used_id := _id;
    END IF;
    RETURN used_id;
END;
$$;


ALTER FUNCTION dance.save_group_class(_id bigint, _name character varying, _schedule character varying, _dance_style_id bigint, _coach_id bigint) OWNER TO postgres;

--
-- TOC entry 245 (class 1255 OID 16502)
-- Name: trigger_func_coach(); Type: FUNCTION; Schema: dance; Owner: postgres
--

CREATE FUNCTION dance.trigger_func_coach() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
declare
    old_val int;
begin
    if (tg_op = 'UPDATE') then
        old_val := old.experience_years;
    elsif (tg_op = 'INSERT') then
        old_val := null;
    end if;

    insert into dance.log_coach
        (coach_id, old_value, new_value)
    values (new.id, old_val, new.experience_years);

    return new;
end;
$$;


ALTER FUNCTION dance.trigger_func_coach() OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 16476)
-- Name: active_students; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.active_students (
    id bigint NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL,
    phone character varying(20),
    birth_date date
);


ALTER TABLE dance.active_students OWNER TO postgres;

--
-- TOC entry 228 (class 1259 OID 16475)
-- Name: active_students_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.active_students_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.active_students_id_seq OWNER TO postgres;

--
-- TOC entry 5036 (class 0 OID 0)
-- Dependencies: 228
-- Name: active_students_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.active_students_id_seq OWNED BY dance.active_students.id;


--
-- TOC entry 223 (class 1259 OID 16430)
-- Name: group_class; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.group_class (
    id bigint NOT NULL,
    dance_style_id bigint NOT NULL,
    coach_id bigint NOT NULL,
    name character varying(100) NOT NULL,
    schedule character varying(100)
);


ALTER TABLE dance.group_class OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 16466)
-- Name: coach_groups_v; Type: VIEW; Schema: dance; Owner: postgres
--

CREATE VIEW dance.coach_groups_v AS
 SELECT c.first_name AS "Имя_тренера",
    c.last_name AS "Фамилия_тренера",
    gc.name AS "Группа",
    gc.schedule AS "Расписание"
   FROM (dance.coach c
     JOIN dance.group_class gc ON ((c.id = gc.coach_id)));


ALTER VIEW dance.coach_groups_v OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 16412)
-- Name: coach_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.coach_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.coach_id_seq OWNER TO postgres;

--
-- TOC entry 5037 (class 0 OID 0)
-- Dependencies: 218
-- Name: coach_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.coach_id_seq OWNED BY dance.coach.id;


--
-- TOC entry 217 (class 1259 OID 16404)
-- Name: dance_style; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.dance_style (
    id bigint NOT NULL,
    name character varying(30) NOT NULL
);


ALTER TABLE dance.dance_style OWNER TO postgres;

--
-- TOC entry 216 (class 1259 OID 16403)
-- Name: dance_style_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.dance_style_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.dance_style_id_seq OWNER TO postgres;

--
-- TOC entry 5038 (class 0 OID 0)
-- Dependencies: 216
-- Name: dance_style_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.dance_style_id_seq OWNED BY dance.dance_style.id;


--
-- TOC entry 225 (class 1259 OID 16447)
-- Name: enrollment; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.enrollment (
    id bigint NOT NULL,
    student_id bigint NOT NULL,
    group_class_id bigint NOT NULL,
    enrolled_date date DEFAULT CURRENT_DATE NOT NULL
);


ALTER TABLE dance.enrollment OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 16446)
-- Name: enrollment_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.enrollment_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.enrollment_id_seq OWNER TO postgres;

--
-- TOC entry 5039 (class 0 OID 0)
-- Dependencies: 224
-- Name: enrollment_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.enrollment_id_seq OWNED BY dance.enrollment.id;


--
-- TOC entry 222 (class 1259 OID 16429)
-- Name: group_class_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.group_class_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.group_class_id_seq OWNER TO postgres;

--
-- TOC entry 5040 (class 0 OID 0)
-- Dependencies: 222
-- Name: group_class_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.group_class_id_seq OWNED BY dance.group_class.id;


--
-- TOC entry 232 (class 1259 OID 16490)
-- Name: log_coach; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.log_coach (
    id bigint NOT NULL,
    coach_id bigint,
    change_datetime timestamp without time zone DEFAULT now(),
    old_value integer,
    new_value integer
);


ALTER TABLE dance.log_coach OWNER TO postgres;

--
-- TOC entry 231 (class 1259 OID 16489)
-- Name: log_coach_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.log_coach_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.log_coach_id_seq OWNER TO postgres;

--
-- TOC entry 5041 (class 0 OID 0)
-- Dependencies: 231
-- Name: log_coach_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.log_coach_id_seq OWNED BY dance.log_coach.id;


--
-- TOC entry 221 (class 1259 OID 16423)
-- Name: student; Type: TABLE; Schema: dance; Owner: postgres
--

CREATE TABLE dance.student (
    id bigint NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL,
    phone character varying(20),
    birth_date date
);


ALTER TABLE dance.student OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16470)
-- Name: student_groups_v; Type: VIEW; Schema: dance; Owner: postgres
--

CREATE VIEW dance.student_groups_v AS
 SELECT s.first_name AS "Имя_ученика",
    s.last_name AS "Фамилия_ученика",
    gc.name AS "Группа",
    ds.name AS "Стиль"
   FROM (((dance.student s
     JOIN dance.enrollment e ON ((s.id = e.student_id)))
     JOIN dance.group_class gc ON ((e.group_class_id = gc.id)))
     JOIN dance.dance_style ds ON ((gc.dance_style_id = ds.id)));


ALTER VIEW dance.student_groups_v OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 16422)
-- Name: student_id_seq; Type: SEQUENCE; Schema: dance; Owner: postgres
--

CREATE SEQUENCE dance.student_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE dance.student_id_seq OWNER TO postgres;

--
-- TOC entry 5042 (class 0 OID 0)
-- Dependencies: 220
-- Name: student_id_seq; Type: SEQUENCE OWNED BY; Schema: dance; Owner: postgres
--

ALTER SEQUENCE dance.student_id_seq OWNED BY dance.student.id;


--
-- TOC entry 239 (class 1259 OID 16528)
-- Name: dance_groups; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dance_groups (
    group_id integer NOT NULL,
    group_name character varying(100) NOT NULL,
    style_id integer NOT NULL,
    trainer_id integer NOT NULL,
    lesson_date timestamp without time zone NOT NULL
);


ALTER TABLE public.dance_groups OWNER TO postgres;

--
-- TOC entry 238 (class 1259 OID 16527)
-- Name: dance_groups_group_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.dance_groups ALTER COLUMN group_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.dance_groups_group_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 234 (class 1259 OID 16508)
-- Name: dance_styles; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dance_styles (
    style_id integer NOT NULL,
    style_name character varying(100) NOT NULL,
    price numeric(10,2) NOT NULL,
    is_active boolean DEFAULT true NOT NULL,
    CONSTRAINT dance_styles_price_check CHECK ((price > (0)::numeric))
);


ALTER TABLE public.dance_styles OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 16507)
-- Name: dance_styles_style_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.dance_styles ALTER COLUMN style_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.dance_styles_style_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 240 (class 1259 OID 16543)
-- Name: enrollments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.enrollments (
    student_id uuid NOT NULL,
    group_id integer NOT NULL,
    enrollment_date timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public.enrollments OWNER TO postgres;

--
-- TOC entry 237 (class 1259 OID 16521)
-- Name: students; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.students (
    student_id uuid DEFAULT gen_random_uuid() NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL,
    phone character varying(20) NOT NULL
);


ALTER TABLE public.students OWNER TO postgres;

--
-- TOC entry 236 (class 1259 OID 16516)
-- Name: trainers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.trainers (
    trainer_id integer NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL
);


ALTER TABLE public.trainers OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 16515)
-- Name: trainers_trainer_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.trainers ALTER COLUMN trainer_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.trainers_trainer_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 4815 (class 2604 OID 16479)
-- Name: active_students id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.active_students ALTER COLUMN id SET DEFAULT nextval('dance.active_students_id_seq'::regclass);


--
-- TOC entry 4810 (class 2604 OID 16416)
-- Name: coach id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.coach ALTER COLUMN id SET DEFAULT nextval('dance.coach_id_seq'::regclass);


--
-- TOC entry 4809 (class 2604 OID 16407)
-- Name: dance_style id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.dance_style ALTER COLUMN id SET DEFAULT nextval('dance.dance_style_id_seq'::regclass);


--
-- TOC entry 4813 (class 2604 OID 16450)
-- Name: enrollment id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.enrollment ALTER COLUMN id SET DEFAULT nextval('dance.enrollment_id_seq'::regclass);


--
-- TOC entry 4812 (class 2604 OID 16433)
-- Name: group_class id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.group_class ALTER COLUMN id SET DEFAULT nextval('dance.group_class_id_seq'::regclass);


--
-- TOC entry 4816 (class 2604 OID 16493)
-- Name: log_coach id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.log_coach ALTER COLUMN id SET DEFAULT nextval('dance.log_coach_id_seq'::regclass);


--
-- TOC entry 4811 (class 2604 OID 16426)
-- Name: student id; Type: DEFAULT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.student ALTER COLUMN id SET DEFAULT nextval('dance.student_id_seq'::regclass);


--
-- TOC entry 5020 (class 0 OID 16476)
-- Dependencies: 229
-- Data for Name: active_students; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.active_students (id, first_name, last_name, phone, birth_date) FROM stdin;
1	Баженова	Дарья	+79517896354	2013-04-26
2	Лазько	Анастасия	+79823697446	2006-10-15
3	Александра	Окатьева	+79195117555	2007-02-01
\.


--
-- TOC entry 5012 (class 0 OID 16413)
-- Dependencies: 219
-- Data for Name: coach; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.coach (id, first_name, last_name, phone, email, experience_years) FROM stdin;
2	Наталья	Кряжеских	\N	kriajeskih@mail.ru	3
3	Софа	Бисерова	\N	biserova@mail.ru	5
5	Полина	Смирнова	+79001112233	poli@mail.ru	4
1	Надежда	Ким	+79001112233	kimi@mail.ru	11
6	Александра	Вологжанина	\N	alexvologj@mail.ru	11
7	Артем	Зонов	\N	artemzon@mail.ru	6
\.


--
-- TOC entry 5010 (class 0 OID 16404)
-- Dependencies: 217
-- Data for Name: dance_style; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.dance_style (id, name) FROM stdin;
1	К-ПОП
2	Джаз Фанк
3	Хип-хоп
6	Контемпорари
7	Урбан
8	Открытый стиль
\.


--
-- TOC entry 5018 (class 0 OID 16447)
-- Dependencies: 225
-- Data for Name: enrollment; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.enrollment (id, student_id, group_class_id, enrolled_date) FROM stdin;
1	1	1	2024-09-01
2	2	2	2026-09-01
3	3	3	2026-09-05
\.


--
-- TOC entry 5016 (class 0 OID 16430)
-- Dependencies: 223
-- Data for Name: group_class; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.group_class (id, dance_style_id, coach_id, name, schedule) FROM stdin;
2	2	2	Концертная	Вт, Чт 19:00
4	1	1	Тестовая группа	Пн 18:00
14	2	5	Джаз фанк базовый	Вт, Чт 17:00
15	8	7	Открытый стиль про	Пт 19:00
16	1	1	К-ПОП продолжающие	Сб 14:00
3	7	3	Продолжающие	Ср, Пт 17:00
1	1	1	Продолжающие + начинающие	Вт, Пт 18:00
\.


--
-- TOC entry 5022 (class 0 OID 16490)
-- Dependencies: 232
-- Data for Name: log_coach; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.log_coach (id, coach_id, change_datetime, old_value, new_value) FROM stdin;
1	6	2026-09-20 14:28:59.478831	\N	15
2	6	2026-09-20 14:31:04.954298	15	11
3	7	2026-09-20 15:34:55.022408	\N	6
\.


--
-- TOC entry 5014 (class 0 OID 16423)
-- Dependencies: 221
-- Data for Name: student; Type: TABLE DATA; Schema: dance; Owner: postgres
--

COPY dance.student (id, first_name, last_name, phone, birth_date) FROM stdin;
1	Александра	Окатьева	+79195117555	2007-02-01
2	Дарья	Баженова	+79517896354	2013-04-26
3	Анастасия	Лазько	+79823697446	2006-10-15
4	Софья	Лялина	+79536916587	2007-09-12
5	Софья	Кузнецова	+79001234567	2009-06-18
6	Екатерина	Менчикова	+79002345678	2007-10-15
7	Елизавета	Плотникова	+79000000000	2008-04-25
8	Дарья	Онегова	+79003456789	2007-03-20
\.


--
-- TOC entry 5029 (class 0 OID 16528)
-- Dependencies: 239
-- Data for Name: dance_groups; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dance_groups (group_id, group_name, style_id, trainer_id, lesson_date) FROM stdin;
1	Hip-Hop Beginners	1	1	2026-12-25 16:00:00
2	Contemporary Start	2	2	2026-12-25 18:00:00
3	High Heels Start	3	2	2026-12-26 17:00:00
4	Jazz-Funk Start	4	3	2026-12-26 19:00:00
\.


--
-- TOC entry 5024 (class 0 OID 16508)
-- Dependencies: 234
-- Data for Name: dance_styles; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dance_styles (style_id, style_name, price, is_active) FROM stdin;
1	Hip-Hop	700.00	t
2	Contemporary	900.00	t
3	High Heels	850.00	t
4	Jazz-Funk	800.00	t
5	Ballet	1000.00	f
\.


--
-- TOC entry 5030 (class 0 OID 16543)
-- Dependencies: 240
-- Data for Name: enrollments; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.enrollments (student_id, group_id, enrollment_date) FROM stdin;
52ef083f-0552-4314-b2bc-de846ea09fda	1	2026-12-25 02:51:13.767059
c3f06dc8-1c8b-4147-b70f-450d91ba7626	1	2026-12-25 02:51:13.767059
52ef083f-0552-4314-b2bc-de846ea09fda	2	2026-12-25 02:51:13.767059
8d228c7a-ac2c-4935-93fd-03ad0e0213cc	2	2026-12-25 02:51:13.767059
32a1a236-c603-4eb6-b488-801c95a49d68	3	2026-12-25 02:51:13.767059
\.


--
-- TOC entry 5027 (class 0 OID 16521)
-- Dependencies: 237
-- Data for Name: students; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.students (student_id, first_name, last_name, phone) FROM stdin;
52ef083f-0552-4314-b2bc-de846ea09fda	Екатерина	Соколова	00000000001
c3f06dc8-1c8b-4147-b70f-450d91ba7626	Дарья	Волкова	00000000002
8d228c7a-ac2c-4935-93fd-03ad0e0213cc	Алина	Морозова	00000000003
32a1a236-c603-4eb6-b488-801c95a49d68	София	Лебедева	00000000004
\.


--
-- TOC entry 5026 (class 0 OID 16516)
-- Dependencies: 236
-- Data for Name: trainers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.trainers (trainer_id, first_name, last_name) FROM stdin;
1	Анна	Иванова
2	Мария	Петрова
3	Александр	Смирнов
\.


--
-- TOC entry 5043 (class 0 OID 0)
-- Dependencies: 228
-- Name: active_students_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.active_students_id_seq', 3, true);


--
-- TOC entry 5044 (class 0 OID 0)
-- Dependencies: 218
-- Name: coach_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.coach_id_seq', 7, true);


--
-- TOC entry 5045 (class 0 OID 0)
-- Dependencies: 216
-- Name: dance_style_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.dance_style_id_seq', 8, true);


--
-- TOC entry 5046 (class 0 OID 0)
-- Dependencies: 224
-- Name: enrollment_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.enrollment_id_seq', 5, true);


--
-- TOC entry 5047 (class 0 OID 0)
-- Dependencies: 222
-- Name: group_class_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.group_class_id_seq', 23, true);


--
-- TOC entry 5048 (class 0 OID 0)
-- Dependencies: 231
-- Name: log_coach_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.log_coach_id_seq', 3, true);


--
-- TOC entry 5049 (class 0 OID 0)
-- Dependencies: 220
-- Name: student_id_seq; Type: SEQUENCE SET; Schema: dance; Owner: postgres
--

SELECT pg_catalog.setval('dance.student_id_seq', 8, true);


--
-- TOC entry 5050 (class 0 OID 0)
-- Dependencies: 238
-- Name: dance_groups_group_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.dance_groups_group_id_seq', 4, true);


--
-- TOC entry 5051 (class 0 OID 0)
-- Dependencies: 233
-- Name: dance_styles_style_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.dance_styles_style_id_seq', 6, true);


--
-- TOC entry 5052 (class 0 OID 0)
-- Dependencies: 235
-- Name: trainers_trainer_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.trainers_trainer_id_seq', 3, true);


--
-- TOC entry 4840 (class 2606 OID 16481)
-- Name: active_students active_students_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.active_students
    ADD CONSTRAINT active_students_pkey PRIMARY KEY (id);


--
-- TOC entry 4828 (class 2606 OID 16421)
-- Name: coach coach_email_key; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.coach
    ADD CONSTRAINT coach_email_key UNIQUE (email);


--
-- TOC entry 4830 (class 2606 OID 16419)
-- Name: coach coach_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.coach
    ADD CONSTRAINT coach_pkey PRIMARY KEY (id);


--
-- TOC entry 4824 (class 2606 OID 16411)
-- Name: dance_style dance_style_name_key; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.dance_style
    ADD CONSTRAINT dance_style_name_key UNIQUE (name);


--
-- TOC entry 4826 (class 2606 OID 16409)
-- Name: dance_style dance_style_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.dance_style
    ADD CONSTRAINT dance_style_pkey PRIMARY KEY (id);


--
-- TOC entry 4836 (class 2606 OID 16453)
-- Name: enrollment enrollment_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.enrollment
    ADD CONSTRAINT enrollment_pkey PRIMARY KEY (id);


--
-- TOC entry 4834 (class 2606 OID 16435)
-- Name: group_class group_class_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.group_class
    ADD CONSTRAINT group_class_pkey PRIMARY KEY (id);


--
-- TOC entry 4842 (class 2606 OID 16496)
-- Name: log_coach log_coach_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.log_coach
    ADD CONSTRAINT log_coach_pkey PRIMARY KEY (id);


--
-- TOC entry 4832 (class 2606 OID 16428)
-- Name: student student_pkey; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.student
    ADD CONSTRAINT student_pkey PRIMARY KEY (id);


--
-- TOC entry 4838 (class 2606 OID 16455)
-- Name: enrollment uq_student_class; Type: CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.enrollment
    ADD CONSTRAINT uq_student_class UNIQUE (student_id, group_class_id);


--
-- TOC entry 4851 (class 2606 OID 16532)
-- Name: dance_groups dance_groups_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dance_groups
    ADD CONSTRAINT dance_groups_pkey PRIMARY KEY (group_id);


--
-- TOC entry 4844 (class 2606 OID 16514)
-- Name: dance_styles dance_styles_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dance_styles
    ADD CONSTRAINT dance_styles_pkey PRIMARY KEY (style_id);


--
-- TOC entry 4853 (class 2606 OID 16548)
-- Name: enrollments enrollments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.enrollments
    ADD CONSTRAINT enrollments_pkey PRIMARY KEY (student_id, group_id);


--
-- TOC entry 4849 (class 2606 OID 16526)
-- Name: students students_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.students
    ADD CONSTRAINT students_pkey PRIMARY KEY (student_id);


--
-- TOC entry 4847 (class 2606 OID 16520)
-- Name: trainers trainers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.trainers
    ADD CONSTRAINT trainers_pkey PRIMARY KEY (trainer_id);


--
-- TOC entry 4845 (class 1259 OID 16559)
-- Name: ux_dance_styles_name; Type: INDEX; Schema: public; Owner: postgres
--

CREATE UNIQUE INDEX ux_dance_styles_name ON public.dance_styles USING btree (style_name);


--
-- TOC entry 4863 (class 2620 OID 16503)
-- Name: coach commit_coach_change; Type: TRIGGER; Schema: dance; Owner: postgres
--

CREATE TRIGGER commit_coach_change AFTER INSERT OR UPDATE ON dance.coach FOR EACH ROW EXECUTE FUNCTION dance.trigger_func_coach();


--
-- TOC entry 4856 (class 2606 OID 16461)
-- Name: enrollment enrollment_group_class_id_fkey; Type: FK CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.enrollment
    ADD CONSTRAINT enrollment_group_class_id_fkey FOREIGN KEY (group_class_id) REFERENCES dance.group_class(id);


--
-- TOC entry 4857 (class 2606 OID 16456)
-- Name: enrollment enrollment_student_id_fkey; Type: FK CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.enrollment
    ADD CONSTRAINT enrollment_student_id_fkey FOREIGN KEY (student_id) REFERENCES dance.student(id);


--
-- TOC entry 4854 (class 2606 OID 16441)
-- Name: group_class group_class_coach_id_fkey; Type: FK CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.group_class
    ADD CONSTRAINT group_class_coach_id_fkey FOREIGN KEY (coach_id) REFERENCES dance.coach(id);


--
-- TOC entry 4855 (class 2606 OID 16436)
-- Name: group_class group_class_dance_style_id_fkey; Type: FK CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.group_class
    ADD CONSTRAINT group_class_dance_style_id_fkey FOREIGN KEY (dance_style_id) REFERENCES dance.dance_style(id);


--
-- TOC entry 4858 (class 2606 OID 16497)
-- Name: log_coach log_coach_coach_id_fkey; Type: FK CONSTRAINT; Schema: dance; Owner: postgres
--

ALTER TABLE ONLY dance.log_coach
    ADD CONSTRAINT log_coach_coach_id_fkey FOREIGN KEY (coach_id) REFERENCES dance.coach(id);


--
-- TOC entry 4859 (class 2606 OID 16533)
-- Name: dance_groups dance_groups_style_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dance_groups
    ADD CONSTRAINT dance_groups_style_id_fkey FOREIGN KEY (style_id) REFERENCES public.dance_styles(style_id);


--
-- TOC entry 4860 (class 2606 OID 16538)
-- Name: dance_groups dance_groups_trainer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dance_groups
    ADD CONSTRAINT dance_groups_trainer_id_fkey FOREIGN KEY (trainer_id) REFERENCES public.trainers(trainer_id);


--
-- TOC entry 4861 (class 2606 OID 16554)
-- Name: enrollments enrollments_group_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.enrollments
    ADD CONSTRAINT enrollments_group_id_fkey FOREIGN KEY (group_id) REFERENCES public.dance_groups(group_id);


--
-- TOC entry 4862 (class 2606 OID 16549)
-- Name: enrollments enrollments_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.enrollments
    ADD CONSTRAINT enrollments_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.students(student_id);


-- Completed on 2026-12-25 03:17:23

--
-- PostgreSQL database dump complete
--

\unrestrict JrZXsc99cH7cuHfCcBKNY1cE6fcapCmdkl9Y37s61hOJh2AIEUJrdiCdRRz1whI

