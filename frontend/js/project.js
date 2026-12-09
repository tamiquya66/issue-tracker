const { context, get, route, roles, canManage, canReport, openBug, e, name, roleName, status, priority, date, setTitle } = Workspace;
const { t } = Language;
const project = context();

function render() {
    setTitle(project.name);
    get('overview-title').textContent = project.name;
    get('breadcrumb-project').textContent = project.name;
    get('overview-description').textContent = project.description || t('У проекта пока нет описания.', 'No project description yet.');
    get('overview-roles').innerHTML = roles(project).map((role) => `<li>${e(roleName(role))}</li>`).join('');
    document.querySelectorAll('.return-to-projects').forEach((link) => { link.href = route('projects'); });
    document.querySelectorAll('[data-section]').forEach((link) => {
        link.href = route(link.dataset.section, { project: project.id });
    });
    const actions = {
        'edit-project': ['project-settings', canManage(project), {}],
        'invite-member': ['members', canManage(project), { invite: 1 }],
        'report-bug': ['bug-report', canReport(project), {}]
    };
    document.querySelectorAll('[data-project-link]').forEach((link) => {
        const [page, allowed, values] = actions[link.dataset.projectLink];
        link.hidden = !allowed || (Boolean(project.archived) && page !== 'project-settings');
        link.href = route(page, { project: project.id, ...values });
    });

    const attention = project.bugs.filter((bug) => ['new', 'review', 'fixed', 'clarification'].includes(bug.status));
    get('bugs-heading').textContent = t(`Требуют внимания (${attention.length})`, `Need attention (${attention.length})`);
    get('bug-rows').innerHTML = attention.map((bug) => `
        <tr>
            <td><span class="bug-key">BUG-${e(bug.id)}</span><a class="bug-title stack-link" href="${e(route('bug', { project: project.id, id: bug.id }))}">${e(bug.title)}</a></td>
            <td><span class="overview-chip bug-status" data-tone="${bug.status === 'fixed' ? 'fixed' : 'new'}">${e(status(bug.status))}</span></td>
            <td><span class="bug-priority${bug.priority === 'high' ? ' high' : ''}">${e(priority(bug.priority))}</span></td>
            <td><span class="bug-platform">${e([project.software.find((item) => item.id === bug.softwareId)?.name, bug.version].filter(Boolean).join(' · ') || '—')}</span></td>
        </tr>`).join('');
    get('bug-table-wrap').hidden = attention.length === 0;
    get('no-bugs').hidden = attention.length > 0;

    const counts = { bugs: project.bugs.length, software: project.software.length, members: project.members.length + 1 };
    document.querySelectorAll('[data-count]').forEach((count) => { count.textContent = counts[count.dataset.count]; });
    const facts = [
        [t('Ключ проекта', 'Project key'), project.key],
        [t('Создан', 'Created'), date(project.createdAt)],
        [t('Обновлён', 'Updated'), date(project.updatedAt)]
    ];
    get('project-facts').innerHTML = facts.map(([key, value]) => `<div><dt>${e(key)}</dt><dd>${e(value)}</dd></div>`).join('');
    const summary = [
        [t('Новые, ждут разбора', 'New, awaiting triage'), project.bugs.filter((item) => item.status === 'new').length, 'new'],
        [t('Открытые', 'Open'), project.bugs.filter(openBug).length, ''],
        [t('Закрытые и отклонённые', 'Closed and rejected'), project.bugs.filter((item) => !openBug(item)).length, 'fixed'],
        [t('Всего', 'Total'), project.bugs.length, '']
    ];
    get('bug-summary-list').innerHTML = summary.map(([key, value, tone]) => `<div><dt data-tone="${tone}">${e(key)}</dt><dd>${value}</dd></div>`).join('');
    renderSoftware();
    const members = [{ name: name(), roles: roles(project) }, ...project.members];
    get('member-list').innerHTML = members.map((member) => `
        <li><span class="profile-avatar" aria-hidden="true">${e(member.name.slice(0, 1))}</span>
            <span class="member-name">${e(member.name)}</span><span class="overview-chip member-role">${e(Workspace.memberRoleNames(member))}</span>
        </li>`).join('');
    Language.apply();
}

function renderSoftware() {
    get('no-software').hidden = project.software.length > 0;
    get('software-list').innerHTML = project.software.map((item) => {
        const release = item.versions.filter((version) => version.status === 'released').at(-1);
        const next = item.versions.find((version) => version.status === 'planned');
        return `
            <li class="software-card">
                <div class="software-card-heading">
                    <h3><a class="stack-link" href="${e(route('software-details', { project: project.id, id: item.id }))}">${e(item.name)}</a></h3>
                </div>
                <div class="software-versions">
                    <div><span>${t('Текущая версия', 'Current version')}</span><strong>${e(release?.name || '—')}</strong><span>${date(release?.date)}</span></div>
                    <div><span>${t('Следующая', 'Next version')}</span><strong>${e(next?.name || '—')}</strong><span>${date(next?.date)}</span></div>
                </div>
                <p class="software-counters">${t('Версии', 'Versions')}: ${item.versions.length}</p>
            </li>`;
    }).join('');
}

if (project) {
    document.addEventListener('languagechange', render);
    render();
}
