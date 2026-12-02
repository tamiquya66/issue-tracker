const { context, projectPage, get, state, route, canManage, missing, save } = Workspace;
const { t } = Language;
const project = context();

if (project) {
    if (canManage(project)) {
        setup();
    } else {
        missing(t('Настройки доступны руководителю проекта.', 'Only the project manager can edit settings.'), route('project', { project: project.id }));
    }
}

function setup() {
    const form = get('settings-form');
    const archive = get('archive-project');
    form.elements.name.value = project.name;
    form.elements.key.value = project.key;
    form.elements.description.value = project.description;

    function render() {
        projectPage(project);
        get('project-status').textContent = project.archived ? t('В архиве', 'Archived') : t('Активен', 'Active');
        archive.textContent = project.archived ? t('Восстановить', 'Restore') : t('В архив', 'Archive');
    }

    archive.addEventListener('click', () => {
        project.archived = !project.archived;
        project.updatedAt = demoDate();
        save();
        render();
    });
    get('delete-project').addEventListener('click', () => Dialogs.confirm({
        title: ['Удалить проект?', 'Delete project?'],
        text: [`Проект «${project.name}» будет удалён.`, `“${project.name}” will be deleted.`],
        action: ['Удалить', 'Delete'], danger: true,
        run() {
            state.projects = state.projects.filter((item) => item.id !== project.id);
            state.notifications = state.notifications.filter((item) => item.project !== project.id);
            save();
            location.href = route('projects');
        }
    }));
    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(form);
        const key = data.get('key').trim().toUpperCase();
        if (state.projects.some((item) => item.id !== project.id && item.key.toUpperCase() === key)) {
            Language.setText(get('form-message'), 'Этот ключ уже используется.', 'This key is already in use.');
            return;
        }
        if (!data.get('name').trim()) {
            Language.setText(get('form-message'), 'Укажите название.', 'Enter a name.');
            return;
        }
        Object.assign(project, { name: data.get('name').trim(), key, description: data.get('description').trim(), updatedAt: demoDate() });
        save();
        form.elements.key.value = key;
        render();
        Language.setText(get('form-message'), 'Настройки сохранены.', 'Settings saved.');
    });
    document.addEventListener('languagechange', render);
    render();
}
