Workspace.run(() => {
    const { context, projectPage, get, route, canManage, e, httpUrl } = Workspace;
    const { t } = Language;
    const project = context();

    function render() {
        projectPage(project);
        get('page-actions').innerHTML = canManage(project)
            ? `<a class="projects-button primary-button" href="${e(route('new-software', { project: project.id }))}">+ ${t('Добавить ПО', 'Add software')}</a>` : '';
        get('no-software').hidden = project.software.length > 0;
        get('software-list').innerHTML = project.software.map((item) => {
            const open = item.open_bugs_count;
            const repository = httpUrl(item.repository);
            return `
                <article class="software-card">
                    <h2>${e(item.name)}</h2>
                    <p class="dim preserve-text">${e(item.description || '')}</p>
                    <p>${repository ? `<a class="stack-link" href="${e(repository)}" target="_blank" rel="noopener noreferrer">${t('Репозиторий', 'Repository')}</a>` : t('Репозиторий не указан', 'Repository not set')}</p>
                    <p class="dim">${t('Версии', 'Versions')}: ${item.versions_count} · ${t('Открытые баги', 'Open issues')}: ${open}</p>
                    <a class="projects-button" href="${e(route('software-details', { project: project.id, id: item.id }))}">${t('Открыть ПО', 'Open software')} →</a>
                </article>`;
        }).join('');
    }

    if (project) {
        document.addEventListener('languagechange', render);
        render();
    }
});
