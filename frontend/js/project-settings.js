Workspace.run(() => {
    const { context, projectPage, get, route, canManage, missing } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;
    if (!canManage(project)) {
        missing(t('Настройки доступны руководителю проекта.', 'Only the project manager can edit settings.'), route('project', { project: project.id }));
        return;
    }

    const form = get('settings-form');
    form.elements.name.value = project.name;
    form.elements.key.value = project.key;
    form.elements.description.value = project.description || '';
    get('archive-project').hidden = true;

    function render() {
        projectPage(project);
        get('project-status').textContent = t('Активен', 'Active');
    }

    get('delete-project').addEventListener('click', () => Dialogs.confirm({
        title: ['Удалить проект?', 'Delete project?'],
        text: [`Проект «${project.name}» будет удалён.`, `“${project.name}” will be deleted.`],
        action: ['Удалить', 'Delete'],
        danger: true,
        async run() {
            try {
                await Api.request(Api.projectPath(project.id), { method: 'DELETE' });
                location.href = route('projects');
            } catch (error) {
                Api.show(get('form-message'), error);
            }
        }
    }));

    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(form);
        Api.submit(form, get('form-message'), async () => {
            const updated = await Api.request(Api.projectPath(project.id), {
                method: 'PUT',
                data: { name: data.get('name').trim(), key: data.get('key').trim().toUpperCase(), description: data.get('description').trim() }
            });
            Object.assign(project, Api.project(updated));
            form.elements.key.value = project.key;
            render();
            Language.setText(get('form-message'), 'Настройки сохранены.', 'Settings saved.');
        });
    });

    document.addEventListener('languagechange', render);
    render();
});
