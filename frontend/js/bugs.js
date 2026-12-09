Workspace.run(async () => {
    const { context, projectPage, route, get, e, status, priority, memberName, canReport, options } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;

    const statuses = Object.keys(Api.statusNames);
    const statusSelect = get('status');
    const filter = { mine: 'mine', free: 'free', waiting: 'awaiting_verification' };
    let items = [];
    let pending;

    function render() {
        projectPage(project);
        get('page-actions').innerHTML = canReport(project)
            ? `<a class="projects-button primary-button" href="${e(route('bug-report', { project: project.id }))}">+ ${t('Сообщить о баге', 'Report issue')}</a>` : '';
        const selected = statusSelect.value;
        statusSelect.innerHTML = `<option value="">${t('Все статусы', 'All statuses')}</option>${options(statuses, status)}`;
        statusSelect.value = selected;
        renderRows();
    }

    function renderRows() {
        get('no-bugs').hidden = items.length > 0;
        get('bug-list').innerHTML = items.map((bug) => `
            <tr>
                <td><span class="bug-key">${e(bug.key)}</span><a href="${e(route('bug', { project: project.id, id: bug.id }))}">${e(bug.title)}</a></td>
                <td><span class="overview-chip" data-tone="${bug.status === 'fixed' ? 'fixed' : bug.status === 'progress' ? 'progress' : 'new'}">${e(status(bug.status))}</span></td>
                <td>${e(priority(bug.severity) === '—' ? bug.severity : priority(bug.severity))}</td>
                <td>${e(memberName(project, bug.assignee))}</td>
            </tr>`).join('');
    }

    async function refresh() {
        pending?.abort();
        const controller = new AbortController();
        pending = controller;
        const query = {};
        if (get('search').value.trim()) query.search = get('search').value.trim();
        if (statusSelect.value) query.status = Api.statusNames[statusSelect.value];
        if (filter[get('view').value]) query.filter = filter[get('view').value];
        try {
            const result = await Api.bugs(project.id, query, controller.signal);
            if (pending !== controller) return;
            items = result;
            get('bugs-message').textContent = '';
            renderRows();
        } catch (error) {
            if (pending !== controller || error.name === 'AbortError') return;
            get('no-bugs').hidden = true;
            get('bug-list').replaceChildren();
            Api.show(get('bugs-message'), error);
        }
    }

    let timer;
    get('search').addEventListener('input', () => {
        clearTimeout(timer);
        pending?.abort();
        timer = setTimeout(refresh, 250);
    });
    for (const id of ['view', 'status']) get(id).addEventListener('change', () => {
        clearTimeout(timer);
        refresh();
    });
    document.addEventListener('languagechange', render);
    render();
    await refresh();
});
