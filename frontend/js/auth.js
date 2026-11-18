document.querySelectorAll('.password-toggle').forEach((button) => {
    const controlledFields = button.getAttribute('aria-controls');

    button.addEventListener('click', () => {
        const showPassword = button.getAttribute('aria-pressed') === 'false';

        controlledFields.split(' ').forEach((id) => {
            const password = document.getElementById(id);
            password.type = showPassword ? 'text' : 'password';
        });

        button.form.querySelectorAll('.password-toggle').forEach((toggle) => {
            if (toggle.getAttribute('aria-controls') === controlledFields) {
                toggle.setAttribute('aria-pressed', String(showPassword));
            }
        });
    });
});

const passwordResetForm = document.getElementById('password-reset-form');

if (passwordResetForm) {
    const status = document.getElementById('password-reset-status');

    passwordResetForm.addEventListener('submit', (event) => {
        event.preventDefault();
        status.textContent = 'Отправка писем пока недоступна.';
    });
}
