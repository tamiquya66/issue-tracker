const Dialogs = (() => {
    function backdrop(event) {
        const dialog = event.target;
        if (!(dialog instanceof HTMLDialogElement) || !dialog.open) return null;
        const bounds = dialog.getBoundingClientRect();
        const outside = event.clientX < bounds.left || event.clientX >= bounds.right
            || event.clientY < bounds.top || event.clientY >= bounds.bottom;
        return outside ? dialog : null;
    }

    let pressedOutside;
    document.addEventListener('pointerdown', (event) => {
        pressedOutside = event.button === 0 ? backdrop(event) : null;
    });
    document.addEventListener('click', (event) => {
        if (pressedOutside && pressedOutside === backdrop(event)) pressedOutside.close();
        pressedOutside = null;
        const close = event.target.closest('[data-close-dialog]');
        if (close) close.closest('dialog').close();
    });

    function open(dialog) {
        if (!dialog.querySelector('.language-toggle')) {
            const toggle = document.createElement('button');
            toggle.type = 'button';
            toggle.className = 'language-toggle dialog-language';
            dialog.append(toggle);
        }
        Language.apply();
        dialog.showModal();
    }

    function confirm({ title, text, action, danger = false, run }) {
        const dialog = document.createElement('dialog');
        dialog.className = 'projects-dialog';
        dialog.setAttribute('aria-labelledby', 'confirmation-heading');
        dialog.setAttribute('aria-describedby', 'confirmation-text');
        dialog.innerHTML = `
            <h2 id="confirmation-heading"></h2>
            <p id="confirmation-text"></p>
            <form method="dialog" class="dialog-actions">
                <button class="projects-button" value="cancel" data-en="Cancel" autofocus>Отмена</button>
                <button class="projects-button ${danger ? 'danger-button' : 'primary-button'}" value="confirm"></button>
            </form>`;
        for (const [selector, [ru, en]] of [
            ['h2', title], ['p', text], ['[value="confirm"]', action]
        ]) {
            const element = dialog.querySelector(selector);
            element.textContent = ru;
            element.dataset.en = en;
        }
        dialog.addEventListener('close', () => {
            dialog.remove();
            if (dialog.returnValue === 'confirm') run();
        }, { once: true });
        document.body.append(dialog);
        open(dialog);
    }

    return { open, confirm };
})();
