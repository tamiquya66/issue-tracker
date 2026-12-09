const Attachments = (() => {
    let databasePromise;

    function database() {
        databasePromise ??= new Promise((resolve, reject) => {
            const request = indexedDB.open('squash-attachments', 1);
            request.onupgradeneeded = () => request.result.createObjectStore('files');
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
        return databasePromise;
    }

    async function add(files) {
        const entries = Array.from(files, (file) => ({ id: Workspace.id(), file }));
        if (entries.length === 0) return [];
        const db = await database();
        await new Promise((resolve, reject) => {
            const transaction = db.transaction('files', 'readwrite');
            const store = transaction.objectStore('files');
            for (const entry of entries) store.add(entry.file, entry.id);
            transaction.oncomplete = resolve;
            transaction.onabort = () => reject(transaction.error);
            transaction.onerror = () => reject(transaction.error);
        });
        return entries.map(({ id, file }) => ({ id, name: file.name }));
    }

    async function download(attachment) {
        const db = await database();
        const file = await new Promise((resolve, reject) => {
            const request = db.transaction('files').objectStore('files').get(attachment.id);
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
        if (!file) throw new Error('Attachment not found');
        const url = URL.createObjectURL(file);
        const link = document.createElement('a');
        link.href = url;
        link.download = attachment.name;
        link.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    return { add, download };
})();

document.querySelectorAll('input[type="file"]').forEach((input) => {
    const picker = document.createElement('span');
    const button = document.createElement('span');
    const selection = document.createElement('span');
    picker.className = 'file-picker';
    button.className = 'file-picker-button';
    selection.className = 'file-picker-selection';
    button.setAttribute('aria-hidden', 'true');
    selection.setAttribute('aria-hidden', 'true');
    input.after(picker);
    picker.append(input, button, selection);

    function renderPicker() {
        button.textContent = Language.t('Выбрать файлы', 'Choose files');
        selection.textContent = Array.from(input.files, (file) => file.name).join(', ')
            || Language.t('Файлы не выбраны', 'No files selected');
    }

    input.addEventListener('change', renderPicker);
    input.form.addEventListener('reset', () => queueMicrotask(renderPicker));
    document.addEventListener('languagechange', renderPicker);
    renderPicker();
});
