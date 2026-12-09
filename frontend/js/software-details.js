Workspace.run(() => {
    const { context, projectPage, params, route, canManage, get, e, httpUrl, missing, setTitle, date } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;
    const item = project.software.find((software) => software.id === params.get('id'));
    if (!item) {
        missing(t('ПО не найдено.', 'Software not found.'), route('software', { project: project.id }));
        return;
    }

    const form = get('version-form');
    const dialog = get('version-dialog');
    const endpoint = Api.softwarePath(item.id) + '/versions';
    const editable = canManage(project);
    let selected;

    function render() {
        projectPage(project, 'software', t('К списку ПО', 'Back to software'));
        setTitle(item.name);
        get('software-name').textContent = item.name;
        get('software-description').textContent = item.description || t('Описание пока не добавлено.', 'No description yet.');
        const url = httpUrl(item.repository);
        get('repository').hidden = !url;
        if (url) get('repository').href = url;
        get('add-version').hidden = !editable;
        get('page-actions').innerHTML = editable
            ? `<a class="projects-button" href="${e(route('new-software', { project: project.id, id: item.id }))}">${t('Изменить', 'Edit')}</a>` : '';
        get('no-versions').hidden = item.versions.length > 0;
        get('version-list').innerHTML = item.versions.map((version) => `
            <tr>
                <td>${e(version.name)}</td>
                <td><span class="overview-chip" data-tone="${version.status === 'released' ? 'fixed' : 'progress'}">${version.status === 'released' ? t('Выпущена', 'Released') : t('Запланирована', 'Planned')}</span></td>
                <td>${date(version.date)}</td>
                <td>${editable && version.status !== 'released' ? `<div class="page-actions">
                    <button class="projects-button" type="button" data-edit-version="${e(version.id)}">${t('Изменить', 'Edit')}</button>
                    <button class="projects-button" type="button" data-release="${e(version.id)}">${t('Отметить выпущенной', 'Mark as released')}</button>
                </div>` : '—'}</td>
            </tr>`).join('');
        if (dialog.open) heading();
    }

    function heading() {
        get('version-title').textContent = selected ? t('Изменить версию', 'Edit version') : t('Добавить версию', 'Add version');
    }

    function open(version) {
        selected = version;
        form.reset();
        form.elements.name.value = version?.name || '';
        form.elements.date.value = version?.plannedDate || '';
        get('version-message').textContent = '';
        heading();
        Dialogs.open(dialog);
    }

    async function refresh() {
        item.versions = (await Api.softwareRequest(endpoint)).map(Api.version);
        render();
    }

    if (editable) {
        get('add-version').addEventListener('click', () => open());
        form.addEventListener('submit', (event) => {
            event.preventDefault();
            const data = new FormData(form);
            const version = selected;
            const day = data.get('date');
            const payload = { version_number: data.get('name').trim(), planned_release_date: day ? day + 'T00:00:00Z' : null };
            Api.submit(form, get('version-message'), async () => {
                await Api.softwareRequest(version ? endpoint + '/' + version.id : endpoint, {
                    method: version ? 'PUT' : 'POST', data: payload
                });
                dialog.close();
                try {
                    await refresh();
                } catch (error) {
                    Api.show(get('software-message'), error);
                }
            });
        });
        get('version-list').addEventListener('click', (event) => {
            const edit = event.target.closest('[data-edit-version]');
            if (edit) {
                open(item.versions.find((entry) => entry.id === edit.dataset.editVersion));
                return;
            }
            const button = event.target.closest('[data-release]');
            if (!button) return;
            const version = item.versions.find((entry) => entry.id === button.dataset.release);
            Dialogs.confirm({
                title: ['Отметить версию выпущенной?', 'Mark version as released?'],
                text: [`${item.name} · ${version.name}`, `${item.name} · ${version.name}`],
                action: ['Выпустить', 'Release'],
                async run() {
                    try {
                        await Api.softwareRequest('/versions/' + version.id + '/release', { method: 'POST' });
                        await refresh();
                    } catch (error) {
                        Api.show(get('software-message'), error);
                    }
                }
            });
        });
    }
    document.addEventListener('languagechange', render);
    render();
});
