const { context, projectPage, params, route, get, e, priorityOptions, canReport, canManage, missing, save, notify, setTitle } = Workspace;
const { t } = Language;
const project = context();
const existing = project?.bugs.find((bug) => bug.id === params.get('id'));

if (project) {
    const allowed = existing ? canManage(project) || existing.author === 'me' : canReport(project);
    if (params.has('id') && !existing) {
        missing(t('Баг не найден.', 'Issue not found.'), route('bugs', { project: project.id }));
    } else if (!allowed || project.archived) {
        missing(t('Действие недоступно.', 'This action is unavailable.'), route('bugs', { project: project.id }));
    } else {
        setupReport();
    }
}

function setupReport() {
    const form = get('report-form');
    const software = get('report-software');
    const version = get('report-version');
    const priority = get('report-priority');
    const fields = ['title', 'description', 'steps', 'expected', 'actual', 'environment'];
    const cancel = existing ? route('bug', { project: project.id, id: existing.id }) : route('bugs', { project: project.id });
    software.innerHTML = '<option value=""></option>' + project.software.map((item) => `<option value="${e(item.id)}">${e(item.name)}</option>`).join('');
    if (existing) {
        for (const name of fields) form.elements[name].value = existing[name] || '';
        software.value = existing.softwareId || '';
    }

    function versions(selected = '') {
        const item = project.software.find((entry) => entry.id === software.value);
        version.innerHTML = `<option value="">${t('Не указана', 'Unspecified')}</option>`
            + (item?.versions ?? []).map((entry) => `<option value="${e(entry.name)}">${e(entry.name)}</option>`).join('');
        version.value = selected;
    }

    function similar() {
        const terms = form.elements.title.value.toLowerCase().trim().split(/\s+/).filter((term) => term.length >= 4);
        const matches = project.bugs.filter((bug) => bug !== existing && terms.some((term) => bug.title.toLowerCase().includes(term))).slice(0, 3);
        get('similar-issues').hidden = matches.length === 0;
        get('similar-list').innerHTML = matches.map((bug) => `<li><a href="${e(route('bug', { project: project.id, id: bug.id }))}" target="_blank" rel="noopener">BUG-${e(bug.id)} · ${e(bug.title)}</a></li>`).join('');
    }

    function render() {
        projectPage(project, 'bugs', t('К списку багов', 'Back to issues'));
        const heading = existing ? t('Редактировать баг', 'Edit issue') : t('Баг-репорт', 'Issue report');
        const titleElement = document.querySelector('h1');
        titleElement.removeAttribute('data-en');
        titleElement.textContent = heading;
        setTitle(heading);
        get('report-cancel').href = cancel;
        get('report-submit').textContent = existing ? t('Сохранить изменения', 'Save changes') : t('Создать', 'Create');
        get('report-another').hidden = Boolean(existing);
        software.options[0].textContent = t('Не указано', 'Unspecified');
        const selected = priority.value || existing?.priority || 'medium';
        priority.innerHTML = priorityOptions();
        priority.value = selected;
        versions(version.value || existing?.version);
    }

    form.elements.title.addEventListener('input', similar);
    software.addEventListener('change', () => versions());
    form.addEventListener('submit', async (event) => {
        event.preventDefault();
        const data = new FormData(form);
        const values = Object.fromEntries(fields.map((key) => [key, data.get(key).trim()]));
        if (['title', 'description', 'steps', 'expected', 'actual'].some((key) => !values[key])) {
            Language.setText(get('form-message'), 'Заполните обязательные поля.', 'Complete the required fields.');
            return;
        }
        const another = event.submitter?.value === 'another';
        const buttons = Array.from(form.querySelectorAll('button[type="submit"]'));
        buttons.forEach((button) => { button.disabled = true; });
        try {
            const files = await Attachments.add(form.elements.attachments.files);
            const bug = existing || {
                id: String(project.nextBugId || Math.max(0, ...project.bugs.map((item) => Number(item.id))) + 1),
                status: 'new', author: 'me', createdAt: demoDate(), history: []
            };
            Object.assign(bug, values, { softwareId: software.value, version: version.value, priority: priority.value });
            bug.attachments = [...(bug.attachments || []), ...files];
            if (existing) {
                (bug.history ??= []).push({ action: 'edit', actor: 'me', date: demoDate() });
            } else {
                project.nextBugId = Number(bug.id) + 1;
                project.bugs.unshift(bug);
                notify('bug', { project: project.id, target: bug.id, name: `BUG-${bug.id} · ${bug.title}` });
            }
            save();
            if (another && !existing) {
                form.reset();
                versions();
                similar();
                Workspace.renderHeader();
                Language.setText(get('form-message'), `Баг BUG-${bug.id} создан.`, `Issue BUG-${bug.id} created.`);
                form.elements.title.focus();
            } else {
                location.href = route('bug', { project: project.id, id: bug.id });
            }
        } catch {
            Language.setText(get('form-message'), 'Не удалось сохранить баг или вложения.', 'Could not save the issue or attachments.');
        } finally {
            buttons.forEach((button) => { button.disabled = false; });
        }
    });
    document.addEventListener('languagechange', render);
    render();
    similar();
}
