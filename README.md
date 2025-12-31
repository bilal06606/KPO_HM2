# FinanceAccounting (консольное приложение)

## Функциональность

- CRUD для:
  - счетов (BankAccount)
  - категорий (Category)
  - операций доходов/расходов (Operation)
- Аналитика:
  - разница доходов и расходов за период
  - группировка доходов и расходов по категориям за период
- Импорт/экспорт всех данных:
  - JSON, YAML, CSV
- Управление данными:
  - пересчет балансов на основе операций
- Статистика:
  - измерение времени выполнения пользовательских сценариев (меню-команд)


## SOLID и GRASP (High Cohesion / Low Coupling)

- Single Responsibility:
  - доменные сущности (BankAccount/Category/Operation) отвечают только за свое состояние
  - репозитории отвечают за хранение
  - фасады отвечают за бизнес-операции и правила
  - импорт/экспорт и статистика вынесены в отдельные модули
- Open/Closed:
  - добавление нового формата импорта/экспорта реализуется через новые классы (IImporter / IExportWriter), без изменения сценариев
- Liskov Substitution:
  - репозитории и импорт/экспорт работают через интерфейсы
- Interface Segregation:
  - отдельные интерфейсы для фасадов, импорта, экспорта, статистики
- Dependency Inversion:
  - зависимости задаются интерфейсами и поставляются через DI-контейнер

High Cohesion / Low Coupling:
- сценарии (команды) зависят от фасадов и не знают деталей хранения/парсинга
- фасады координируют несколько репозиториев, не смешивая UI и инфраструктуру

## GoF паттерны

- Facade:
  - IAccountFacade/ICategoryFacade/IOperationFacade, IAnalyticsFacade, IImportExportFacade, IBalanceFacade
- Command:
  - пользовательские сценарии меню реализованы как ICommand (CreateAccount, CreateOperation и т.д.)
- Decorator:
  - TimedCommandDecorator оборачивает ICommand и измеряет время выполнения
- Template Method:
  - ImporterBase задает общий алгоритм импорта; JsonImporter/YamlImporter/CsvImporter переопределяют Parse
- Visitor:
  - сущности реализуют IVisitable.Accept, экспорт форматов реализован через IExportWriter (Json/Yaml/Csv)
- Factory:
  - DomainFactory создает доменные объекты и централизует валидацию (например, amount > 0)
- Proxy:
  - CachedRepositoryProxy<T> добавляет кэш GetAll поверх репозитория и инвалидацию кэша на изменениях

## Форматы экспорта/импорта

- JSON/YAML: один файл со снапшотом данных.
- CSV: один файл с секциями:
  - `#ACCOUNTS`
  - `#CATEGORIES`
  - `#OPERATIONS`
  Разделитель полей: `;`


## Формат идентификаторов

Во всех сценариях ввод Id выполняется в формате `AAA123` (3 заглавные буквы + 3 цифры).
