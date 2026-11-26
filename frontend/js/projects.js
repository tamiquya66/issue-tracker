const role = new URLSearchParams(window.location.search).get('role') ?? 'manager';
const canCreateProject = role === 'manager';

const invitations = [
    {
        icon: 'МП',
        title: 'Мобильное приложение «Баг-трекер»',
        author: 'Иванов И.',
        role: 'Тестировщик',
        date: 'Сегодня'
    },
    {
        icon: 'ВС',
        title: 'Веб-сервис с длинным названием',
        author: 'Петров П.',
        role: 'Тестировщик',
        date: '2 дня назад'
    }
];

const projects = [
    {
        title: 'Трекер багов',
        description: 'Курсовой проект · 5 участников',
        roles: ['Разработчик'],
        managed: true,
        stats: { open: 12, overdue: 3, mine: 5 }
    },
    {
        title: 'Мобильное приложение «CampusNet»',
        description: 'Мобильная разработка · 4 участника',
        roles: ['Тестировщик'],
        stats: { open: 8, overdue: 0, mine: 2 }
    },
    {
        key: 'todo',
        title: 'To-do сайт',
        description: 'Первая практика · 4 участника',
        roles: ['Разработчик'],
        managed: true,
        stats: { open: 5, overdue: 1, mine: 2 }
    },
    {
        title: 'Короткое название',
        description: 'Командный проект · 3 участника',
        roles: ['Тестировщик'],
        managed: true,
        stats: { open: 5, overdue: 1, mine: 0 }
    },
    {
        title: 'Игра на Unity',
        description: 'Командный проект · 4 участника',
        roles: ['Разработчик', 'Тестировщик'],
        stats: { open: 14, overdue: 2, mine: 3 }
    }
];

const invitationList = document.getElementById('invitation-list');
const invitationTemplate = document.getElementById('invitation-template');
const projectList = document.getElementById('project-list');
const projectListTitle = document.getElementById('project-list-title');
const projectTemplate = document.getElementById('project-template');
const showArchived = document.getElementById('show-archived');
const emptyState = document.getElementById('projects-empty');
const detailsDialog = document.getElementById('details-dialog');
const projectActionDialog = document.getElementById('project-action-dialog');
const createDialog = document.getElementById('create-project-dialog');
const createForm = document.getElementById('create-project-form');

function showDetails(title, description) {
    document.getElementById('details-title').textContent = title;
    document.getElementById('details-text').textContent = description;
    detailsDialog.showModal();
}

function confirmProjectRemoval(project, action, menuToggle) {
    const deleting = action === 'delete';
    document.getElementById('project-action-title').textContent = deleting ? 'Удалить проект?' : 'Выйти из проекта?';
    document.getElementById('project-action-text').textContent = deleting
        ? `Проект «${project.title}» будет удалён. Это действие необратимо.`
        : `Проект «${project.title}» исчезнет из вашего списка.`;
    document.getElementById('confirm-project-action').textContent = deleting ? 'Удалить' : 'Выйти';

    menuToggle.focus();
    projectActionDialog.returnValue = '';
    projectActionDialog.showModal();
    projectActionDialog.addEventListener('close', () => {
        if (projectActionDialog.returnValue === 'confirm') {
            const index = projects.indexOf(project);
            if (index !== -1) {
                projects.splice(index, 1);
                renderProjects();
                projectListTitle.focus();
            }
        }
    }, { once: true });
}

function setupProjectMenu(card, project, canManageProject) {
    const menu = card.querySelector('.project-menu');
    const toggle = menu.querySelector('summary');
    toggle.setAttribute('aria-label', `Действия с проектом «${project.title}»`);

    const archive = menu.querySelector('[data-project-action="archive"]');
    archive.hidden = !canManageProject || Boolean(project.archived);
    if (!archive.hidden) {
        archive.addEventListener('click', () => {
            project.archived = true;
            renderProjects();
            projectListTitle.focus();
        });
    }

    const action = canManageProject ? 'delete' : 'leave';
    const remove = menu.querySelector(`[data-project-action="${action}"]`);
    remove.hidden = false;
    remove.addEventListener('click', () => {
        menu.open = false;
        confirmProjectRemoval(project, action, toggle);
    });
}

