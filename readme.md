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
    /AccomodationController.cs             # контроллер услуг
    /AuthController.cs                     # контроллер авторизации и аутентификации
    /BookingController.cs                  # контроллер бронирования
    /CallbackController.cs                 # контроллер обратной связи
    /HomeController.cs                     # домашний контроллер
    /ProfileController.cs                  # контроллер профиля
    /PromotionController.cs                # контроллер акций
    /SubscriberController.cs               # контроллер подписок
/Data/
    /AppDbContext.cs                       # контекст базы данных
    /DbSeed.cs                             # сидер базы данных
/Extensions/                               # утилиты
    /ClaimsPrincipalExtensions.cs          # расширение для парсинга контекста ClaimPrincipal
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
        /AccomodationDetailsViewModel.cs   # вид-модель "страница услуги"
        /BookingFormViewModel.cs           # вид-модели бронирования
        /CallbackFormViewModel.cs          # вид-модель "обратная связь"
        /ErrorViewModel.cs                 # вид-модель "ошибка"
        /HomeViewModel.cs                  # вид-модель "домашняя страница"
        /LoginViewModel.cs                 # вид-модель "аутентификация"
        /ProfileViewModel.cs               # вид-модели профиля
        /PromotionViewModel.cs             # вид-модель "карточка акции"
        /RegisterViewModel.cs              # вид-модель "регистрация"
        /ReviewViewModel.cs                # вид-модель "отзыв"
        /SubscribeFormViewModel.cs         # вид-модель "подписка"
/Properties/
    /launchSettings.json                   #
/Queries/
    /AccomodationQueries.cs                # запросы к таблице "услуги"
    /BookingQueries.cs                     # запросы к таблице "бронирования"
    /CallbackQueries.cs                    # запросы к таблице "обратная связь"
    /IAccomodationQueries.cs               # интерфейс запросов к таблице "услуги"
    /IBookingQueries.cs                    # интерфейс запросов к таблице "бронирования"
    /ICallbackQueries.cs                   # интерфейс запросов к таблице "обратная связь"
    /IPromotionQueries.cs                  # интерфейс запросов к таблице "акции"
    /IReviewQueries.cs                     # интерфейс запросов к таблице "отзывы"
    /ISubscriberQueries.cs                 # интерфейс запросов к таблице "подписчики"
    /IUserQueries.cs                       # интерфейс запросов к таблице "пользователи"
    /PromotionQueries.cs                   # запросы к таблице "акции"
    /ReviewQueries.cs                      # запросы к таблице "отзывы"
    /SubscriberQueries.cs                  # запросы к таблице "подписчики"
    /UserQueries.cs                        # запросы к таблице "пользователи"
/Services/
    /AccomodationService.cs                # сервис сущности "услуга"
    /AuthService.cs                        # сервис аутентификации и регистрация сущностей "пользователь"
    /BookingService.cs                     # сервис сущности "бронирование"
    /CallbackService.cs                    # сервис сущности "обратная связь"
    /IAccomodationService.cs               # интерфейс сервиса сущности "услуга"
    /IAuthService.cs                       # интерфейс сервиса аутентификации и регистрации
    /IBookingService.cs                    # интерфейс сервиса сущности "бронирование"
    /ICallbackService.cs                   # интерфейс сервиса сущности "обратная связь"
    /IProfileService.cs                    # интерфейс сервиса профиля
    /IPromotionService.cs                  # интерфейс сервиса сущности "акция"
    /IReviewService.cs                     # интерфейс сервиса сущности "отзыв"
    /ISubscriberService.cs                 # интерфейс сервиса сущности "подписчик"
    /ProfileService.cs                     # сервис профиля
    /PromotionService.cs                   # сервис сущности "акция"
    /ReviewService.cs                      # сервис сущности "отзыв"
    /SubscriberService.cs                  # сервис сущности "подписчик"
/Views/
    /Accomodation/
        /Details.cshtml                    # страница "детали услуги"
    /Auth/
        /Login.cshtml                      # страница "вход"
        /Register.cshtml                   # страница "регистрация"
    /Booking/
        /Index.cshtml                      # страница "бронирование"
    /Home/
        /_About.cshtml                     # частица "о нас"
        /_Callback.cshtml                  # частица "обратная связь"
        /_Hero.cshtml                      # частица "баннер"
        /_HowToGet.cshtml                  # частица "как приехать"
        /_Reviews.cshtml                   # частица "отзывы"
        /_Services.cshtml                  # частица "услуги"
        /Index.cshtml                      # страница "главная"
        /Privacy.cshtml                    #
    /Profile/
        /_Menu.cshtml                      # частица меню профиля
        /Bank.cshtml                       # страница банковских реквизитов профиля
        /Data.cshtml                       # страница личных данных профиля
        /History.cshtml                    # страница истории бронирования профиля
    /Promotion/
        /Index.cshtml                      # страница "акции"
    /Shared/
        /_Footer.cshtml                    # частица "подвал" для корневого шаблона
        /_Header.cshtml                    # частица "шапка" для корневого шаблона
        /_Layout.cshtml                    # корневой шаблон
        /_LayoutSeparator.cshtml           # частица "свисающие листья" для разделения секций и подвала
        /Error.cshtml                      # страница "ошибка"
    /_ViewImports.cshtml                   # глобальные импорты
    /_ViewStart.cshtml                     # указание на корневой шаблон
/wwwroot/
    /css/
        /account.css                       # стили страниц, связанных с аккаунтом
        /base.css                          # стили общие
        /booking.css                       # стили страницы бронирования
        /forms.css                         # стили форм
        /home.css                          # стили главной страницы
        /layout.css                        # стили разметки
        /pages.css                         # стили страниц
    /img/                                  # изображения на сайте
    /js/
        /booking.js                        # скрипты бронирования
    /favicon.ico                           # фавикон
/.gitignore                                #
/appsettings.Example.json                  # пример настройек приложения
/appsettings.json                          # настройки приложения
/Program.cs                                # точка входа программы
/readme.md                                 #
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