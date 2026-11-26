const params = new URLSearchParams(window.location.search);
const role = params.get('role') ?? 'manager';
const demoProject = params.get('project') === 'todo' || !params.has('name');
const roles = params.has('name')
    ? params.getAll('projectRole')
    : [role === 'manager' ? 'Руководитель' : 'Тестировщик'];
const canManage = roles.includes('Руководитель');
const canReport = canManage || roles.includes('Тестировщик');

const project = {
    title: params.get('name') || 'To-do сайт',
    description: demoProject
        ? 'Учебный проект команды. В приложении можно создавать задачи, задавать сроки и приоритеты, а также отслеживать их выполнение.'
        : params.get('description') || 'У проекта пока нет описания.'
};

const facts = demoProject ? [
    ['Ключ проекта', 'TODO'],
    ['Владелец', 'Иванов И.'],
    ['Куратор', 'Кузнецов О.'],
    ['Репозиторий', 'Ссылка не указана'],
    ['Создан', '09.09.2026'],
    ['Обновлён', '08.10.2026']
] : [];

const members = demoProject ? [
    { initials: 'ИИ', name: 'Иванов И.', role: 'Руководитель' },
    { initials: 'ПП', name: 'Петров П.', role: 'Разработчик' },
    { initials: 'СА', name: 'Смирнов А.', role: 'Тестировщик' },
    { initials: 'КО', name: 'Кузнецов О.', role: 'Участник проекта' }
] : [];

const software = demoProject ? [
    { name: 'Веб-версия', platform: 'Веб', code: 'Веб', current: 'v0.3.1', releasedAt: '03.10.2026', next: 'v0.3.2', plannedFor: '13.10.2026', versions: 4 },
    { name: 'Мобильная версия', platform: 'Мобильное приложение', code: 'Моб.', current: 'v0.2.9', releasedAt: '01.10.2026', next: 'v0.3.0', plannedFor: '16.10.2026', versions: 3 }
] : [];

const statuses = {
    new: { label: 'Новый', tone: 'new' },
    review: { label: 'На проверке', tone: 'new' },
    planned: { label: 'Запланирован', tone: 'progress' },
    progress: { label: 'В работе', tone: 'progress' },
    fixed: { label: 'Исправлен', tone: 'fixed' },
    closed: { label: 'Закрыт', tone: 'fixed' },
    rejected: { label: 'Отклонён', tone: 'neutral' }
};

const bugs = demoProject ? [
    { key: 'BUG-42', title: 'Не сохраняется дедлайн при редактировании задачи', status: 'new', priority: 'Высокий', platform: 'Веб', version: 'v0.3.1', attention: true },
    { key: 'BUG-45', title: 'Кнопка «Сохранить» активна при пустой форме', status: 'progress', priority: 'Средний', platform: 'Веб', version: 'v0.3.1', attention: true },
    { key: 'BUG-38', title: 'Список задач не обновляется после приглашения', status: 'fixed', priority: 'Средний', platform: 'Веб', version: 'v0.3.1', attention: true },
    { key: 'BUG-36', title: 'Задачи с прошедшим сроком скрываются после смены фильтра', status: 'review', priority: 'Высокий', platform: 'Моб.', version: 'v0.2.9' },
    { key: 'BUG-31', title: 'Сортировка сбрасывается после перезапуска', status: 'planned', priority: 'Низкий', platform: 'Моб.', version: 'v0.2.9' },
    { key: 'BUG-28', title: 'Сбивается порядок задач при смене приоритета', status: 'closed', priority: 'Средний', platform: 'Веб', version: 'v0.3.1' },
    { key: 'BUG-27', title: 'Отступ у даты в карточке задачи', status: 'rejected', priority: 'Низкий', platform: 'Веб', version: 'v0.3.1' }
] : [];

