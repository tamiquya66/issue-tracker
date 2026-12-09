Workspace.run(async () => {
    const { context, back, params, route, get, e, status, priority, memberName, date, missing, setTitle, httpUrl } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;
    const from = params.get('from') === 'project' ? 'project' : null;
    const report = params.get('report');
    const previous = report
        ? route('bug-report', { project: project.id, id: report === 'new' ? null : report, from })
        : route(from || 'bugs', { project: project.id });
    const bug = project.bugs.find((item) => item.id === params.get('id'));
    if (!bug) {
        missing(t('Баг не найден.', 'Issue not found.'), previous);
        return;
    }
    const path = Api.bugPath(bug.id);
    const attachmentMessage = get('attachment-message') || get('form-message');
    const [initialComments, history, attachments] = await Promise.all([
        Api.request(path + '/comments'),
        Api.request(path + '/history'),
        Attachments.listForBug(bug.id).catch((error) => {
            if (error.status === 401) throw error;
            Language.setText(attachmentMessage,
                'Не удалось загрузить вложения. Обновите карточку, чтобы повторить попытку.',
                'Could not load attachments. Refresh the issue to try again.'
            );
            return null;
        })
    ]);
    let comments = initialComments;
    const noAttachments = get('no-attachments');
    if (noAttachments) noAttachments.hidden = attachments?.length !== 0;
    get('attachment-form')?.remove();
    if (attachments) Attachments.renderList(get('attachments'), attachments, attachmentMessage);

    function attachmentLink(item) {
        return `<span>${e(item.file_name)} <button class="text-button" type="button" data-attachment="${e(item.id)}">${t('Скачать', 'Download')}</button></span>`;
    }

    function showTab() {
        const showHistory = location.hash === '#history';
        get('bug-details').hidden = showHistory;
        get('history-panel').hidden = !showHistory;
        document.querySelectorAll('.overview-nav a').forEach((link) => {
            if ((link.hash === '#history') === showHistory) link.setAttribute('aria-current', 'location');
            else link.removeAttribute('aria-current');
        });
    }

    function render() {
        const backLabel = report ? t('К форме баг-репорта', 'Back to issue form')
            : from ? t('К обзору проекта', 'Back to project') : t('К списку багов', 'Back to issues');
        get('page-back').innerHTML = back(previous, backLabel);
        get('project-label').textContent = `${project.name} · ${bug.key}`;
        get('bug-title').textContent = bug.title;
        setTitle(`${bug.key} · ${bug.title}`);
        get('page-actions').innerHTML = bug.actions.includes('edit')
            ? `<a class="projects-button" href="${e(route('bug-report', { project: project.id, id: bug.id, from, report }))}">${t('Редактировать', 'Edit')}</a>` : '';
        const details = [
            [t('Описание', 'Description'), bug.description],
            [t('Шаги воспроизведения', 'Steps to reproduce'), bug.steps],
            [t('Ожидаемый результат', 'Expected result'), bug.expected],
            [t('Фактический результат', 'Actual result'), bug.actual],
            [t('Окружение', 'Environment'), bug.environment]
        ];
        get('report-details').innerHTML = details.map(([label, value]) => `<dt>${e(label)}</dt><dd class="preserve-text">${e(value || '—')}</dd>`).join('');
        const software = project.software.find((item) => item.id === bug.softwareId);
        const version = (id) => software?.versions.find((item) => item.id === id)?.name || '—';
        const facts = [
            [t('Статус', 'Status'), status(bug.status)],
            [t('Серьёзность', 'Severity'), priority(bug.severity) === '—' ? bug.severity : priority(bug.severity)],
            [t('Приоритет', 'Priority'), priority(bug.priority)],
            [t('Исполнитель', 'Assignee'), memberName(project, bug.assignee)],
            [t('Дедлайн', 'Deadline'), date(bug.dueDate)],
            [t('ПО', 'Software'), software?.name || '—'],
            [t('Версия', 'Version'), version(bug.versionId)],
            [t('Исправление', 'Fix'), bug.fix?.description || '—'],
            [t('Исправлено в версии', 'Fixed in version'), version(bug.fix?.versionId)]
        ];
        get('planning-details').innerHTML = facts.map(([label, value]) => `<div><dt>${e(label)}</dt><dd>${e(value)}</dd></div>`).join('');
        for (const link of bug.fix?.links || []) {
            const href = httpUrl(link);
            if (href) get('planning-details').insertAdjacentHTML('beforeend', `<div><dt>${t('Коммит или MR', 'Commit or merge request')}</dt><dd><a class="stack-link" href="${e(href)}" target="_blank" rel="noopener noreferrer">${e(link)}</a></dd></div>`);
        }
        get('comments').innerHTML = comments.map((item) => `
            <li><div><strong>${e(memberName(project, item.author_id))}</strong><p class="preserve-text">${e(item.text)}</p>
                ${item.attachments.map(attachmentLink).join(' ')}</div><span class="dim">${date(item.created_at)}</span></li>`).join('');
        const names = { created: t('Баг создан', 'Issue reported'), updated: t('Баг отредактирован', 'Issue edited') };
        get('history-list').innerHTML = history.map((item) => `
            <li><div><strong>${e(names[item.action.toLowerCase()] || item.action)}</strong> · ${e(memberName(project, item.actor_id))}
                ${item.changes.map(({ field }) => `<small class="dim"> · ${e(field)}</small>`).join('')}</div>
                <span class="dim">${date(item.occurred_at)}</span></li>`).join('');
        showTab();
    }

    const commentForm = get('comment-form');
    commentForm.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(commentForm);
        Api.submit(commentForm, get('form-message'), async () => {
            const item = await Api.request(path + '/comments', { method: 'POST', data: { text: data.get('comment').trim() } });
            comments = [...comments, item];
            const files = [...commentForm.elements.attachments.files];
            commentForm.reset();
            try {
                for (const file of files) item.attachments.push(await Attachments.upload(bug.id, file, item.id));
            } finally {
                render();
            }
        });
    });

    document.querySelector('main').addEventListener('click', async (event) => {
        const button = event.target.closest('[data-attachment]');
        if (!button) return;
        const item = comments.flatMap((comment) => comment.attachments)
            .find((entry) => entry.id === button.dataset.attachment);
        if (!item) return;
        try {
            await Attachments.download(item);
        } catch (error) {
            Api.show(get('form-message'), error);
        }
    });
    window.addEventListener('hashchange', showTab);
    document.addEventListener('languagechange', render);
    render();
});
