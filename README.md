# hoteltower
rezerwacja pokoju w hotelu Tower

## Opis projektu

hoteltower to aplikacja ASP.NET Core Web API
umożliwiająca rejestrację użytkowników i rezerwację pokoju w Hotelu Tower

## Technologie

- C#
- ASP.NET Core Web API
- Entity Framework Core
- MsSql
- MediatR
- FluentValidation
- CQRS
- Grpc

## Wymagania

Do uruchomienia projektu potrzebujesz:

- .NET 10 SDK (wersja stabilna; wybór SDK określa `global.json`)
- MsSql

## Uruchomienie

1. Sklonuj repozytorium.
2. Skonfiguruj połączenie z bazą danych.
3. Otwórz terminal w katalogu projektu.
4. Uruchom aplikację:

   dotnet build src/hoteltower.sln
   dotnet run --project src/services/Register/src/Register.Api/Register.Api.csproj

   W drugim terminalu uruchom serwis rezerwacji:

   dotnet run --project src/services/Book/src/Book.Api/Book.Api.csproj

## Testy

Aby uruchomić testy, wykonaj:

dotnet test src/hoteltower.sln

## Dokumentacja API

Dokumentacja API może być dostępna przez Swagger/OpenAPI
