const { context, projectPage, params, route, get, e, canManage, roles, status, priority, memberName, date, save, notify, missing, setTitle, httpUrl } = Workspace;
const { t } = Language;
const project = context();
const bug = project?.bugs.find((item) => item.id === params.get('id'));

if (project && bug) {
    setupBug();
} else if (project) {
    missing(t('Баг не найден.', 'Issue not found.'), route('bugs', { project: project.id }));
}

function setupBug() {
    const manager = canManage(project);
    const developer = roles(project).includes('developer');
    const tester = roles(project).includes('tester');
    const dialog = get('bug-action');
    const actionForm = get('action-form');
    const actions = {
        plan: { label: ['Спланировать', 'Plan'], next: 'planned', inputs: ['dueDate', 'assignee', 'priority'] },
        reject: { label: ['Отклонить', 'Reject'], next: 'rejected', inputs: ['note'], note: ['Причина отклонения', 'Reason for rejection'] },
        clarify: { label: ['Запросить уточнение', 'Request clarification'], next: 'clarification', inputs: ['note'], note: ['Что нужно уточнить?', 'What needs clarification?'] },
        answer: { label: ['Ответить', 'Answer'], next: null, inputs: ['note'], note: ['Уточнение', 'Clarification'] },
        take: { label: ['Взять в работу', 'Start work'], next: 'progress', inputs: [] },
        fix: { label: ['Исправлено', 'Mark fixed'], next: 'fixed', inputs: ['note', 'fixedVersion', 'fixLink'], note: ['Описание исправления', 'Description of the fix'] },
        close: { label: ['Закрыть', 'Close issue'], next: 'closed', inputs: [] },
        rework: { label: ['Вернуть на доработку', 'Return for rework'], next: 'progress', inputs: ['note'], note: ['Что осталось исправить?', 'What still needs fixing?'] }
    };
    let selected;

    function availableActions() {
        const allowed = [];
        const ownWork = bug.assignee === 'me';
        if (manager && ['new', 'review', 'planned'].includes(bug.status)) allowed.push('plan', 'reject', 'clarify');
        if (bug.status === 'clarification' && (bug.author === 'me' || tester)) allowed.push('answer');
        if (developer && bug.status === 'planned' && (!bug.assignee || ownWork)) allowed.push('take');
        if (developer && bug.status === 'progress' && ownWork) allowed.push('fix');
        if ((tester || manager) && bug.status === 'fixed') allowed.push('close', 'rework');
        return allowed;
    }

    function render() {
        projectPage(project, 'bugs', t('К списку багов', 'Back to issues'));
        get('project-label').textContent = `${project.name} · BUG-${bug.id}`;
        get('bug-title').textContent = bug.title;
        setTitle(`BUG-${bug.id} · ${bug.title}`);
        const controls = [];
        if (!project.archived) {
            if (manager || bug.author === 'me') {
                controls.push(`<a class="projects-button" href="${e(route('bug-report', { project: project.id, id: bug.id }))}">${t('Редактировать', 'Edit')}</a>`);
            }
            for (const key of availableActions()) {
                controls.push(`<button class="projects-button" type="button" data-bug-action="${key}">${t(...actions[key].label)}</button>`);
            }
        }
        get('page-actions').innerHTML = controls.join('');
        const details = [
            [t('Описание', 'Description'), bug.description],
            [t('Шаги воспроизведения', 'Steps to reproduce'), bug.steps],
            [t('Ожидаемый результат', 'Expected result'), bug.expected],
            [t('Фактический результат', 'Actual result'), bug.actual],
            [t('Окружение', 'Environment'), bug.environment]
        ];
        get('report-details').innerHTML = details.map(([label, value]) => `<dt>${e(label)}</dt><dd class="preserve-text">${e(value || '—')}</dd>`).join('');
        const facts = [
            [t('Статус', 'Status'), status(bug.status)],
            [t('Приоритет', 'Priority'), priority(bug.priority)],
            [t('Исполнитель', 'Assignee'), memberName(project, bug.assignee)],
            [t('Дедлайн', 'Deadline'), date(bug.dueDate)],
            [t('ПО', 'Software'), project.software.find((item) => item.id === bug.softwareId)?.name || '—'],
            [t('Версия', 'Version'), bug.version || '—'],
            [t('Исправление', 'Fix'), bug.resolution || '—'],
            [t('Исправлено в версии', 'Fixed in version'), bug.fixedVersion || '—'],
            [t('Уточнение', 'Clarification'), bug.clarification || '—']
        ];
        get('planning-details').innerHTML = facts.map(([label, value]) => `<div><dt>${e(label)}</dt><dd>${e(value)}</dd></div>`).join('');
        const fixLink = httpUrl(bug.fixLink);
        if (fixLink) {
            get('planning-details').insertAdjacentHTML('beforeend', `<div><dt>${t('Коммит или MR', 'Commit or merge request')}</dt><dd><a class="stack-link" href="${e(fixLink)}" target="_blank" rel="noopener noreferrer">${t('Открыть', 'Open')}</a></dd></div>`);
        }
        get('attachments').innerHTML = (bug.attachments || []).map((item) => `
            <li>${e(item.name)} <button class="text-button" type="button" data-attachment="${e(item.id)}">${t('Скачать', 'Download')}</button></li>`).join('');
        get('comments').innerHTML = (bug.comments || []).map((item) => `
            <li><div><strong>${e(memberName(project, item.author))}</strong><p class="preserve-text">${e(item.text)}</p></div><span class="dim">${date(item.date)}</span></li>`).join('');
        get('comment-form').hidden = Boolean(project.archived);
        get('attachment-form').hidden = Boolean(project.archived);
        const history = [{ actor: bug.author, date: bug.createdAt }, ...(bug.history || [])];
        get('history-list').innerHTML = history.map((item) => {
            const label = item.action === 'edit' ? t('Редактирование', 'Issue edited')
                : item.action ? t(...actions[item.action].label)
                : t('Баг создан', 'Issue reported');
            return `<li><div><strong>${e(label)}</strong> · ${e(memberName(project, item.actor))}${item.note ? `<p class="preserve-text">${e(item.note)}</p>` : ''}</div><span class="dim">${date(item.date)}</span></li>`;
        }).join('');
        if (selected && dialog.open) get('action-title').textContent = t(...actions[selected].label);
        showTab();
    }

    function showTab() {
        const history = location.hash === '#history';
        get('bug-details').hidden = history;
        get('history-panel').hidden = !history;
        document.querySelectorAll('.overview-nav a').forEach((link) => {
            if ((link.hash === '#history') === history) link.setAttribute('aria-current', 'location');
            else link.removeAttribute('aria-current');
        });
    }

    function openAction(key) {
        selected = key;
        const action = actions[key];
        get('action-title').textContent = t(...action.label);
        const people = project.members.filter((member) => Workspace.memberRoles(member).includes('developer'));
        if (developer) people.unshift({ id: 'me', name: memberName(project, 'me') });
        const inputs = {
            dueDate: '<label><span data-en="Deadline">Дедлайн</span><input type="date" name="dueDate"></label>',
            assignee: `<label><span data-en="Assignee">Исполнитель</span><select name="assignee"><option value="" data-en="Unassigned">Свободен</option>${people.map((item) => `<option value="${e(item.id)}">${e(item.name)}</option>`).join('')}</select></label>`,
            priority: `<label>
                <span data-en="Priority">Приоритет</span>
                <select name="priority">
                    <option value="high" data-en="High">Высокий</option>
                    <option value="medium" data-en="Medium">Средний</option>
                    <option value="low" data-en="Low">Низкий</option>
                </select>
            </label>`,
            fixedVersion: '<label><span data-en="Fixed in version">Исправлено в версии</span><input name="fixedVersion" placeholder="v1.0.0"></label>',
            fixLink: '<label><span data-en="Commit or merge request link">Ссылка на коммит или MR</span><input name="fixLink" type="url" placeholder="https://"></label>',
            note: action.note ? `<label class="full-field"><span data-en="${e(action.note[1])}">${e(action.note[0])}</span><textarea name="note" required></textarea></label>` : ''
        };
        get('action-fields').innerHTML = action.inputs.map((field) => inputs[field]).join('');
        if (actionForm.elements.dueDate) actionForm.elements.dueDate.value = bug.dueDate || '';
        if (actionForm.elements.assignee) actionForm.elements.assignee.value = bug.assignee || '';
        if (actionForm.elements.priority) actionForm.elements.priority.value = bug.priority;
        Language.setText(get('action-message'), '', '');
        Dialogs.open(dialog);
    }

    get('page-actions').addEventListener('click', (event) => {
        const button = event.target.closest('[data-bug-action]');
        if (button) openAction(button.dataset.bugAction);
    });
    actionForm.addEventListener('submit', (event) => {
        event.preventDefault();
        if (!availableActions().includes(selected) || project.archived) return;
        const data = new FormData(actionForm);
        const note = data.get('note')?.trim();
        if (data.has('note') && !note) return;
        if (selected === 'clarify') {
            bug.resume = bug.status;
            bug.clarification = note;
        }
        if (selected === 'plan') {
            bug.dueDate = data.get('dueDate');
            bug.assignee = data.get('assignee');
            bug.priority = data.get('priority');
        }
        if (selected === 'take') bug.assignee = 'me';
        if (selected === 'fix') {
            const link = data.get('fixLink').trim();
            if (link && !httpUrl(link)) {
                Language.setText(get('action-message'), 'Используйте ссылку HTTP или HTTPS.', 'Use an HTTP or HTTPS URL.');
                return;
            }
            bug.resolution = note;
            bug.fixedVersion = data.get('fixedVersion').trim();
            bug.fixLink = link;
        }
        bug.status = actions[selected].next || bug.resume || 'review';
        (bug.history ??= []).push({ action: selected, actor: 'me', date: demoDate(), note });
        notify('bug', { project: project.id, target: bug.id, name: `BUG-${bug.id} · ${bug.title}` });
        save();
        dialog.close();
        Workspace.renderHeader();
        render();
    });
    get('comment-form').addEventListener('submit', (event) => {
        event.preventDefault();
        const text = event.target.elements.comment.value.trim();
        if (!text) return;
        (bug.comments ??= []).push({ text, author: 'me', date: demoDate() });
        save();
        event.target.reset();
        render();
    });
    get('attachment-form').addEventListener('submit', async (event) => {
        event.preventDefault();
        const form = event.target;
        const button = form.querySelector('button');
        button.disabled = true;
        try {
            const attachments = await Attachments.add(form.elements.attachments.files);
            (bug.attachments ??= []).push(...attachments);
            save();
            form.reset();
            render();
        } catch {
            Language.setText(get('form-message'), 'Не удалось добавить файлы.', 'Could not attach files.');
        } finally {
            button.disabled = false;
        }
    });
    get('attachments').addEventListener('click', async (event) => {
        const button = event.target.closest('[data-attachment]');
        if (!button) return;
        try {
            await Attachments.download(bug.attachments.find((item) => item.id === button.dataset.attachment));
        } catch {
            Language.setText(get('form-message'), 'Файл недоступен.', 'File unavailable.');
        }
    });
    window.addEventListener('hashchange', showTab);
    document.addEventListener('languagechange', render);
    render();
}
