# Строка для создания миграции
Add-Migration MigrationName
or
Add-Migration MigrationName -Project LessonsSheet.Context.SQLite

# Строка для обновления миграции
Update-Database

# Алгоритм пересоздания миграций
1) Выполнить изменения модели (желательно комитнуть)
2) Удалить папку Migrations из LessonsSheet.Context.SQLite
3) Удалить файл LessonsSheet.db из главного проекта
4) Выполнить в консоли диспетчера пакетов: Add-Migration InitialCreate (проект по умолчанию возможно должен стоять DataLayer\LessonsSheet.Context.SQLite)
5) Выполнить в консоли диспетчера пакетов: Update-Database
6) У файла LessonsSheet.db установить значение "Копировать в выходной каталог" на нужное