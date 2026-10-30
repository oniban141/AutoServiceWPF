# Автосервис – WPF-приложение для учёта заказ-нарядов

Настольное приложение для автосервиса: клиенты регистрируются, смотрят каталог услуг и оформляют заказ-наряды на ремонт своих автомобилей, а менеджер и администратор ведут все заказы – меняют статус, мастера и состав услуг. Приложение написано на C# (WPF, .NET Framework 4.8) и работает с базой данных MS SQL Server `AutoServiceDB`, разработанной в лабораторной работе № 3.

## Визуальная демонстрация

Скриншоты окон лежат в папке `docs/screenshots`:

| Окно | Файл |
|------|------|
| Авторизация | `docs/screenshots/login.png` |
| Регистрация | `docs/screenshots/register.png` |
| Каталог услуг | `docs/screenshots/services.png` |
| Оформление заказа | `docs/screenshots/order-create.png` |
| Список заказов | `docs/screenshots/orders.png` |
| Пользователи | `docs/screenshots/users.png` |

## Установка

Требования: Windows 10/11, Visual Studio 2022 с рабочей нагрузкой «Разработка классических приложений .NET», .NET Framework 4.8, MS SQL Server (Express или LocalDB) и SQL Server Management Studio.

1. Клонируйте репозиторий:
   ```bash
   git clone https://github.com/oniban141/AutoServiceWPF.git
   cd AutoServiceWPF
   ```
2. Создайте базу данных: в SSMS выполните по очереди скрипты
   ```text
   Database/01_CreateAutoServiceDB.sql   – таблицы и тестовые данные
   Database/02_UsersAndRoles.sql         – роли и учётные записи
   ```
3. Укажите свой сервер в строке подключения `AutoServiceApp/App.config`:
   ```xml
   <add name="AutoServiceDB"
        connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=AutoServiceDB;Integrated Security=True" />
   ```
   Для LocalDB: `Data Source=(localdb)\MSSQLLocalDB`.
4. Откройте `AutoServiceWPF.sln` в Visual Studio и запустите проект (F5).

## Использование

После запуска открывается окно входа. Можно войти, зарегистрироваться как клиент или продолжить как гость.

Тестовые учётные записи:

| Логин | Пароль | Роль |
|-------|--------|------|
| `admin` | `admin123` | Администратор |
| `manager` | `manager123` | Менеджер |
| `ivanov` | `client123` | Клиент (Иванов И. И.) |

Права доступа по ролям:

| Функция | Гость | Клиент | Менеджер | Администратор |
|---------|:-----:|:------:|:--------:|:-------------:|
| Каталог услуг (поиск, фильтр, сортировка) | + | + | + | + |
| Регистрация и вход | + | – | – | – |
| Оформление заказа | – | на свои авто | на любого клиента | на любого клиента |
| Просмотр заказов | – | только свои | все | все |
| Отмена открытого заказа | – | + | – | – |
| Редактирование заказа (статус, мастер, услуги) | – | – | + | + |
| Удаление заказа | – | – | – | + |
| Управление пользователями и ролями | – | – | – | + |

Типовой сценарий клиента: «Регистрация» → вход → «Каталог услуг» → «Оформить заказ» → выбрать автомобиль (или добавить кнопкой «+»), мастера, дату и услуги → «Сохранить» → заказ появится в разделе «Заказы».

Все поля форм проверяются: формат логина, длина и состав пароля, телефон `+7XXXXXXXXXX`, e-mail, госномер `А123ВС77`, VIN из 17 символов, год выпуска, количество услуг от 1 до 100, планируемая дата не раньше даты заказа. Ошибки подключения и ограничений БД перехватываются и выводятся понятным сообщением, необработанные исключения ловит обработчик `App.DispatcherUnhandledException`.

## Структура проекта

```text
AutoServiceWPF/
├── AutoServiceWPF.sln
├── Database/
│   ├── 01_CreateAutoServiceDB.sql   # схема и тестовые данные БД (ЛР № 3)
│   └── 02_UsersAndRoles.sql         # таблицы Roles и Users
└── AutoServiceApp/
    ├── App.xaml(.cs)                # стили и глобальная обработка ошибок
    ├── App.config                   # строка подключения к БД
    ├── MainWindow.xaml(.cs)         # главное окно: меню и Frame для страниц
    ├── Models/                      # User, Role, Service, Car, Client, Master, Order, OrderItem
    ├── Data/                        # Db, UserRepository, CatalogRepository, OrderRepository
    ├── Services/                    # Session (роли), Navigator, Validator, PasswordHasher
    ├── Pages/                       # Login, Register, Services, Orders, OrderEdit, Users
    └── Dialogs/                     # AddCarWindow – добавление автомобиля
```

## Данные

Используется база `AutoServiceDB` (MS SQL Server), приведённая к 3НФ:

| Таблица | Назначение |
|---------|------------|
| `ClientTypes`, `Clients` | клиенты и их типы |
| `Cars` | автомобили клиентов |
| `Masters` | мастера и их специализация |
| `ServiceCategories`, `Services` | справочник услуг с ценой и длительностью |
| `Parts` | запчасти на складе |
| `WorkOrders` | заказ-наряды: даты, автомобиль, мастер, статус, сумма |
| `OrderServices`, `OrderParts` | услуги и запчасти в заказе (связь «многие ко многим») |
| `Payments` | оплаты заказов |
| `Roles`, `Users` | роли и учётные записи приложения |

Пароли хранятся в виде хеша SHA-256. Все запросы параметризованы (`SqlParameter`), изменения заказа выполняются в транзакциях.

## Лицензия

Проект распространяется по лицензии MIT – см. файл [LICENSE](LICENSE).
