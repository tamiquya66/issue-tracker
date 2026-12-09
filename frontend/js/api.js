const Api = (() => {
    const tokenKey = 'squash-access-token';
    const token = () => sessionStorage.getItem(tokenKey);
    const clear = () => sessionStorage.removeItem(tokenKey);

    async function request(path, { method = 'GET', data, anonymous = false, blob = false, signal, prefix = "/api" } = {}) {
        const headers = new Headers();
        if (!anonymous && token()) headers.set('Authorization', 'Bearer ' + token());
        if (data !== undefined && !(data instanceof FormData)) {
            headers.set('Content-Type', 'application/json');
            data = JSON.stringify(data);
        }
        const response = await fetch(prefix + path, { method, body: data, headers, signal });
        if (!response.ok) {
            if (response.status === 401 && !anonymous) {
                clear();
                location.replace('login.html');
            }
            const contentType = response.headers.get('content-type') || '';
            let message = '';
            if (response.status < 500 && contentType.includes('json')) {
                const body = await response.json();
                const validation = Object.values(body?.errors ?? {}).flat().map((issue) =>
                    typeof issue === 'string' ? issue : issue?.message
                );
                message = [...validation, body, body?.message, body?.detail, body?.title]
                    .find((value) => typeof value === 'string' && value.trim()) || '';
            } else if (response.status < 500 && contentType.startsWith('text/plain')) {
                message = await response.text();
            }
            throw Object.assign(new Error(message || ''), { status: response.status });
        }
        if (response.status === 204) return;
        return blob ? response.blob() : response.json();
    }

    function message(error) {
        const { t } = Language;
        if (error.message && error.status) return error.message;
        if (error.status === 403) return t('Недостаточно прав для этого действия.', 'You do not have permission for this action.');
        if (error.status === 404) return t('Запись не найдена.', 'This item was not found.');
        return t('Не удалось выполнить запрос к серверу.', 'The server request failed.');
    }

    function show(target, error) {
        target.removeAttribute('data-en');
        target.textContent = message(error);
    }

    async function submit(form, target, run) {
        if (form.dataset.saving) return;
        form.dataset.saving = 'true';
        const buttons = [...form.querySelectorAll('button')].filter((button) => button.type === 'submit' && !button.disabled);
        buttons.forEach((button) => { button.disabled = true; });
        try {
            await run();
        } catch (error) {
            show(target, error);
        } finally {
            buttons.forEach((button) => { button.disabled = false; });
            delete form.dataset.saving;
        }
    }

    function profile(user) {
        const [firstName = '', ...lastName] = (user.name || '').trim().split(/\s+/);
        return { ...user, firstName, lastName: lastName.join(' ') };
    }

    const projectPath = (id) => '/projects/' + encodeURIComponent(id);
    const bugPath = (id) => '/bugs/' + encodeURIComponent(id);
    const softwarePath = (id) => '/software/' + encodeURIComponent(id);
    const statusNames = {
        new: 'NEW', review: 'UNDER_REVIEW', clarification: 'NEEDS_INFO', planned: 'PLANNED',
        progress: 'IN_PROGRESS', fixed: 'FIXED', closed: 'CLOSED', rejected: 'REJECTED'
    };

    function bug(data) {
        const fix = data.current_fix_attempt;
        return {
            ...data,
            status: Object.keys(statusNames).find((status) => statusNames[status] === data.status) || data.status,
            softwareId: data.software_id, versionId: data.version_id, author: data.author_id,
            assignee: data.assignee_id, createdAt: data.created_at, updatedAt: data.updated_at,
            priority: data.plan?.priority?.toLowerCase(), dueDate: data.plan?.deadline,
            severity: data.severity?.toLowerCase(), steps: data.reproduction_steps?.join('\n'),
            expected: data.expected_result, actual: data.actual_result,
            fix: fix && { ...fix, versionId: fix.version_id },
            actions: data.available_actions || []
        };
    }

    async function bugs(projectId, query = {}, signal) {
        const items = [];
        const params = new URLSearchParams({ ...query, page_size: 100 });
        let page = 1;
        for (;;) {
            params.set('page', page++);
            const result = await request(projectPath(projectId) + '/bugs?' + params, { signal });
            items.push(...result.items.map(bug));
            if (!result.items.length || items.length >= result.total) return items;
        }
    }

    function version(data) {
        return {
            id: data.id, name: data.version_number, status: data.is_released ? 'released' : 'planned',
            date: (data.is_released ? data.released_at : data.planned_release_date)?.slice(0, 10),
            plannedDate: data.planned_release_date?.slice(0, 10)
        };
    }

    function software(data) {
        return { ...data, repository: data.repository_url || '', versions: (data.versions || []).map(version) };
    }

    async function getSoftware(projectId, includeVersions) {
        const list = await softwareRequest(projectPath(projectId) + '/software');
        if (!includeVersions) return list.map(software);
        // List responses carry counts. Load versions only on screens that show or select them.
        return Promise.all(list.map(async (item) => software({
            ...item, versions: await softwareRequest(softwarePath(item.id) + '/versions')
        })));
    }

    // SoftwareController currently exposes routes without the /api prefix.
    const softwareRequest = (path, options) => request(path, { ...options, prefix: '' });

    const roles = (record) => record.roles.map((role) => role.toLowerCase());
    const project = (record) => ({ ...record, roles: roles(record), bugs: [], members: [], software: [] });
    async function invitations() {
        return (await request('/invitations')).map((item) => ({ ...item, roles: roles(item) }));
    }

    async function members(projectId) {
        return (await request(projectPath(projectId) + '/members'))
            .filter((record) => record.is_active)
            .map((record) => ({ ...record, id: record.user_id, roles: roles(record) }));
    }

    return {
        request, token, clear, start: (value) => sessionStorage.setItem(tokenKey, value), message, show, submit, profile,
        projectPath, bugPath, softwarePath, softwareRequest, project, invitations, members, getSoftware, software, version, bugs, bug, statusNames
    };
})();
