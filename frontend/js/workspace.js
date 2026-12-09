const Workspace = (() => {
    const params = new URLSearchParams(location.search);
    const { t } = Language;
    const get = (id) => document.getElementById(id);
    const e = (value) => String(value ?? '').replace(/[&<>"']/g, (character) => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    })[character]);
    const state = { projects: [], profile: null };
    const page = location.pathname.split('/').at(-1)?.replace(/\.html$/, '');
    const projectId = params.get('project');

    function route(page, values = {}) {
        const query = new URLSearchParams();
        for (const [name, value] of Object.entries(values)) {
            if (value != null) query.set(name, value);
        }
        if (location.protocol === 'file:') query.set('lang', Language.current());
        return `${page}.html${query.size ? '?' + query : ''}`;
    }

    const roles = (project) => project.roles;
    const canManage = (project) => roles(project).includes('manager');
    const canReport = (project) => canManage(project) || roles(project).includes('tester');
    const openBug = (bug) => !['closed', 'rejected'].includes(bug.status);
    const memberName = (project, memberId) => project.members.find((member) => member.id === memberId)?.name || '—';

    const roleName = (role) => ({
        manager: t('Руководитель', 'Manager'),
        tester: t('Тестировщик', 'Tester'),
        developer: t('Разработчик', 'Developer'),
        member: t('Участник', 'Member')
    })[role] || '—';
    const memberRoles = (member) => member.roles || [member.role];
    const memberRoleNames = (member) => memberRoles(member).map(roleName).join(', ');

    const status = (statusId) => ({
        new: t('Новый', 'New'),
        review: t('На проверке', 'In review'),
        clarification: t('На уточнении', 'Needs clarification'),
        planned: t('Запланирован', 'Planned'),
        progress: t('В работе', 'In progress'),
        fixed: t('Исправлен', 'Fixed'),
        closed: t('Закрыт', 'Closed'),
        rejected: t('Отклонён', 'Rejected')
    })[statusId] || '—';

    const priority = (value) => ({
        low: t('Низкий', 'Low'),
        medium: t('Средний', 'Medium'),
        high: t('Высокий', 'High')
    })[value] || '—';

    function date(value) {
        if (!value) return '—';
        return new Intl.DateTimeFormat(Language.current(), { dateStyle: 'medium', timeZone: 'UTC' }).format(new Date(value));
    }

    function httpUrl(value) {
        if (!value) return '';
        try {
            const url = new URL(value);
            return ['https:', 'http:'].includes(url.protocol) ? url.href : '';
        } catch {
            return '';
        }
    }

    const options = (values, label) => values.map((value) => `<option value="${e(value)}">${e(label(value))}</option>`).join('');
    const back = (url, label) => `<a class="back-link page-back" href="${e(url)}"><span aria-hidden="true">←</span> ${e(label)}</a>`;

    function setTitle(title) {
        document.querySelector('title').removeAttribute('data-en');
        document.title = `${title} - Squash`;
    }

    function context() {
        const project = state.projects.find((item) => item.id === projectId);
        if (!project) missing(t('Проект не найден', 'Project not found'));
        return project;
    }

    function projectPage(project, previous = 'project', label = t('К обзору проекта', 'Back to project')) {
        get('page-back').innerHTML = back(route(previous, { project: project.id }), label);
        get('project-label').textContent = project.name;
    }

    function missing(message, url = route('projects')) {
        document.querySelector('main').innerHTML = `
            ${back(url, t('Назад', 'Back'))}
            <section class="overview-panel"><h1>${e(message)}</h1></section>`;
        setTitle(message);
    }

    function renderHeader() {
        const header = document.querySelector('[data-workspace-header]');
        header.innerHTML = `
            <div class="projects-layout header-content">
                <a class="projects-brand" href="${e(route('projects'))}" aria-label="${t('Мои проекты', 'My projects')}">
                    <img src="../assets/images/squash_logo_white.svg" width="32" height="32" alt="">
                    <strong>squash</strong>
                </a>
                <div class="workspace-tools">
                    <button type="button" class="language-toggle"></button>
                    <a class="projects-profile" href="${e(route('profile'))}">
                        <span class="workspace-profile-name">${e(state.profile.name)}</span>
                        <span class="profile-avatar" aria-hidden="true">${e(state.profile.firstName.slice(0, 1) + state.profile.lastName.slice(0, 1))}</span>
                    </a>
                </div>
            </div>`;
        Language.apply();
    }

    async function loadProject() {
        const project = Api.project(await Api.request(Api.projectPath(projectId)));
        const tasks = [];
        if (['project', 'bugs', 'members', 'bug'].includes(page)) {
            tasks.push(Api.members(projectId).then((members) => { project.members = members; }));
        }
        if (page === 'project') {
            tasks.push(Api.bugs(projectId).then((bugs) => { project.bugs = bugs; }));
        }
        if (['project', 'software', 'bug-report', 'bug'].includes(page)) {
            tasks.push(Api.getSoftware(projectId, page !== 'software').then((software) => { project.software = software; }));
        }
        if (['new-software', 'software-details'].includes(page) && params.has('id')) {
            tasks.push(Api.softwareRequest(Api.softwarePath(params.get('id'))).then((item) => {
                if (item.project_id === projectId) project.software = [Api.software(item)];
            }));
        }
        if (['bug', 'bug-report'].includes(page) && params.has('id')) {
            tasks.push(Api.request(Api.bugPath(params.get('id'))).then((item) => {
                if (item.project_id === projectId) project.bugs = [Api.bug(item)];
            }));
        }
        await Promise.all(tasks);
        state.projects = [project];
    }

    async function run(setup) {
        if (!Api.token()) {
            location.replace(route('login'));
            return;
        }
        const main = document.querySelector('main');
        const loading = document.createElement('p');
        loading.className = 'projects-layout form-message';
        loading.setAttribute('role', 'status');
        Language.setText(loading, 'Загрузка…', 'Loading…');
        main.before(loading);
        main.hidden = true;
        try {
            state.profile = Api.profile(await Api.request('/auth/me'));
            renderHeader();
            document.addEventListener('languagechange', renderHeader);
            if (projectId) await loadProject();
            await setup();
        } catch (error) {
            if (error.status !== 401) missing(Api.message(error));
            if (!error.status) console.error(error);
        } finally {
            main.hidden = false;
            loading.remove();
        }
    }

    window.addEventListener('pageshow', (event) => {
        if (event.persisted && !document.body.matches('.auth-screen')) location.reload();
    });

    return {
        state, params, get, e, route, roles, canManage, canReport, openBug,
        memberName, roleName, memberRoles, memberRoleNames, status, priority, date, httpUrl, options,
        back, setTitle, context, projectPage, missing, renderHeader, run
    };
})();