const tabs = document.querySelectorAll('.overview-nav a');
const backToOverview = document.getElementById('back-to-overview');
const viewNames = ['overview', 'bugs', 'software', 'members'];
let nextBugNumber = demoProject ? 46 : 1;

function updateHeading() {
    document.title = `${project.title} - Squash`;
    document.getElementById('overview-title').textContent = project.title;
    document.getElementById('breadcrumb-project').textContent = project.title;
    document.getElementById('overview-description').textContent = project.description;
}

function setCounts(name, value) {
    document.querySelectorAll(`[data-count="${name}"]`).forEach((count) => {
        count.textContent = value;
    });
}

function addFact(list, name, value, tone) {
    const row = document.createElement('div');
    const label = document.createElement('dt');
    const result = document.createElement('dd');
    label.textContent = name;
    if (tone) {
        label.dataset.tone = tone;
    }
    result.textContent = value;
    row.append(label, result);
    list.append(row);
}

function renderBugs(isOverview) {
    const visibleBugs = isOverview ? bugs.filter((bug) => bug.attention) : bugs;
    const bugRows = document.getElementById('bug-rows');
    const template = document.getElementById('bug-row');
    const summary = document.getElementById('bug-summary-list');
    const newCount = bugs.filter((bug) => bug.status === 'new').length;
    const closedCount = bugs.filter((bug) => ['closed', 'rejected'].includes(bug.status)).length;

    setCounts('bugs', bugs.length);
    document.getElementById('bugs-heading').textContent = isOverview
        ? `Требуют внимания (${visibleBugs.length})`
        : `Баги (${bugs.length})`;
    document.getElementById('bug-table-wrap').hidden = visibleBugs.length === 0;
    document.getElementById('no-bugs').hidden = visibleBugs.length > 0;
    document.getElementById('no-bugs').textContent = isOverview && bugs.length
        ? 'Сейчас нет багов, которые требуют внимания.'
        : 'Здесь пока нет багов.';
    bugRows.replaceChildren();
    visibleBugs.forEach((bug) => {
        const row = template.content.cloneNode(true);
        const status = row.querySelector('.bug-status');
        const priority = row.querySelector('.bug-priority');
        row.querySelector('.bug-key').textContent = bug.key;
        row.querySelector('.bug-title').textContent = bug.title;
        status.textContent = statuses[bug.status].label;
        status.dataset.tone = statuses[bug.status].tone;
        priority.textContent = bug.priority;
        priority.classList.toggle('high', bug.priority === 'Высокий');
        row.querySelector('.bug-platform').textContent = bug.platform ? `${bug.platform} · ${bug.version}` : '—';
        bugRows.append(row);
    });

    summary.replaceChildren();
    addFact(summary, 'Новые, ждут разбора', newCount, 'new');
    addFact(summary, 'Открытые', bugs.length - newCount - closedCount);
    addFact(summary, 'Закрытые и отклонённые', closedCount, 'fixed');
    addFact(summary, 'Всего', bugs.length);
}

function selectView() {
    const hash = window.location.hash.slice(1);
    const view = viewNames.includes(hash) ? hash : 'overview';
    const isOverview = view === 'overview';
    tabs.forEach((tab) => {
        if (tab.hash === `#${view}`) {
            tab.setAttribute('aria-current', 'location');
            if (isOverview && document.activeElement === backToOverview) {
                tab.focus();
            }
        } else {
            tab.removeAttribute('aria-current');
        }
    });
    backToOverview.hidden = isOverview;
    document.getElementById('overview-layout').classList.toggle('single-panel', !isOverview);
    document.getElementById('overview-content').hidden = view === 'members';
    document.getElementById('overview-sidebar').hidden = !isOverview && view !== 'members';
    document.getElementById('description-section').hidden = !isOverview;
    document.getElementById('project-bugs').hidden = !isOverview && view !== 'bugs';
    document.getElementById('project-software').hidden = !isOverview && view !== 'software';
    document.getElementById('project-members').hidden = !isOverview && view !== 'members';
    document.getElementById('bug-summary').hidden = !isOverview;
    document.getElementById('project-details').hidden = !isOverview;
    document.getElementById('all-bugs').hidden = !isOverview;
    renderBugs(isOverview);
}

