const { state, get, params, route, back, memberRoles, memberRoleNames, date, save, id, missing } = Workspace;
const { t } = Language;
const invitation = state.invitations.find((item) => item.id === params.get('id'));

function render() {
    if (!invitation) {
        missing(t('Приглашение уже обработано или не найдено.', 'This invitation has already been handled or was not found.'));
        return;
    }
    get('page-back').innerHTML = back(route('projects'), t('Мои проекты', 'My projects'));
    get('invited-project').textContent = invitation.name;
    get('inviter').textContent = invitation.from;
    get('invited-role').textContent = memberRoleNames(invitation);
    get('invited-date').textContent = date(invitation.date);
}

function respond(accepted) {
    if (accepted) {
        state.projects.push({
            id: id(), key: invitation.key, name: invitation.name, description: '',
            roles: memberRoles(invitation), createdAt: demoDate(),
            bugs: [], software: [], members: [], invitations: []
        });
    }
    state.invitations = state.invitations.filter((item) => item.id !== invitation.id);
    state.notifications = state.notifications.filter((item) => !(item.type === 'invitation' && item.target === invitation.id));
    save();
    location.href = route('projects');
}

if (invitation) {
    get('accept').addEventListener('click', () => respond(true));
    get('decline').addEventListener('click', () => respond(false));
}
document.addEventListener('languagechange', render);
render();
