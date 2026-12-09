Workspace.run(async () => {
    const { get, route, roles, canManage, openBug, roleName, memberRoleNames, date, state, setTitle } = Workspace;
    const { t } = Language;
    const list = get('project-list');
    const heading = get('project-list-title');
    const dialog = get('create-project-dialog');
    const form = get('create-project-form');
    const createButton = document.querySelector('[data-create-project]');
    get('show-archived').closest('label').hidden = true;
    let invitations = [];
    let invitationsError;

    async function refreshInvitations() {
        try {
            invitations = await Api.invitations();
        } catch (error) {
            if (error.status === 401) throw error;
            invitationsError = error;
        }
    }

    function renderInvitations() {
        const invitationList = get('invitation-list');
        const panel = get('invitations-title').closest('section');
        panel.hidden = !invitations.length && !invitationsError;
        get('invitation-count').textContent = invitations.length;
        invitationList.replaceChildren();

        if (invitationsError) {
            const item = document.createElement('li');
            item.setAttribute('role', 'status');
            item.textContent = Api.message(invitationsError);
            invitationList.append(item);
            return;
        }

        for (const invitation of invitations) {
            const row = get('invitation-template').content.cloneNode(true);
            row.querySelector('.invitation-icon').textContent = '↗';
            row.querySelector('h3').textContent = invitation.project_name;
            row.querySelector('p').textContent = t(
                `Пригласил: ${invitation.inviter_name} · ${memberRoleNames(invitation)}`,
                `Invited by ${invitation.inviter_name} · ${memberRoleNames(invitation)}`
            );
            row.querySelector('.invitation-date').textContent = date(invitation.created_at);
            row.querySelector('a').href = route('invitation', { id: invitation.id });
            invitationList.append(row);
        }
    }

    async function refreshProjects() {
        state.projects = (await Api.request('/projects')).map(Api.project);
        await Promise.all(state.projects.map(async (project) => {
            try {
                project.bugs = await Api.bugs(project.id);
                project.hasBugCounts = true;
            } catch (error) {
                if (error.status === 401) throw error;
            }
        }));
    }

    function confirmRemoval(project) {
        Dialogs.confirm({
            title: ['Удалить проект?', 'Delete project?'],
            text: [`Проект «${project.name}» будет удалён.`, `“${project.name}” will be deleted.`],
            action: ['Удалить', 'Delete'],
            danger: true,
            async run() {
                try {
                    await Api.request(Api.projectPath(project.id), { method: 'DELETE' });
                    state.projects = state.projects.filter((item) => item.id !== project.id);
                    render();
                    heading.focus();
                } catch (error) {
                    Api.show(get('projects-message'), error);
                }
            }
        });
    }

    function render() {
        setTitle(t('Мои проекты', 'My projects'));
        renderInvitations();
        heading.textContent = t(`Активные проекты (${state.projects.length})`, `Active projects (${state.projects.length})`);
        get('projects-empty').hidden = state.projects.length > 0;
        get('projects-empty').textContent = t('Здесь пока нет проектов.', 'No projects here yet.');
        list.replaceChildren();

        for (const project of state.projects) {
            const card = get('project-template').content.cloneNode(true);
            card.querySelector('h3').textContent = project.name;
            card.querySelector('.project-description').textContent = project.description || '';
            for (const role of roles(project)) {
                const badge = document.createElement('li');
                badge.textContent = roleName(role);
                card.querySelector('.project-roles').append(badge);
            }
            const open = project.bugs.filter(openBug);
            const stats = {
                open: project.hasBugCounts ? open.length : '—',
                overdue: '—',
                mine: project.hasBugCounts ? open.filter((bug) => bug.assignee === state.profile.id).length : '—'
            };
            card.querySelectorAll('[data-stat]').forEach((value) => { value.textContent = stats[value.dataset.stat]; });
            const menu = card.querySelector('.project-menu');
            menu.hidden = !canManage(project);
            menu.querySelector('summary').setAttribute('aria-label', t(`Действия с проектом «${project.name}»`, `Actions for “${project.name}”`));
            const remove = menu.querySelector('[data-project-action="delete"]');
            remove.hidden = false;
            remove.addEventListener('click', () => {
                menu.open = false;
                confirmRemoval(project);
            });
            card.querySelector('.card-button').href = route('project', { project: project.id });
            list.append(card);
        }
        const card = get('create-project-template').content.cloneNode(true);
        card.querySelector('button').addEventListener('click', () => Dialogs.open(dialog));
        list.append(card);
        Language.apply();
    }

    createButton.hidden = false;
    createButton.addEventListener('click', () => Dialogs.open(dialog));
    form.addEventListener('submit', (event) => {
        if (event.submitter?.formMethod === 'dialog') return;
        event.preventDefault();
        const data = new FormData(form);
        Api.submit(form, get('create-message'), async () => {
            const created = Api.project(await Api.request('/projects', {
                method: 'POST',
                data: { name: data.get('name').trim(), key: data.get('key').trim().toUpperCase(), description: data.get('description').trim() }
            }));
            created.hasBugCounts = true;
            state.projects.unshift(created);
            dialog.close();
            form.reset();
            get('create-message').textContent = '';
            render();
            list.querySelector('.card-button')?.focus();
        });
    });

    document.addEventListener('click', (event) => {
        if (!event.target.closest('.project-menu')) {
            const menu = list.querySelector('.project-menu[open]');
            if (menu) menu.open = false;
        }
    });
    list.addEventListener('keydown', (event) => {
        const menu = event.target.closest('.project-menu[open]');
        if (event.key === 'Escape' && menu) {
            menu.open = false;
            menu.querySelector('summary').focus();
        }
    });
    document.addEventListener('languagechange', render);
    await Promise.all([refreshProjects(), refreshInvitations()]);
    render();
});
