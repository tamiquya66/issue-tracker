const InviteMember = {
    setup(project, trigger, feedback) {
        const dialog = document.createElement('dialog');
        dialog.className = 'projects-dialog';
        dialog.setAttribute('aria-labelledby', 'invite-title');
        dialog.innerHTML = `
            <h2 id="invite-title" data-en="Invite member">Пригласить участника</h2>
            <form class="workspace-form">
                <label>Email<input name="email" type="email" required autofocus></label>
                <fieldset class="role-fieldset">
                    <legend data-en="Roles">Роли</legend>
                    <div class="role-options"></div>
                </fieldset>
                <p class="form-message" role="status"></p>
                <div class="dialog-actions">
                    <button class="projects-button" type="button" data-close-dialog data-en="Cancel">Отмена</button>
                    <button class="projects-button primary-button" type="submit" data-en="Send invitation">Пригласить</button>
                </div>
            </form>`;
        document.body.append(dialog);

        const form = dialog.querySelector('form');
        const roleOptions = form.querySelector('.role-options');
        const message = form.querySelector('.form-message');
        const roles = ['manager', 'developer', 'tester', 'member'];

        trigger.addEventListener('click', () => {
            form.reset();
            Language.setText(message, '', '');
            roleOptions.innerHTML = roles.map((role) => `
                <label class="check-field"><input name="role" type="checkbox" value="${role}"${role === 'tester' ? ' checked' : ''}>
                    ${Workspace.e(Workspace.roleName(role))}
                </label>`).join('');
            Dialogs.open(dialog);
        });

        form.addEventListener('submit', (event) => {
            event.preventDefault();
            const data = new FormData(form);
            const selectedRoles = data.getAll('role').map((role) => role.toUpperCase());
            if (!selectedRoles.length) {
                Language.setText(message, 'Выберите хотя бы одну роль.', 'Select at least one role.');
                return;
            }

            Api.submit(form, message, async () => {
                await Api.request(Api.projectPath(project.id) + '/invitations', {
                    method: 'POST',
                    data: { email: data.get('email').trim(), roles: selectedRoles }
                });
                dialog.close();
                Language.setText(feedback, 'Приглашение отправлено.', 'Invitation sent.');
            });
        });
    }
};
