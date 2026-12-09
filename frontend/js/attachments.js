const Attachments = (() => {
    const imageTypes = new Set(['image/png', 'image/jpeg', 'image/gif', 'image/webp']);
    const listForBug = (bugId) => Api.request(Api.bugPath(bugId) + '/attachments');
    const readFile = (id) => Api.request('/attachments/' + encodeURIComponent(id) + '/download', { blob: true });

    async function upload(bugId, file, commentId) {
        const data = new FormData();
        data.append('file', file);
        if (commentId) data.append('comment_id', commentId);
        return Api.request(Api.bugPath(bugId) + '/attachments', { method: 'POST', data });
    }

    async function download(item) {
        const blob = await readFile(item.id);
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = item.file_name;
        document.body.append(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    function renderList(list, items, feedback) {
        const urls = [];
        const observer = new IntersectionObserver((entries) => {
            for (const entry of entries) {
                if (!entry.isIntersecting) continue;
                const image = entry.target;
                observer.unobserve(image);
                readFile(image.dataset.fileId).then((blob) => {
                    if (!image.isConnected || !imageTypes.has(blob.type)) {
                        image.remove();
                        return;
                    }
                    const url = URL.createObjectURL(blob);
                    urls.push(url);
                    image.src = url;
                }).catch(() => image.remove());
            }
        }, { rootMargin: '160px' });

        window.addEventListener('pagehide', () => {
            observer.disconnect();
            urls.forEach((url) => URL.revokeObjectURL(url));
        }, { once: true });

        list.replaceChildren();
        for (const item of items) {
            const row = document.createElement('li');
            row.className = 'attachment-item';
            if (imageTypes.has(item.media_type)) {
                const image = document.createElement('img');
                image.className = 'attachment-preview';
                image.dataset.fileId = item.id;
                image.alt = item.file_name;
                image.addEventListener('error', () => image.remove(), { once: true });
                row.append(image);
                observer.observe(image);
            }

            const name = document.createElement('span');
            name.className = 'attachment-name';
            name.textContent = item.file_name;
            const button = document.createElement('button');
            button.className = 'text-button';
            button.type = 'button';
            Language.setText(button, 'Скачать', 'Download');
            button.addEventListener('click', () => download(item).catch((error) => Api.show(feedback, error)));
            row.append(name, button);
            list.append(row);
        }
    }

    return { listForBug, upload, download, renderList };
})();
