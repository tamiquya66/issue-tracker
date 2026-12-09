Workspace.run(() => {
    const { state, get, route, back, renderHeader } = Workspace;
    const { t } = Language;
    const form = get('profile-form');

    for (const key of ['firstName', 'lastName', 'email']) form.elements[key].value = state.profile[key];
    form.elements.emailNotifications.closest('label').hidden = true;
    get('change-password').hidden = true;

    function render() {
        get('page-back').innerHTML = back(route('projects'), t('Мои проекты', 'My projects'));
    }

    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const data = new FormData(form);
        Api.submit(form, get('form-message'), async () => {
            const name = [data.get('firstName').trim(), data.get('lastName').trim()].filter(Boolean).join(' ');
            const updated = await Api.request('/users/' + state.profile.id, {
                method: 'PUT', data: { name, email: data.get('email').trim() }
            });
            state.profile = Api.profile({ ...state.profile, ...updated });
            renderHeader();
            Language.setText(get('form-message'), 'Профиль сохранён.', 'Profile saved.');
        });
    });

    get('sign-out').addEventListener('click', () => {
        Api.clear();
        location.href = route('login');
    });
    document.addEventListener('languagechange', render);
    render();
});
