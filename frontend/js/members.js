const { context, projectPage, params, get, roles, roleName, memberRoles, memberRoleNames, name, e, state, canManage, date, save, id } = Workspace;
const { t } = Language;
const project = context();

if (project) setup();

function setup() {
    const editable = canManage(project) && !project.archived;
    const dialog = get('member-dialog');
    const form = get('member-form');
    let mode;
    let selected;
    const titles = {
        invite: ['Пригласить участника', 'Invite member'],
        add: ['Добавить участника', 'Add member'],
        edit: ['Изменить роли', 'Change roles']
    };

    function renderRoles(selectedRoles) {
        const labels = ['manager', 'developer', 'tester', 'member'];
        get('member-roles').innerHTML = labels.map((role) => `
            <label class="check-field"><input name="role" type="checkbox" value="${role}"${selectedRoles.includes(role) ? ' checked' : ''}>
                ${e(roleName(role))}
            </label>`).join('');
    }

    function render() {
        projectPage(project);
        get('add-member').hidden = !editable;
        get('invite-member').hidden = !editable;
        get('pending-invitations').hidden = !canManage(project);
        const self = { id: 'me', name: name(), email: state.profile.email };
        get('member-list').innerHTML = [self, ...project.members].map((member) => {
            const isSelf = member.id === 'me';
            const label = isSelf ? roles(project).map(roleName).join(', ') : memberRoleNames(member);
            return `
                <tr>
                    <td>${e(member.name)}${isSelf ? ` <span class="dim">(${t('вы', 'you')})</span>` : ''}</td>
                    <td>${e(member.email)}</td><td><span class="overview-chip">${e(label)}</span></td>
                    <td>${editable && !isSelf ? `
                        <div class="page-actions">
                            <button class="projects-button" type="button" data-change-role="${e(member.id)}">${t('Изменить роли', 'Change roles')}</button>
                            <button class="projects-button" type="button" data-exclude="${e(member.id)}">${t('Исключить', 'Remove')}</button>
                        </div>` : '—'}</td>
                </tr>`;
        }).join('');
        get('pending-list').innerHTML = project.invitations.map((item) => `
            <li>
                <div><strong>${e(item.email)}</strong><p class="dim">${e(memberRoleNames(item))} · ${date(item.date)}</p></div>
                ${editable ? `<div class="page-actions">
                    <button class="projects-button" type="button" data-resend="${e(item.id)}">${t('Повторить', 'Resend')}</button>
                    <button class="projects-button" type="button" data-revoke="${e(item.id)}">${t('Отозвать', 'Revoke')}</button>
                </div>` : ''}
            </li>`).join('') || `<li class="dim">${t('Никто не ожидает ответа.', 'No pending invitations.')}</li>`;
        if (dialog.open) {
            renderRoles(new FormData(form).getAll('role'));
            get('member-title').textContent = t(...titles[mode]);
        }
    }

    function open(modeName, member) {
        mode = modeName;
        selected = member;
        form.reset();
        get('member-title').textContent = t(...titles[mode]);
        Language.setText(get('member-message'), '', '');
        get('member-name-field').hidden = mode !== 'add';
        get('member-email-field').hidden = mode === 'edit';
        form.elements.name.required = mode === 'add';
        form.elements.email.required = mode !== 'edit';
        renderRoles(member ? memberRoles(member) : ['tester']);
        Dialogs.open(dialog);
    }

    if (editable) {
        get('add-member').addEventListener('click', () => open('add'));
        get('invite-member').addEventListener('click', () => open('invite'));
        form.addEventListener('submit', (event) => {
            event.preventDefault();
            const data = new FormData(form);
            const email = data.get('email').trim();
            const selectedRoles = data.getAll('role');
            const fullName = data.get('name').trim();
            if (!selectedRoles.length) {
                Language.setText(get('member-message'), 'Выберите хотя бы одну роль.', 'Select at least one role.');
                return;
            }
            if (mode === 'edit') {
                selected.roles = selectedRoles;
            } else {
                const addresses = [state.profile.email, ...project.members.map((item) => item.email), ...project.invitations.map((item) => item.email)];
                if (addresses.some((address) => address.toLowerCase() === email.toLowerCase()) || (mode === 'add' && !fullName)) {
                    Language.setText(get('member-message'), 'Проверьте имя и адрес. Участник или приглашение с этим email может уже существовать.', 'Check the name and address. This email may already belong to a member or invitation.');
                    return;
                }
                if (mode === 'add') {
                    project.members.push({ id: id(), name: fullName, email, roles: selectedRoles });
                } else {
                    project.invitations.push({ id: id(), email, roles: selectedRoles, date: demoDate() });
                    Language.setText(get('form-message'), 'Приглашение добавлено в список ожидания.', 'The invitation was added to the pending list.');
                }
            }
            save();
            dialog.close();
            render();
        });
        get('member-list').addEventListener('click', (event) => {
            const button = event.target.closest('[data-change-role], [data-exclude]');
            if (!button) return;
            const member = project.members.find((item) => item.id === (button.dataset.changeRole || button.dataset.exclude));
            if (button.dataset.changeRole) {
                open('edit', member);
                return;
            }
            Dialogs.confirm({
                title: ['Исключить участника?', 'Remove the member?'],
                text: [member.name, member.name],
                action: ['Исключить', 'Remove'], danger: true,
                run() {
                    project.members = project.members.filter((item) => item.id !== member.id);
                    project.bugs.forEach((bug) => { if (bug.assignee === member.id) bug.assignee = ''; });
                    save();
                    render();
                }
            });
        });
        get('pending-list').addEventListener('click', (event) => {
            const button = event.target.closest('[data-resend], [data-revoke]');
            if (!button) return;
            const invitation = project.invitations.find((item) => item.id === (button.dataset.resend || button.dataset.revoke));
            if (button.dataset.resend) {
                invitation.date = demoDate();
                save();
                Language.setText(get('form-message'), 'Приглашение обновлено в списке ожидания.', 'Invitation refreshed in the pending list.');
                render();
                return;
            }
            Dialogs.confirm({
                title: ['Отозвать приглашение?', 'Revoke invitation?'],
                text: [invitation.email, invitation.email], action: ['Отозвать', 'Revoke'], danger: true,
                run() {
                    project.invitations = project.invitations.filter((item) => item.id !== invitation.id);
                    save();
                    render();
                }
            });
        });
    }
    document.addEventListener('languagechange', render);
    render();
    if (editable && params.has('invite')) open('invite');
}
