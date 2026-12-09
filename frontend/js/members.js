Workspace.run(() => {
    const { context, projectPage, params, get, roleName, memberRoleNames, e, state, canManage } = Workspace;
    const { t } = Language;
    const project = context();
    if (!project) return;

    const editable = canManage(project);
    const dialog = get('member-dialog');
    const form = get('member-form');
    const endpoint = Api.projectPath(project.id) + '/members';
    let selected;
    let mode;
    const titles = {
        add: ['Добавить участника', 'Add member'],
        edit: ['Изменить роли', 'Change roles']
    };
    get('pending-invitations').hidden = true;
    get('member-name-field').hidden = true;

    function renderRoles(selectedRoles) {
        get('member-roles').innerHTML = ['manager', 'developer', 'tester', 'member'].map((role) => `
            <label class="check-field"><input name="role" type="checkbox" value="${role}"${selectedRoles.includes(role) ? ' checked' : ''}>
                ${e(roleName(role))}
            </label>`).join('');
    }

    function render() {
        projectPage(project);
        get('add-member').hidden = !editable;
        get('invite-member').hidden = !editable;
        get('member-list').innerHTML = project.members.map((member) => {
            const self = member.id === state.profile.id;
            return `<tr>
                <td>${e(member.name)}${self ? ` <span class="dim">(${t('вы', 'you')})</span>` : ''}</td>
                <td>${e(member.email)}</td><td><span class="overview-chip">${e(memberRoleNames(member))}</span></td>
                <td>${editable && !self ? `<button class="projects-button" type="button" data-change-role="${e(member.id)}">${t('Изменить роли', 'Change roles')}</button>` : '—'}</td>
            </tr>`;
        }).join('');
        if (dialog.open) {
            renderRoles(new FormData(form).getAll('role'));
            setTitle();
        }
    }

    function setTitle() {
        get('member-title').textContent = t(...titles[mode]);
    }

    function open(action, member) {
        mode = action;
        selected = member;
        form.reset();
        setTitle();
        get('member-message').textContent = '';
        get('member-email-field').hidden = Boolean(member);
        form.elements.email.required = !member;
        renderRoles(member?.roles || ['tester']);
        Dialogs.open(dialog);
    }

    async function findAccount(email) {
        for (let page = 1; ; page++) {
            const result = await Api.request('/users?' + new URLSearchParams({ page, limit: 50 }));
            const user = result.items.find((account) => account.email.toLowerCase() === email);
            if (user || !result.items.length || page * result.limit >= result.total) return user;
        }
    }

    if (editable) {
        get('add-member').addEventListener('click', () => open('add'));
        const inviteButton = get('invite-member');
        InviteMember.setup(project, inviteButton, get('form-message'));
        get('member-list').addEventListener('click', (event) => {
            const button = event.target.closest('[data-change-role]');
            if (button) open('edit', project.members.find((item) => item.id === button.dataset.changeRole));
        });
        form.addEventListener('submit', (event) => {
            event.preventDefault();
            const data = new FormData(form);
            const roles = data.getAll('role').map((role) => role.toUpperCase());
            if (!roles.length) {
                Language.setText(get('member-message'), 'Выберите хотя бы одну роль.', 'Select at least one role.');
                return;
            }
            Api.submit(form, get('member-message'), async () => {
                const email = data.get('email').trim();
                const member = selected;
                const user = member || await findAccount(email.toLowerCase());
                if (!user) {
                    Language.setText(get('member-message'), 'Пользователь с таким email не найден.', 'No account has this email address.');
                    return;
                }
                if (!member && project.members.some((item) => item.id === user.id)) {
                    Language.setText(get('member-message'), 'Пользователь уже в проекте.', 'This user is already on the project.');
                    return;
                }
                await Api.request(endpoint, { method: 'PUT', data: { user_id: user.id, roles } });
                dialog.close();
                try {
                    project.members = await Api.members(project.id);
                    render();
                } catch (error) {
                    Api.show(get('form-message'), error);
                }
            });
        });
    }
    document.addEventListener('languagechange', render);
    render();
    if (editable && params.has('invite')) get('invite-member').click();
});
