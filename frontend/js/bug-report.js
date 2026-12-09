Workspace.run(async () => {
    const { context, back, params, route, get, e, canManage, canReport, missing, setTitle } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;
    const existing = project.bugs.find((bug) => bug.id === params.get('id'));
    const from = params.get('from') === 'project' ? 'project' : null;
    const report = params.get('report');
    const cancel = existing
        ? route('bug', { project: project.id, id: existing.id, from, report })
        : route(from || 'bugs', { project: project.id });
    const canEdit = existing?.actions.includes('edit');
    if ((params.has('id') && !existing) || (existing ? !canEdit : !canReport(project))) {
        missing(t('Действие недоступно.', 'This action is unavailable.'), cancel);
        return;
    }

    const form = get('report-form');
    const software = get('report-software');
    const version = get('report-version');
    const severity = get('report-priority');
    const fields = ['title', 'description', 'steps', 'expected', 'actual', 'environment'];
    const filesField = form.elements.attachments;
    const attachmentList = get('report-attachments');
    const message = get('form-message');
    const hasVersions = project.software.some((entry) => entry.versions.length);
    let savedBugId = existing?.id;
    let savedAttachments = [];
    if (existing && attachmentList) {
        try {
            savedAttachments = await Attachments.listForBug(existing.id);
        } catch (error) {
            if (error.status === 401) throw error;
            Api.show(message, error);
        }
    }
    if (attachmentList) Attachments.renderList(attachmentList, savedAttachments, message);
    software.innerHTML = '<option value=""></option>' + project.software.map((item) => `<option value="${e(item.id)}">${e(item.name)}</option>`).join('');
    if (existing) {
        for (const field of fields) form.elements[field].value = existing[field] || '';
        software.value = existing.softwareId;
    }

    function versions(selected = '') {
        const item = project.software.find((entry) => entry.id === software.value);
        version.innerHTML = `<option value="">${t('Выберите версию', 'Select a version')}</option>`
            + (item?.versions ?? []).map((entry) => `<option value="${e(entry.id)}">${e(entry.name)}</option>`).join('');
        version.value = selected;
    }

    let pending;
    let timer;
    form.elements.title.addEventListener('input', () => {
        clearTimeout(timer);
        pending?.abort();
        const title = form.elements.title.value.trim();
        get('similar-issues').hidden = true;
        if (title.length < 3) return;
        timer = setTimeout(async () => {
            const controller = new AbortController();
            pending = controller;
            try {
                const query = new URLSearchParams({ title });
                const items = await Api.request(Api.projectPath(project.id) + '/bugs/similar?' + query, { signal: controller.signal });
                if (controller.signal.aborted) return;
                const matches = items.filter((bug) => bug.id !== existing?.id);
                get('similar-issues').hidden = matches.length === 0;
                get('similar-list').innerHTML = matches.map((bug) => `<li><a href="${e(route('bug', { project: project.id, id: bug.id, from, report: existing?.id || 'new' }))}" target="_blank" rel="noopener">${e(bug.key)} · ${e(bug.title)}</a></li>`).join('');
            } catch (error) {
                if (!controller.signal.aborted && error.status !== 401) Api.show(get('form-message'), error);
            }
        }, 300);
    });

    function render() {
        const backLabel = existing ? t('К карточке бага', 'Back to issue')
            : from ? t('К обзору проекта', 'Back to project') : t('К списку багов', 'Back to issues');
        get('page-back').innerHTML = back(cancel, backLabel);
        get('project-label').textContent = project.name;
        const heading = existing ? t('Редактировать баг', 'Edit issue') : t('Баг-репорт', 'Issue report');
        const title = document.querySelector('h1');
        title.removeAttribute('data-en');
        title.textContent = heading;
        setTitle(heading);
        get('report-cancel').href = cancel;
        get('report-submit').textContent = savedBugId ? t('Сохранить изменения', 'Save changes') : t('Создать', 'Create');
        get('report-another').hidden = Boolean(existing);
        software.options[0].textContent = t('Выберите ПО', 'Select software');
        const selected = severity.value || existing?.severity || 'medium';
        const choices = [...new Set(['medium', 'high', 'low', selected])];
        severity.innerHTML = Workspace.options(choices, (value) => Workspace.priority(value) === '—' ? value : Workspace.priority(value));
        severity.value = selected;
        versions(version.value || existing?.versionId);
    }

    software.addEventListener('change', () => versions());
    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(form);
        const another = event.submitter?.value === 'another';
        const request = {
            title: data.get('title').trim(), description: data.get('description').trim(),
            software_id: software.value, version_id: version.value, environment: data.get('environment').trim(),
            reproduction_steps: data.get('steps').split(/\r?\n/).map((line) => line.trim()).filter(Boolean),
            expected_result: data.get('expected').trim(), actual_result: data.get('actual').trim(), severity: severity.value
        };
        const files = Array.from(filesField?.files ?? []);
        Api.submit(form, message, async () => {
            const endpoint = savedBugId ? Api.bugPath(savedBugId) : Api.projectPath(project.id) + '/bugs';
            const saved = await Api.request(endpoint, { method: savedBugId ? 'PUT' : 'POST', data: request });
            savedBugId = saved.id;
            const failed = new DataTransfer();
            let uploadError;
            for (const file of files) {
                try {
                    savedAttachments.push(await Attachments.upload(saved.id, file));
                } catch (error) {
                    if (error.status === 401) throw error;
                    failed.items.add(file);
                    uploadError ??= error;
                }
            }

            if (failed.files.length) {
                filesField.files = failed.files;
                if (attachmentList) Attachments.renderList(attachmentList, savedAttachments, message);
                get('report-submit').textContent = t('Сохранить изменения', 'Save changes');
                const names = Array.from(failed.files, (file) => file.name).join(', ');
                const reason = Api.message(uploadError);
                Language.setText(message,
                    `Баг ${saved.key} сохранён. Не удалось прикрепить: ${names}. ${reason}`,
                    `Issue ${saved.key} was saved. Could not attach: ${names}. ${reason}`
                );
                return;
            }

            if (another && !existing) {
                savedBugId = null;
                savedAttachments = [];
                attachmentList?.replaceChildren();
                clearTimeout(timer);
                pending?.abort();
                form.reset();
                versions();
                render();
                get('similar-issues').hidden = true;
                Language.setText(get('form-message'), `Баг ${saved.key} создан.`, `Issue ${saved.key} created.`);
                form.elements.title.focus();
            } else {
                location.href = route('bug', { project: project.id, id: saved.id, from, report });
            }
        });
    });

    document.addEventListener('languagechange', render);
    render();
    if (!hasVersions) {
        get('report-submit').disabled = true;
        get('report-another').disabled = true;
        const setup = get('report-setup');
        const setupMessage = get('report-setup-message') || message;
        if (!canManage(project)) {
            Language.setText(setupMessage,
                'Попросите руководителя проекта добавить версию ПО, чтобы завести баг.',
                'Ask the project manager to add a software version before reporting an issue.'
            );
        } else {
            Language.setText(setupMessage,
                'Добавьте версию ПО, чтобы завести баг.',
                'Add a software version before reporting an issue.'
            );
            const link = get('report-setup-link');
            if (link) {
                const values = { project: project.id };
                const [first] = project.software;
                if (!first) {
                    link.href = route('new-software', values);
                    Language.setText(link, 'Добавить ПО и версию', 'Add software and a version');
                } else {
                    link.href = project.software.length === 1
                        ? route('software-details', { ...values, id: first.id })
                        : route('software', values);
                    Language.setText(link, 'Перейти к версиям ПО', 'Open software versions');
                }
                link.hidden = false;
            }
        }
        if (setup) setup.hidden = false;
    }
});
