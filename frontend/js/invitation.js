Workspace.run(async () => {
    const { params, get, route, back, missing, memberRoleNames, date } = Workspace;
    const { t } = Language;
    const invitationId = params.get('id');
    const invitations = invitationId ? await Api.invitations() : [];
    const invitation = invitations.find((item) => item.id === invitationId);
    if (!invitation) {
        missing(t('Активное приглашение не найдено.', 'No pending invitation was found.'));
        return;
    }

    const form = get('invitation-form');
    function render() {
        get('page-back').innerHTML = back(route('projects'), t('Мои проекты', 'My projects'));
        get('project-label').textContent = invitation.project_key;
        get('invited-project').textContent = invitation.project_name;
        get('inviter').textContent = invitation.inviter_name;
        get('invited-role').textContent = memberRoleNames(invitation);
        get('invited-date').textContent = date(invitation.created_at);
    }

    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const action = event.submitter?.value;
        if (action !== 'accept' && action !== 'decline') return;
        Api.submit(form, get('invitation-message'), async () => {
            await Api.request('/invitations/' + encodeURIComponent(invitation.id) + '/' + action, { method: 'POST' });
            location.href = route('projects');
        });
    });

    document.addEventListener('languagechange', render);
    render();
});
