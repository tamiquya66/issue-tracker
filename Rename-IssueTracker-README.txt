Переименование IssueTracker (.NET) — PowerShell 5.1+

1. Распакуйте IssueTracker.zip рядом с файлом Rename-IssueTracker.ps1:
   D:\Projects\IssueTracker\IssueTracker.sln
   D:\Projects\Rename-IssueTracker.ps1

2. Откройте PowerShell в D:\Projects и выполните:
   .\Rename-IssueTracker.ps1 -NewName MyProject

   Будет создана отдельная папка D:\Projects\MyProject.
   Исходный IssueTracker останется без изменений.

3. По желанию проверяйте сборку сразу:
   .\Rename-IssueTracker.ps1 -NewName MyProject -Build

   При ошибке сборки новая папка сохраняется для исправления ошибок.

4. Можно указать произвольные пути:
   .\Rename-IssueTracker.ps1 -NewName MyProject -SourcePath 'D:\Projects\IssueTracker' -DestinationPath 'D:\Work\MyProject'

Скрипт переименовывает .sln, .csproj, директории проектов, namespaces,
using, ProjectReference и имена сборок/типов в исходниках, включая EF-миграции.
В .env.example меняет Database=template на Database=myproject.
Не копирует .env, settings.local.json, bin, obj и служебные папки IDE.

Имя проекта — единый C# идентификатор без пробелов и дефисов:
MyProject, LearningPlatform, StudentApi.
