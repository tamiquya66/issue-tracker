const { state, get, route, back, save, renderHeader } = Workspace;
const { t } = Language;
const form = get('profile-form');
const passwordForm = get('password-form');
const passwordDialog = get('password-dialog');

for (const key of ['firstName', 'lastName', 'email']) form.elements[key].value = state.profile[key];
form.elements.emailNotifications.checked = state.profile.emailNotifications;

function render() {
    get('page-back').innerHTML = back(route('projects'), t('Мои проекты', 'My projects'));
}

form.addEventListener('submit', (event) => {
    event.preventDefault();
    const data = new FormData(form);
    const firstName = data.get('firstName').trim();
    const lastName = data.get('lastName').trim();
    if (!firstName || !lastName) {
        Language.setText(get('form-message'), 'Укажите имя и фамилию.', 'Enter your first and last name.');
        return;
    }
    Object.assign(state.profile, { firstName, lastName, email: data.get('email').trim(), emailNotifications: data.has('emailNotifications') });
    save();
    renderHeader();
    Language.setText(get('form-message'), 'Профиль сохранён.', 'Profile saved.');
});

get('change-password').addEventListener('click', () => {
    passwordForm.reset();
    Language.setText(get('password-message'), '', '');
    Dialogs.open(passwordDialog);
});
passwordForm.addEventListener('submit', (event) => {
    event.preventDefault();
    const data = new FormData(passwordForm);
    if (data.get('password') !== data.get('confirmation')) {
        Language.setText(get('password-message'), 'Пароли не совпадают.', 'Passwords do not match.');
        return;
    }
    passwordForm.reset();
    passwordDialog.close();
    Language.setText(get('form-message'), 'Форма проверена. Смена пароля доступна после подключения сервера.', 'Form checked. Changing your password requires the server connection.');
});
get('sign-out').addEventListener('click', () => { location.href = route('login'); });
document.addEventListener('languagechange', render);
render();
