const Workspace = (() => {
    const storageKey = 'squash-workspace-v1';
    const params = new URLSearchParams(location.search);
    const { t } = Language;
    const get = (id) => document.getElementById(id);
    const e = (value) => String(value ?? '').replace(/[&<>"']/g, (character) => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    })[character]);
    const id = () => crypto.randomUUID();

    function load() {
        try {
            return JSON.parse(localStorage.getItem(storageKey)) || initialWorkspace();
        } catch {
            return initialWorkspace();
        }
    }

    const state = load();
    function save() {
        try {
            localStorage.setItem(storageKey, JSON.stringify(state));
        } catch {
            alert(t('Не удалось сохранить изменения в браузере.', 'Could not save changes in this browser.'));
            throw new Error('Workspace could not be stored');
        }
    }

    function route(page, values = {}) {
        const query = new URLSearchParams();
        for (const [name, value] of Object.entries(values)) {
            if (value != null) query.set(name, value);
        }
        if (params.has('role')) query.set('role', params.get('role'));
        if (location.protocol === 'file:') query.set('lang', Language.current());
        return `${page}.html${query.size ? '?' + query : ''}`;
    }

    function roles(project) {
        const preview = params.get('role');
        if (preview === 'developer' || preview === 'tester') return [preview];
        if (preview === 'member') return project.roles.filter((role) => role !== 'manager').concat('member').slice(0, 2);
        return project.roles;
    }

    const canManage = (project) => roles(project).includes('manager');
    const canReport = (project) => roles(project).some((role) => ['manager', 'tester'].includes(role));
    const openBug = (bug) => !['closed', 'rejected'].includes(bug.status);
    const name = () => `${state.profile.lastName} ${state.profile.firstName}`.trim();
    const memberName = (project, memberId) => memberId === 'me'
        ? name()
        : project.members.find((member) => member.id === memberId)?.name || '—';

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
    const priorityOptions = () => options(['medium', 'high', 'low'], priority);
    const back = (url, label) => `<a class="back-link page-back" href="${e(url)}"><span aria-hidden="true">←</span> ${e(label)}</a>`;

    function setTitle(title) {
        document.querySelector('title').removeAttribute('data-en');
        document.title = `${title} - Squash`;
    }

    function context() {
        const project = state.projects.find((item) => !item.left && item.id === (params.get('project') || 'todo'));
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

    function notify(type, values) {
        state.notifications.unshift({ id: id(), type, date: demoDate(), read: false, ...values });
    }

    function notificationUrl(notification) {
        return notification.type === 'invitation'
            ? route('invitation', { id: notification.target })
            : route('bug', { project: notification.project, id: notification.target });
    }

    function renderHeader() {
        const header = document.querySelector('[data-workspace-header]');
        if (!header) return;
        const isOpen = header.querySelector('details')?.open;
        const unread = state.notifications.filter((item) => !item.read).length;
        header.innerHTML = `
            <div class="projects-layout header-content">
                <a class="projects-brand" href="${e(route('projects'))}" aria-label="${t('Мои проекты', 'My projects')}">
                    <img src="../assets/images/squash_logo_white.svg" width="32" height="32" alt="">
                    <strong>squash</strong>
                </a>
                <div class="workspace-tools">
                    <button type="button" class="language-toggle"></button>
                    <details class="notifications"${isOpen ? ' open' : ''}>
                        <summary aria-label="${t('Уведомления', 'Notifications')}">
                            <span class="notification-icon" aria-hidden="true"></span>
                            ${unread ? `<span class="notification-count">${unread}</span>` : ''}
                        </summary>
                        <section class="notification-panel" aria-label="${t('Уведомления', 'Notifications')}">
                            <div class="notification-heading">
                                <h2>${t('Уведомления', 'Notifications')}</h2>
                                <button type="button" class="text-button" data-read-all ${unread ? '' : 'disabled'}>${t('Прочитать все', 'Mark all as read')}</button>
                            </div>
                            <div class="notification-list">
                                ${state.notifications.map((item) => `
                                    <a class="notification-row${item.read ? '' : ' unread'}" data-notification="${e(item.id)}" href="${e(notificationUrl(item))}">
                                        <strong>${item.type === 'invitation' ? t('Приглашение в проект', 'Project invitation') : t('Обновление бага', 'Bug update')}</strong>
                                        <span>${e(item.name)}</span>
                                        <small>${date(item.date)}</small>
                                    </a>`).join('') || `<p>${t('Пока нет уведомлений.', 'No notifications yet.')}</p>`}
                            </div>
                        </section>
                    </details>
                    <a class="projects-profile" href="${e(route('profile'))}">
                        <span class="workspace-profile-name">${e(name())}</span>
                        <span class="profile-avatar" aria-hidden="true">${e(state.profile.firstName.slice(0, 1) + state.profile.lastName.slice(0, 1))}</span>
                    </a>
                </div>
            </div>`;
        Language.apply();
    }

    function initHeader() {
        const header = document.querySelector('[data-workspace-header]');
        if (!header) return;
        renderHeader();
        header.addEventListener('click', (event) => {
            if (event.target.closest('[data-read-all]')) {
                state.notifications.forEach((item) => { item.read = true; });
                save();
                renderHeader();
                header.querySelector('summary').focus();
            }
            const link = event.target.closest('[data-notification]');
            if (link) {
                const notification = state.notifications.find((item) => item.id === link.dataset.notification);
                notification.read = true;
                save();
            }
        });
        document.addEventListener('click', (event) => {
            if (!event.target.closest('.notifications')) header.querySelector('.notifications').open = false;
        });
        header.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && header.querySelector('.notifications').open) {
                header.querySelector('.notifications').open = false;
                header.querySelector('summary').focus();
            }
        });
        document.addEventListener('languagechange', renderHeader);
    }

    initHeader();
    window.addEventListener('pageshow', (event) => {
        if (event.persisted && !document.body.matches('.auth-screen')) location.reload();
    });

    return {
        state, params, get, e, id, save, route, roles, canManage, canReport, openBug,
        name, memberName, roleName, memberRoles, memberRoleNames, status, priority, date, httpUrl, options,
        priorityOptions, back, setTitle, context, projectPage, missing, notify, renderHeader
    };
})();
