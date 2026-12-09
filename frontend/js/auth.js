const { get, params, route, state, save } = Workspace;
const { t } = Language;
let message = null;

function showMessage(ru, en) {
    message = [ru, en];
    renderMessage();
}

function renderMessage() {
    const target = get('auth-message') || get('password-reset-status');
    if (target && message) target.textContent = t(...message);
}

document.querySelectorAll('.password-toggle').forEach((button) => {
    const controlledFields = button.getAttribute('aria-controls');
    button.addEventListener('click', () => {
        const show = button.getAttribute('aria-pressed') === 'false';
        controlledFields.split(' ').forEach((id) => { get(id).type = show ? 'text' : 'password'; });
        button.form.querySelectorAll('.password-toggle').forEach((toggle) => {
            if (toggle.getAttribute('aria-controls') === controlledFields) {
                toggle.setAttribute('aria-pressed', String(show));
            }
        });
    });
});

document.addEventListener('languagechange', renderMessage);
if (params.has('reset')) {
    showMessage('Демо сброса завершено. Можно вернуться ко входу.', 'Demo reset complete. You can sign in again.');
}

document.querySelector('.auth-form')?.addEventListener('submit', (event) => {
    event.preventDefault();
    const data = new FormData(event.target);
    if (data.has('confirmPassword') && data.get('password') !== data.get('confirmPassword')) {
        showMessage('Пароли не совпадают.', 'Passwords do not match.');
        return;
    }
    switch (event.target.id) {
        case 'password-reset-form':
            showMessage('Ниже доступен демо-переход к форме нового пароля. Письмо не отправляется.', 'Use the demo link below to open the new password form. No email is sent.');
            get('demo-reset-link').hidden = false;
            get('demo-reset-link').querySelector('a').href = route('reset-password');
            break;
        case 'reset-password-form':
            location.href = route('login', { reset: 1 });
            break;
        case 'register-form':
            Object.assign(state.profile, {
                firstName: data.get('firstName').trim(),
                lastName: data.get('lastName').trim(),
                email: data.get('email').trim()
            });
            save();
            location.href = route('projects');
            break;
        case 'login-form':
            location.href = route('projects');
            break;
    }
});
