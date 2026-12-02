const { context, projectPage, params, route, canManage, get, httpUrl, id, save, setTitle, missing } = Workspace;
const { t } = Language;
const project = context();
const existing = project?.software.find((item) => item.id === params.get('id'));

if (project) {
    if (!canManage(project) || project.archived || (params.has('id') && !existing)) {
        missing(t('Действие недоступно.', 'This action is unavailable.'), route('software', { project: project.id }));
    } else {
        setup();
    }
}

function setup() {
    const form = get('software-form');
    const rows = get('draft-versions');
    const cancel = existing ? route('software-details', { project: project.id, id: existing.id }) : route('software', { project: project.id });

    function addRow(version) {
        const fragment = get('version-template').content.cloneNode(true);
        const row = fragment.firstElementChild;
        if (version) {
            row.dataset.id = version.id;
            row.dataset.status = version.status;
            row.querySelector('[name="version"]').value = version.name;
            row.querySelector('[name="versionDate"]').value = version.date || '';
        }
        rows.append(fragment);
        Language.apply();
    }

    if (existing) {
        form.elements.name.value = existing.name;
        form.elements.description.value = existing.description;
        form.elements.repository.value = existing.repository;
        existing.versions.forEach(addRow);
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
        addRow();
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
        const endpoint = data.get('repository').trim();
        const versions = Array.from(rows.children, (row) => ({
            id: row.dataset.id || id(),
            name: row.querySelector('[name="version"]').value.trim(),
            date: row.querySelector('[name="versionDate"]').value,
            status: row.dataset.status || 'planned'
        }));
        const names = versions.map((version) => version.name.toLowerCase());
        if (!name || names.some((value) => !value) || new Set(names).size !== names.length) {
            Language.setText(get('form-message'), 'Укажите название ПО и уникальные названия версий.', 'Enter a software name and unique version names.');
            return;
        }
        if (endpoint && !httpUrl(endpoint)) {
            Language.setText(get('form-message'), 'Используйте ссылку HTTP или HTTPS.', 'Use an HTTP or HTTPS repository URL.');
            return;
        }
        const item = existing || { id: id() };
        Object.assign(item, { name, description: data.get('description').trim(), repository: endpoint, versions });
        if (!existing) project.software.push(item);
        save();
        location.href = route('software-details', { project: project.id, id: item.id });
    });
    document.addEventListener('languagechange', render);
    render();
}
