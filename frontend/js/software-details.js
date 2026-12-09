const { context, projectPage, params, route, canManage, get, e, httpUrl, id, save, missing, setTitle, date } = Workspace;
const { t } = Language;
const project = context();
const item = project?.software.find((software) => software.id === params.get('id'));

if (project && item) {
    setup();
} else if (project) {
    missing(t('ПО не найдено.', 'Software not found.'), route('software', { project: project.id }));
}

function setup() {
    const form = get('version-form');
    const dialog = get('version-dialog');
    const editable = canManage(project) && !project.archived;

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
                <td>${editable && version.status !== 'released' ? `<button class="projects-button" type="button" data-release="${e(version.id)}">${t('Отметить выпущенной', 'Mark as released')}</button>` : '—'}</td>
            </tr>`).join('');
    }

    if (editable) {
        get('add-version').addEventListener('click', () => {
            form.reset();
            Language.setText(get('version-message'), '', '');
            Dialogs.open(dialog);
        });
        form.addEventListener('submit', (event) => {
            event.preventDefault();
            const data = new FormData(form);
            const name = data.get('name').trim();
            if (!name || item.versions.some((version) => version.name.toLowerCase() === name.toLowerCase())) {
                Language.setText(get('version-message'), 'Укажите уникальное название версии.', 'Enter a unique version name.');
                return;
            }
            item.versions.push({ id: id(), name, date: data.get('date'), status: 'planned' });
            save();
            dialog.close();
            render();
        });
        get('version-list').addEventListener('click', (event) => {
            const button = event.target.closest('[data-release]');
            if (!button) return;
            const version = item.versions.find((entry) => entry.id === button.dataset.release);
            Dialogs.confirm({
                title: ['Отметить версию выпущенной?', 'Mark version as released?'],
                text: [`${item.name} · ${version.name}`, `${item.name} · ${version.name}`],
                action: ['Выпустить', 'Release'],
                run() {
                    version.status = 'released';
                    version.date = demoDate();
                    save();
                    render();
                }
            });
        });
    }
    document.addEventListener('languagechange', render);
    render();
}
