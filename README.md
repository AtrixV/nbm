#  База данных

Перед запуском необходимо:
1. Установить  PostgreSQL
2. Cоздать Базу данных
   ```SQL
   CREATE DATABASE currency_db;
   ```
3. Создать .env файл в репозитории рядом с главным файлом где задается ключ DB_CONNECTION_STRING - Строка подключения к БД
   Строка выглядит Следующим образом:
   ``` C#
   "Host={host};Port={port};Username={username};Password={yourPassword};Database={dataBase}"
   ```
   где\n
   {host} - хост подключения
   {port} - порт подключения
   {username} - пользователь у которого есть права на внесение изменений в базе данных
   {yourPassword} - пароль пользователя
   {dataBase} - имя базы данных которую создавали ранее. Пункт 2
   

