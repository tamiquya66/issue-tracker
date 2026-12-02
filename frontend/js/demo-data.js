const demoDate = (offset = 0) => {
    const date = new Date();
    date.setDate(date.getDate() + offset);
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${date.getFullYear()}-${month}-${day}`;
};

function initialWorkspace() {
    return {
        profile: { firstName: 'Иван', lastName: 'Иванов', email: 'ivan@example.test', emailNotifications: false },
        projects: [
            {
                id: 'tracker', key: 'TRACK', name: 'Трекер багов',
                description: 'Курсовой проект команды', roles: ['manager', 'developer'],
                bugs: [], software: [], members: [], invitations: []
            },
            {
                id: 'campus', key: 'CAMPUS', name: 'Мобильное приложение «CampusNet»',
                description: 'Командный учебный проект', roles: ['tester'],
                bugs: [], software: [], members: [], invitations: []
            },
            {
                id: 'todo', key: 'TODO', name: 'To-do сайт',
                description: 'Учебный проект команды. В приложении можно создавать задачи, задавать сроки и приоритеты, а также отслеживать их выполнение.',
                roles: ['manager', 'developer'],
                createdAt: demoDate(-28), updatedAt: demoDate(-1),
                bugs: [
                    { id: '42', title: 'Не сохраняется дедлайн при редактировании задачи', status: 'new', priority: 'high', softwareId: 'web', version: 'v0.3.1', author: 'smirnov', createdAt: demoDate(-2), description: 'При смене дедлайна дата остаётся прежней.', steps: 'Открыть задачу. Изменить дедлайн и нажать «Сохранить».', expected: 'Новый дедлайн сохранён.', actual: 'Отображается прежний дедлайн.', environment: 'Edge, Windows' },
                    { id: '45', title: 'Кнопка «Сохранить» активна при пустой форме', status: 'progress', priority: 'medium', softwareId: 'web', version: 'v0.3.1', assignee: 'me', author: 'smirnov', dueDate: demoDate(-1), createdAt: demoDate(-4) },
                    { id: '38', title: 'Список задач не обновляется после приглашения', status: 'fixed', priority: 'medium', softwareId: 'web', version: 'v0.3.1', assignee: 'petrov', author: 'smirnov', createdAt: demoDate(-6), resolution: 'Обновление списка после принятия приглашения.' },
                    { id: '36', title: 'Задачи скрываются после смены фильтра', status: 'review', priority: 'high', softwareId: 'mobile', version: 'v0.2.9', author: 'me', createdAt: demoDate(-6) },
                    { id: '31', title: 'Сортировка сбрасывается после перезапуска', status: 'planned', priority: 'low', softwareId: 'mobile', version: 'v0.2.9', author: 'smirnov', dueDate: demoDate(4), createdAt: demoDate(-9) },
                    { id: '28', title: 'Сбивается порядок задач при смене приоритета', status: 'closed', priority: 'medium', softwareId: 'web', version: 'v0.3.1', createdAt: demoDate(-12) }
                ],
                software: [
                    {
                        id: 'web', name: 'Веб-версия', description: 'Клиентское приложение для браузера.',
                        repository: '',
                        versions: [
                            { id: 'web-release', name: 'v0.3.1', status: 'released', date: demoDate(-4) },
                            { id: 'web-next', name: 'v0.3.2', status: 'planned', date: demoDate(8) }
                        ]
                    },
                    {
                        id: 'mobile', name: 'Мобильная версия', description: 'Приложение для телефона.',
                        repository: '',
                        versions: [{ id: 'mobile-release', name: 'v0.2.9', status: 'released', date: demoDate(-7) }]
                    }
                ],
                members: [
                    { id: 'petrov', name: 'Петров П.', email: 'petrov@example.test', role: 'developer' },
                    { id: 'smirnov', name: 'Смирнов А.', email: 'smirnov@example.test', role: 'tester' },
                    { id: 'kuznetsov', name: 'Кузнецов О.', email: 'kuznetsov@example.test', role: 'member' }
                ],
                invitations: [{ id: 'pending-1', email: 'team@example.test', role: 'tester', date: demoDate(-1) }]
            },
            {
                id: 'short', key: 'SHORT', name: 'Короткое название',
                description: 'Командный проект', roles: ['manager', 'tester'],
                bugs: [], software: [], members: [], invitations: []
            },
            {
                id: 'unity', key: 'UNITY', name: 'Игра на Unity',
                description: 'Командный проект', roles: ['developer', 'tester'],
                bugs: [], software: [], members: [], invitations: []
            }
        ],
        invitations: [
            { id: 'mobile-tracker', name: 'Мобильное приложение «Баг-трекер»', key: 'MOBILE', from: 'Иванов И.', role: 'tester', date: demoDate() },
            { id: 'web-service', name: 'Веб-сервис', key: 'WEB', from: 'Петров П.', role: 'developer', date: demoDate(-2) }
        ],
        notifications: [
            { id: 'notice-bug', type: 'bug', project: 'todo', target: '42', name: 'BUG-42', date: demoDate(), read: false },
            { id: 'notice-invitation', type: 'invitation', target: 'mobile-tracker', name: 'Мобильное приложение «Баг-трекер»', date: demoDate(), read: false }
        ]
    };
}
