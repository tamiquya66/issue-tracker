const { context, projectPage, route, get, e, status, date, priority, memberName, openBug, canReport, options } = Workspace;
const { t } = Language;
const project = context();
const statuses = ['new', 'review', 'clarification', 'planned', 'progress', 'fixed', 'closed', 'rejected'];

function render() {
    projectPage(project);
    get('page-actions').innerHTML = canReport(project) && !project.archived
        ? `<a class="projects-button primary-button" href="${e(route('bug-report', { project: project.id }))}">+ ${t('Сообщить о баге', 'Report issue')}</a>` : '';
    const statusSelect = get('status');
    const selectedStatus = statusSelect.value;
    statusSelect.innerHTML = `<option value="">${t('Все статусы', 'All statuses')}</option>${options(statuses, status)}`;
    statusSelect.value = selectedStatus;
    renderRows();
}

function renderRows() {
    const search = get('search').value.trim().toLowerCase();
    const view = get('view').value;
    const selectedStatus = get('status').value;
    const selectedPriority = get('priority-filter').value;
    const sort = get('sort').value;
    const viewFilters = {
        all: () => true,
        mine: (bug) => bug.assignee === 'me' && openBug(bug),
        free: (bug) => !bug.assignee && openBug(bug),
        waiting: (bug) => bug.status === 'fixed'
    };
    const rank = { high: 0, medium: 1, low: 2 };
    const sorters = {
        recent: (a, b) => b.createdAt.localeCompare(a.createdAt) || Number(b.id) - Number(a.id),
        priority: (a, b) => rank[a.priority] - rank[b.priority],
        deadline: (a, b) => (a.dueDate || '9999').localeCompare(b.dueDate || '9999')
    };
    const visible = project.bugs.filter((bug) =>
        viewFilters[view](bug) && (!selectedStatus || bug.status === selectedStatus)
        && (!selectedPriority || bug.priority === selectedPriority)
        && `BUG-${bug.id} ${bug.title}`.toLowerCase().includes(search)
    ).sort(sorters[sort]);
    get('no-bugs').hidden = visible.length > 0;
    get('bug-list').innerHTML = visible.map((bug) => `
        <tr>
            <td><span class="bug-key">BUG-${e(bug.id)}</span><a href="${e(route('bug', { project: project.id, id: bug.id }))}">${e(bug.title)}</a></td>
            <td><span class="overview-chip" data-tone="${bug.status === 'fixed' ? 'fixed' : bug.status === 'progress' ? 'progress' : 'new'}">${e(status(bug.status))}</span></td>
            <td>${e(priority(bug.priority))}</td>
            <td>${e(memberName(project, bug.assignee))}</td>
            <td>${date(bug.dueDate)}</td>
        </tr>`).join('');
}

if (project) {
    get('search').addEventListener('input', renderRows);
    for (const id of ['view', 'status', 'priority-filter', 'sort']) get(id).addEventListener('change', renderRows);
    document.addEventListener('languagechange', render);
    render();
}