document.getElementById('invitation-count').textContent = invitations.length;
invitations.forEach((invitation) => {
    const row = invitationTemplate.content.cloneNode(true);
    const description = `Пригласил: ${invitation.author} · Роль: ${invitation.role}`;

    row.querySelector('.invitation-icon').textContent = invitation.icon;
    row.querySelector('h3').textContent = invitation.title;
    row.querySelector('p').textContent = description;
    row.querySelector('.invitation-date').textContent = invitation.date;
    row.querySelector('button').addEventListener('click', () => {
        showDetails(invitation.title, description);
    });
    invitationList.append(row);
});

function renderProjects() {
    const archived = showArchived.checked;
    const visibleProjects = projects.filter((project) => Boolean(project.archived) === archived);
    const title = archived ? 'Архивные проекты' : 'Активные проекты';
    projectListTitle.textContent = `${title} (${visibleProjects.length})`;
    projectList.replaceChildren();
    emptyState.hidden = visibleProjects.length > 0;
    emptyState.textContent = archived ? 'В архиве пока нет проектов.' : 'У вас пока нет активных проектов.';

    visibleProjects.forEach((project) => {
        const card = projectTemplate.content.cloneNode(true);
        const canManageProject = canCreateProject && project.managed;
        const roles = [...project.roles];
        if (canManageProject) {
            roles.unshift('Руководитель');
        }

        card.querySelector('h3').textContent = project.title;
        card.querySelector('.project-description').textContent = project.description;
        const roleList = card.querySelector('.project-roles');
        roles.forEach((name) => {
            const badge = document.createElement('li');
            badge.textContent = name;
            roleList.append(badge);
        });
        card.querySelectorAll('[data-stat]').forEach((value) => {
            value.textContent = project.stats[value.dataset.stat];
        });
        card.querySelector('[data-stat="overdue"]').classList.toggle('has-overdue', project.stats.overdue > 0);
        setupProjectMenu(card, project, canManageProject);
        const params = new URLSearchParams({
            project: project.key ?? '',
            name: project.title,
            description: project.description,
            role
        });
        roles.forEach((name) => params.append('projectRole', name));
        card.querySelector('.card-button').href = `project.html?${params}`;
        projectList.append(card);
    });

    if (canCreateProject && !archived) {
        const card = document.getElementById('create-project-template').content.cloneNode(true);
        card.querySelector('button').addEventListener('click', () => createDialog.showModal());
        projectList.append(card);
    }
}

const createButton = document.querySelector('[data-create-project]');
createButton.hidden = !canCreateProject;
if (canCreateProject) {
    createButton.addEventListener('click', () => createDialog.showModal());
    createForm.addEventListener('submit', (event) => {
        if (event.submitter?.formMethod === 'dialog') {
            return;
        }

        event.preventDefault();
        const data = new FormData(createForm);
        projects.unshift({
            title: data.get('name').trim(),
            description: data.get('description').trim() || 'Новый проект · 1 участник',
            roles: [],
            managed: true,
            stats: { open: 0, overdue: 0, mine: 0 }
        });
        showArchived.checked = false;
        createDialog.close();
        createForm.reset();
        renderProjects();
        projectList.querySelector('.card-button').focus();
    });
}

document.addEventListener('click', (event) => {
    if (!event.target.closest('.project-menu')) {
        const menu = projectList.querySelector('.project-menu[open]');
        if (menu) {
            menu.open = false;
        }
    }
});

projectList.addEventListener('keydown', (event) => {
    const menu = event.target.closest('.project-menu[open]');
    if (event.key === 'Escape' && menu) {
        menu.open = false;
        menu.querySelector('summary').focus();
    }
});

showArchived.addEventListener('change', renderProjects);
renderProjects();
