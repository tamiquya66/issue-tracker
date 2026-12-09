const { get, params, route } = Workspace;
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
const form = document.querySelector('.auth-form');
const recovery = ['password-reset-form', 'reset-password-form'].includes(form?.id);
if (recovery) {
    showMessage('Восстановление пароля пока недоступно.', 'Password recovery is not available yet.');
    form.querySelectorAll('input, button').forEach((control) => { control.disabled = true; });
} else if (params.has('registered')) {
    showMessage('Аккаунт создан. Теперь войдите.', 'Your account was created. You can now sign in.');
}

form?.addEventListener('submit', (event) => {
    event.preventDefault();
    if (recovery) return;
    const data = new FormData(form);
    const password = data.get('password');
    if (data.has('confirmPassword') && password !== data.get('confirmPassword')) {
        showMessage('Пароли не совпадают.', 'Passwords do not match.');
        return;
    }
    const email = data.get('email').trim();
    const target = get('auth-message');
    Api.submit(form, target, async () => {
        message = null;
        target.textContent = '';
        if (form.id === 'register-form') {
            const name = [data.get('firstName').trim(), data.get('lastName').trim()].join(' ');
            await Api.request('/auth/register', { method: 'POST', anonymous: true, data: { name, email, password } });
            location.href = route('login', { registered: 1 });
        } else {
            const session = await Api.request('/auth/login', { method: 'POST', anonymous: true, data: { email, password } });
            Api.start(session.token);
            location.href = route('projects');
        }
    });
});
