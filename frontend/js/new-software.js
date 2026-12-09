Workspace.run(() => {
    const { context, projectPage, params, route, canManage, get, httpUrl, setTitle, missing } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;
    const existing = project.software.find((item) => item.id === params.get('id'));
    if (!canManage(project) || (params.has('id') && !existing)) {
        missing(t('Действие недоступно.', 'This action is unavailable.'), route('software', { project: project.id }));
        return;
    }

    const form = get('software-form');
    const rows = get('draft-versions');
    const cancel = existing ? route('software-details', { project: project.id, id: existing.id }) : route('software', { project: project.id });
    if (existing) {
        form.elements.name.value = existing.name;
        form.elements.description.value = existing.description || '';
        form.elements.repository.value = existing.repository;
        form.elements.environment.value = existing.environment || '';
        get('add-version').closest('section').hidden = true;
    }

    function render() {
        projectPage(project, 'software', t('К списку ПО', 'Back to software'));
        const heading = document.querySelector('h1');
        heading.removeAttribute('data-en');
        heading.textContent = existing ? t('Изменить ПО', 'Edit software') : t('Новое ПО', 'New software');
        setTitle(heading.textContent);
        get('software-cancel').href = cancel;
    }

    get('add-version').addEventListener('click', () => {
        rows.append(get('version-template').content.cloneNode(true));
        Language.apply();
        rows.lastElementChild.querySelector('input').focus();
    });
    rows.addEventListener('click', (event) => {
        const button = event.target.closest('[data-remove-version]');
        if (button) button.closest('.version-row').remove();
    });
    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(form);
        const name = data.get('name').trim();
        const repository = data.get('repository').trim();
        const versions = [...rows.children].map((row) => ({
            version_number: row.querySelector('[name="version"]').value.trim(),
            planned_release_date: asDateTime(row.querySelector('[name="versionDate"]').value)
        }));
        const names = versions.map((version) => version.version_number.toLowerCase());
        if (!name || names.some((value) => !value) || new Set(names).size !== names.length) {
            Language.setText(get('form-message'), 'Укажите название ПО и уникальные названия версий.', 'Enter a software name and unique version numbers.');
            return;
        }
        if (repository && !httpUrl(repository)) {
            Language.setText(get('form-message'), 'Используйте ссылку HTTP или HTTPS.', 'Use an HTTP or HTTPS repository URL.');
            return;
        }
        const payload = { name, description: data.get('description').trim(), repository_url: repository, environment: data.get('environment').trim() };
        Api.submit(form, get('form-message'), async () => {
            if (!existing) payload.versions = versions;
            const path = existing ? Api.softwarePath(existing.id) : Api.projectPath(project.id) + '/software';
            const item = await Api.softwareRequest(path, { method: existing ? 'PUT' : 'POST', data: payload });
            location.href = route('software-details', { project: project.id, id: item.id });
        });
    });

    function asDateTime(value) {
        return value ? value + 'T00:00:00Z' : null;
    }

    document.addEventListener('languagechange', render);
    render();
});
