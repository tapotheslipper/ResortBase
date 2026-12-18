# readme.md

## ResortBase

Веб-приложение "База Отдыха", написанное студентом в рамках Производственной Практики в колледже.

## Возможности сайта

{Список возможностей}

## Как использовать

### Для исходного кода

1. Клонировать репозиторий:

```bash
git clone https://github.com/tapotheslipper/ResortBase
или
git clone git@github.com:tapotheslipper/ResortBase.git

cd ResortBase
```

2. Убедиться в совместимости версии Dotnet из csproj файла.

3. Установить пакеты-зависимости:

```bash
dotnet restore
```

4. Установить CLI-утилиту "dotnet ef", запустить миграции:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```

5. Собрать и запустить приложение:

```bash
dotnet build
dotnet run
```

## Файловая структура

```
/Controllers/
    /HomeController.cs                     # домашний контроллер
/Data/
    /AppDbContext.cs                       # контекст базы данных
    /DbSeed.cs                             # сидер базы данных
/Migrations/                               # миграции
/Models/
    /Entities/
        /Accomodation.cs                   # модель для таблицы "услуги"
        /Booking.cs                        # модель для таблицы "записи"
        /Callback.cs                       # модель для таблицы "обратная связь"
        /Promotion.cs                      # модель для таблицы "акции"
        /Review.cs                         # модель для таблицы "отзывы"
        /Subscriber.cs                     # модель для таблицы "подписки"
        /User.cs                           # модель для таблицы "пользователи"
    /View/
        /AccomodationCardViewModel.cs      # вид-модель "карточка услуги"
        /ErrorViewModel.cs                 # вид-модель "ошибка"
        /HomeViewModel.cs                  # вид-модель "домашняя страница"
        /ReviewViewModel.cs                # вид-модель "отзыв"
/Properties/
    /launchSettings.json                   #
/Queries/
    /AccomodationQueries.cs                # запросы к таблице "услуги"
    /IAccomodationQueries.cs               # интерфейс запросов к таблице "услуги"
    /IReviewQueries.cs                     # запросы к таблице "отзывы"
    /ReviewQueries.cs                      # интерфейс запросов к таблице "отзывы"
/Services/
    /AccomodationService.cs                # сервис сущности "услуга"
    /IAccomodationService.cs               # интерфейс сервиса сущности "услуга"
    /IReviewService.cs                     # сервис сущности "отзыв"
    /ReviewService.cs                      # интерфейс сервиса сущности "отзыв"
/Views/
    /Home/
        /_About.cshtml                     # частица "о нас"
        /_Callback.cshtml                  # частица "обратная связь"
        /_Hero.cshtml                      # частица "баннер"
        /_HowToGet.cshtml                  # частица "как приехать"
        /_Reviews.cshtml                   # частица "отзывы"
        /_Services.cshtml                  # частица "услуги"
        /Index.cshtml                      # страница "домашняя"
        /Privacy.cshtml                    #
    /Shared/
        /_Footer.cshtml                    # частица "подвал" для корневого шаблона
        /_Header.cshtml                    # частица "шапка" для корневого шаблона
        /_Layout.cshtml                    # корневой шаблон
        /_LayoutSeparator.cshtml           # частица "свисающие листьями" для разделения секций и подвала
        /Error.cshtml                      # страница "ошибка"
    /_ViewImports.cshtml                   # глобальные импорты
    /_ViewStart.cshtml                     # указание на корневой шаблон
/wwwroot/
    /css/
        /base.css                          # стили общие
        /forms.css                         # стили форм
        /home.css                          # стили главной страницы
        /layout.css                        # стили разметки
    /img/                                  # изображения на сайте
    /js/
    /favicon.ico                           # фавикон
/.gitignore
/appsettings.Example.json                  # пример настройек приложения
/appsettings.json                          # настройки приложения
/Program.cs                                # точка входа программы
/readme.md
/ResortBase.csproj                         # файл проекта
/ResortBase.db                             # база данных
```

## Используемые технологии

```
dotnet                                -> 10.0.103
Microsoft.EntityFrameworkCore         -> 10.0.0
Microsoft.EntityFrameworkCore.Sqlite  -> 10.0.0
Microsoft.EntityFrameworkCore.Design  -> 10.0.0
```