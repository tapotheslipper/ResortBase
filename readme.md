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
/Models/
    /ErrorViewModel.cs                     #
/Properties/
    /launchSettings.json                   #
/Views/
    /Home/
        /Index.cshtml                      #
        /Privacy.cshtml                    #
    /Shared/
        /_Layout.cshtml                    #
        /_Layout.cshtml.css                #
        /_ValidationScriptsPartial.cshtml  #
        /Error.cshtml                      #
    /_ViewImports.cshtml                   #
    /_ViewStart.cshtml                     #
/wwwroot/
    /css/
        /site.css                          # стили
    /js/
        /site.js                           # скрипты
    /lib/                                  # библиотеки
    /favicon.ico                           # фавикон
/appsettings.Development.json              #
/appsettings.json                          # настройки приложения
/Program.cs                                # точка входа программы
/readme.md                                 # readme
/ResortBase.csproj                         # файл проекта
```

## Используемые технологии

```
dotnet                                -> 10.0.103
Microsoft.EntityFrameworkCore         -> 10.0.0
Microsoft.EntityFrameworkCore.Sqlite  -> 10.0.0
Microsoft.EntityFrameworkCore.Design  -> 10.0.0
```