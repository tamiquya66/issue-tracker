const { state, get, route, roles, canManage, openBug, roleName, date, id, save, setTitle } = Workspace;
const { t } = Language;
const invitationList = get('invitation-list');
const projectList = get('project-list');
const projectListTitle = get('project-list-title');
const showArchived = get('show-archived');
const createDialog = get('create-project-dialog');
const createForm = get('create-project-form');
const createButton = document.querySelector('[data-create-project]');
const canCreate = !['member', 'tester', 'developer'].includes(Workspace.params.get('role'));

function confirmRemoval(project, removeProject) {
    const title = removeProject ? ['Удалить проект?', 'Delete project?'] : ['Выйти из проекта?', 'Leave project?'];
    const text = removeProject
        ? [`Проект «${project.name}» будет удалён.`, `“${project.name}” will be deleted.`]
        : [`Проект «${project.name}» исчезнет из вашего списка.`, `“${project.name}” will be removed from your list.`];
    Dialogs.confirm({
        title, text,
        action: removeProject ? ['Удалить', 'Delete'] : ['Выйти', 'Leave'],
        danger: removeProject,
        run: () => {
            if (removeProject) {
                state.projects = state.projects.filter((item) => item.id !== project.id);
                state.notifications = state.notifications.filter((item) => item.project !== project.id);
                Workspace.renderHeader();
            } else {
                project.left = true;
            }
            save();
            render();
            projectListTitle.focus();
        }
    });
}

function setupMenu(card, project) {
    const menu = card.querySelector('.project-menu');
    menu.querySelector('summary').setAttribute('aria-label', t(`Действия с проектом «${project.name}»`, `Actions for “${project.name}”`));
    const manage = canManage(project);
    const archiveAction = project.archived ? 'restore' : 'archive';
    if (manage) {
        const archive = menu.querySelector(`[data-project-action="${archiveAction}"]`);
        archive.hidden = false;
        archive.addEventListener('click', () => {
            project.archived = !project.archived;
            save();
            render();
            projectListTitle.focus();
        });
    }
    const remove = menu.querySelector(manage ? '[data-project-action="delete"]' : '[data-project-action="leave"]');
    remove.hidden = false;
    remove.addEventListener('click', () => {
        menu.open = false;
        confirmRemoval(project, manage);
    });
}

function render() {
    setTitle(t('Мои проекты', 'My projects'));
    invitationList.replaceChildren();
    get('invitation-count').textContent = state.invitations.length;
    get('invitations-title').closest('section').hidden = state.invitations.length === 0;
    for (const invitation of state.invitations) {
        const row = get('invitation-template').content.cloneNode(true);
        row.querySelector('.invitation-icon').textContent = '↗';
        row.querySelector('h3').textContent = invitation.name;
        row.querySelector('p').textContent = t(
            `Пригласил: ${invitation.from} · ${Workspace.memberRoleNames(invitation)}`,
            `From ${invitation.from} · ${Workspace.memberRoleNames(invitation)}`
        );
        row.querySelector('.invitation-date').textContent = date(invitation.date);
        row.querySelector('a').href = route('invitation', { id: invitation.id });
        invitationList.append(row);
    }

    const projects = state.projects.filter((project) => !project.left && Boolean(project.archived) === showArchived.checked);
    const title = showArchived.checked ? t('Архивные проекты', 'Archived projects') : t('Активные проекты', 'Active projects');
    projectListTitle.textContent = `${title} (${projects.length})`;
    get('projects-empty').hidden = projects.length > 0;
    get('projects-empty').textContent = t('Здесь пока нет проектов.', 'No projects here yet.');
    projectList.replaceChildren();
    for (const project of projects) {
        const card = get('project-template').content.cloneNode(true);
        card.querySelector('h3').textContent = project.name;
        card.querySelector('.project-description').textContent = project.description;
        for (const role of roles(project)) {
            const badge = document.createElement('li');
            badge.textContent = roleName(role);
            card.querySelector('.project-roles').append(badge);
        }
        const open = project.bugs.filter(openBug);
        const stats = {
            open: open.length,
            overdue: open.filter((bug) => bug.dueDate && bug.dueDate < demoDate()).length,
            mine: open.filter((bug) => bug.assignee === 'me').length
        };
        card.querySelectorAll('[data-stat]').forEach((value) => { value.textContent = stats[value.dataset.stat]; });
        card.querySelector('[data-stat="overdue"]').classList.toggle('has-overdue', stats.overdue > 0);
        setupMenu(card, project);
        card.querySelector('.card-button').href = route('project', { project: project.id });
        projectList.append(card);
    }
    if (canCreate && !showArchived.checked) {
        const card = get('create-project-template').content.cloneNode(true);
        card.querySelector('button').addEventListener('click', () => Dialogs.open(createDialog));
        projectList.append(card);
    }
    Language.apply();
}

createButton.hidden = !canCreate;
if (canCreate) {
    createButton.addEventListener('click', () => Dialogs.open(createDialog));
    createForm.addEventListener('submit', (event) => {
        if (event.submitter?.formMethod === 'dialog') return;
        event.preventDefault();
        const data = new FormData(createForm);
        const key = data.get('key').trim().toUpperCase();
        const name = data.get('name').trim();
        if (!name || state.projects.some((project) => project.key.toUpperCase() === key)) {
            const message = name ? ['Этот ключ уже используется.', 'This key is already in use.'] : ['Укажите название.', 'Enter a name.'];
            Language.setText(get('create-message'), ...message);
            return;
        }
        const project = {
            id: id(), key, name, description: data.get('description').trim(),
            roles: ['manager'], createdAt: demoDate(), updatedAt: demoDate(),
            bugs: [], software: [], members: [], invitations: []
        };
        state.projects.unshift(project);
        save();
        createDialog.close();
        createForm.reset();
        Language.setText(get('create-message'), '', '');
        render();
        projectList.querySelector('.card-button').focus();
    });
}

document.addEventListener('click', (event) => {
    if (!event.target.closest('.project-menu')) {
        const menu = projectList.querySelector('.project-menu[open]');
        if (menu) menu.open = false;
    }
});
projectList.addEventListener('keydown', (event) => {
    const menu = event.target.closest('.project-menu[open]');
    if (event.key === 'Escape' && menu) {
        menu.open = false;
        menu.querySelector('summary').focus();
    }
});
showArchived.addEventListener('change', render);
document.addEventListener('languagechange', render);
render();
