function isBackdropClick(dialog, event) {
    if (event.target !== dialog) {
        return false;
    }

    const bounds = dialog.getBoundingClientRect();
    return event.clientX < bounds.left || event.clientX >= bounds.right
        || event.clientY < bounds.top || event.clientY >= bounds.bottom;
}

document.querySelectorAll('dialog').forEach((dialog) => {
    let pressedOnBackdrop = false;

    dialog.addEventListener('pointerdown', (event) => {
        pressedOnBackdrop = event.button === 0 && isBackdropClick(dialog, event);
    });

    dialog.addEventListener('click', (event) => {
        const dismiss = pressedOnBackdrop && isBackdropClick(dialog, event);
        pressedOnBackdrop = false;
        if (dismiss) {
            dialog.close();
        }
    });
});