document.querySelectorAll('.return-to-projects').forEach((link) => {
    link.href = `projects.html?${new URLSearchParams({ role })}`;
});

const roleList = document.getElementById('overview-roles');
roles.forEach((roleName) => {
    const badge = document.createElement('li');
    badge.textContent = roleName;
    roleList.append(badge);
});

const factList = document.getElementById('project-facts');
facts.forEach(([name, value]) => addFact(factList, name, value));
document.getElementById('no-facts').hidden = facts.length > 0;

const softwareList = document.getElementById('software-list');
const softwareTemplate = document.getElementById('software-card');
software.forEach((item) => {
    const card = softwareTemplate.content.cloneNode(true);
    card.querySelector('h3').textContent = item.name;
    card.querySelector('.software-platform').textContent = item.platform;
    card.querySelector('.software-current').textContent = item.current;
    card.querySelector('.software-released-at').textContent = item.releasedAt;
    card.querySelector('.software-next').textContent = item.next;
    card.querySelector('.software-planned-for').textContent = item.plannedFor;
    const openBugs = bugs.filter((bug) => bug.platform === item.code && !['closed', 'rejected'].includes(bug.status));
    const highPriority = openBugs.filter((bug) => bug.priority === 'Высокий').length;
    card.querySelector('.software-counters').textContent = `Открытые: ${openBugs.length} · Высокий приоритет: ${highPriority} · Версии: ${item.versions}`;
    softwareList.append(card);
});
document.getElementById('no-software').hidden = software.length > 0;
setCounts('software', software.length);

const memberList = document.getElementById('member-list');
const memberTemplate = document.getElementById('member-row');
members.forEach((member) => {
    const row = memberTemplate.content.cloneNode(true);
    row.querySelector('.profile-avatar').textContent = member.initials;
    row.querySelector('.member-name').textContent = member.name;
    row.querySelector('.member-role').textContent = member.role;
    memberList.append(row);
});
document.getElementById('no-members').hidden = members.length > 0;
setCounts('members', members.length);

const message = document.getElementById('project-message');
const actions = {
    'edit-project': {
        allowed: canManage,
        open(form) {
            form.elements.name.value = project.title;
            form.elements.description.value = project.description;
        },
        submit(data) {
            project.title = data.get('name').trim();
            project.description = data.get('description').trim() || 'У проекта пока нет описания.';
            updateHeading();
            message.textContent = 'Изменения сохранены в макете.';
        }
    },
    'invite-member': {
        allowed: canManage,
        submit(data) {
            message.textContent = `Приглашение для ${data.get('email')} подготовлено. Отправка доступна после подключения сервера.`;
        }
    },
    'report-bug': {
        allowed: canReport,
        submit(data) {
            bugs.unshift({
                key: `BUG-${nextBugNumber++}`,
                title: data.get('name').trim(),
                status: 'new',
                priority: data.get('priority'),
                attention: true
            });
            selectView();
            message.textContent = 'Баг добавлен в список.';
        }
    }
};

document.querySelectorAll('[data-open-dialog]').forEach((button) => {
    const action = actions[button.dataset.openDialog];
    if (!action.allowed) {
        return;
    }

    button.hidden = false;
    const dialog = document.getElementById(button.dataset.openDialog);
    const form = dialog.querySelector('form');
    button.addEventListener('click', () => {
        form.reset();
        action.open?.(form);
        dialog.showModal();
    });
    form.addEventListener('submit', (event) => {
        if (event.submitter?.formMethod === 'dialog') {
            return;
        }
        event.preventDefault();
        action.submit(new FormData(form));
        dialog.close();
    });
});

window.addEventListener('hashchange', selectView);
updateHeading();
selectView();
