'use strict';

// Общий REST-клиент для всех трёх бизнес-объектов.
async function request(path, method = 'GET', body = null) {
    const options = { method };
    if (body !== null) {
        options.headers = { 'Content-Type': 'application/json' };
        options.body = JSON.stringify(body);
    }

    const response = await fetch(`/api/${path}`, options);
    if (response.status === 204) {
        return null;
    }

    const data = await response.json();
    if (!response.ok) {
        const details = data.errors
            ? Object.values(data.errors).flat().join(' ')
            : data.detail || data.title;
        throw new Error(details || `HTTP ${response.status}`);
    }

    return data;
}

// Дата пользователя без преобразования в UTC.
function localDate() {
    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${now.getFullYear()}-${month}-${day}`;
}

const sections = {
    programs: {
        title: 'Программы', addTitle: 'Новая программа',
        columns: [
            { key: 'name', title: 'Название' },
            { key: 'type', title: 'Тип' },
            { key: 'isActive', title: 'Активная' }
        ],
        defaults: () => ({ name: '', type: '', isActive: true })
    },
    exercises: {
        title: 'Упражнения', addTitle: 'Новое упражнение',
        requiredSelection: {
            key: 'programId',
            message: 'Выберите тренировочную программу.'
        },
        columns: [
            { key: 'name', title: 'Название' },
            { key: 'programId', title: 'Программа' },
            { key: 'isActive', title: 'Активное' }
        ],
        defaults: () => ({ name: '', programId: null, isActive: true })
    },
    activities: {
        title: 'Активности', addTitle: 'Новая активность',
        requiredSelection: {
            key: 'exerciseId',
            message: 'Выберите упражнение.'
        },
        columns: [
            { key: 'date', title: 'Дата' },
            { key: 'exerciseId', title: 'Упражнение' },
            { key: 'minutes', title: 'Минуты' },
            { key: 'notes', title: 'Примечания' }
        ],
        defaults: () => ({
            exerciseId: null, date: localDate(), minutes: null, notes: ''
        })
    }
};

if (typeof Vue === 'undefined') {
    document.getElementById('vue-error').hidden = false;
} else {
    Vue.createApp({
        data() {
            return {
                sections, tab: 'programs',
                programs: [], exercises: [], activities: [],
                form: sections.programs.defaults(),
                period: 'all', day: localDate(),
                month: localDate().slice(0, 7), summary: null,
                error: '', busy: false
            };
        },
        computed: {
            rows() {
                return this[this.tab];
            },
            exerciseLocked() {
                if (this.tab !== 'activities' || !this.form.id) {
                    return false;
                }
                const item = this.exercises.find(exercise =>
                    exercise.id === this.form.exerciseId);
                return Boolean(item && !item.isActive);
            },
            availableExercises() {
                return this.exercises.filter(item => item.isActive ||
                    (this.exerciseLocked && item.id === this.form.exerciseId));
            }
        },
        methods: {
            async run(action) {
                this.error = '';
                this.busy = true;
                try {
                    await action();
                } catch (error) {
                    this.error = error.message;
                } finally {
                    this.busy = false;
                }
            },
            async loadCatalog() {
                [this.programs, this.exercises] = await Promise.all([
                    request('programs'), request('exercises')
                ]);
            },
            async loadActivities() {
                const params = new URLSearchParams();
                this.summary = null;
                if (this.period === 'day') {
                    if (!this.day) {
                        this.activities = [];
                        return;
                    }
                    params.set('date', this.day);
                } else if (this.period === 'month') {
                    if (!this.month) {
                        this.activities = [];
                        return;
                    }
                    params.set('month', this.month);
                }
                const query = params.toString();
                this.activities = await request(`activities${query ? '?' + query : ''}`);
                if (this.period === 'day') {
                    this.summary = await request(`activities/day-summary?${query}`);
                }
            },
            async refresh() {
                await this.loadCatalog();
                if (this.tab === 'activities') {
                    await this.loadActivities();
                }
            },
            async selectTab(tab) {
                this.tab = tab;
                this.resetForm();
                await this.run(() => this.refresh());
            },
            async reloadActivities() {
                await this.run(() => this.loadActivities());
            },
            resetForm() {
                this.form = this.sections[this.tab].defaults();
                if (this.tab === 'activities' && this.period === 'day' && this.day) {
                    this.form.date = this.day;
                }
            },
            edit(item) {
                this.error = '';
                this.form = { ...item };
            },
            // Проверяет обязательный выбор связанной записи.
            validateSelection() {
                const selection = this.sections[this.tab]
                    .requiredSelection;
                if (!selection) {
                    return;
                }

                const id = this.form[selection.key];
                if (!Number.isInteger(id) || id <= 0) {
                    throw new Error(selection.message);
                }
            },
            async save() {
                await this.run(async () => {
                    this.validateSelection();
                    const { id, ...body } = this.form;
                    const path = id ? `${this.tab}/${id}` : this.tab;
                    await request(path, id ? 'PUT' : 'POST', body);
                    this.resetForm();
                    await this.refresh();
                });
            },
            async remove(item) {
                if (!window.confirm('Удалить выбранную запись?')) {
                    return;
                }
                await this.run(async () => {
                    await request(`${this.tab}/${item.id}`, 'DELETE');
                    if (this.form.id === item.id) this.resetForm();
                    await this.refresh();
                });
            },
            programName(id) {
                return this.programs.find(item => item.id === id)?.name || '—';
            },
            cell(item, key) {
                if (key === 'isActive') return item[key] ? 'Да' : 'Нет';
                if (key === 'programId') return this.programName(item[key]);
                if (key === 'exerciseId') {
                    return this.exercises.find(exercise => exercise.id === item[key])?.name || '—';
                }
                return item[key] ?? '—';
            }
        },
        mounted() {
            this.run(() => this.refresh());
        }
    }).mount('#app');
}
