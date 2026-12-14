# `White.Functional` – Technikai Specifikáció

> **Megjegyzés indulás előtt:** Cseréld le a `White` helyőrzőt a saját, ékezet nélküli vezetéknevedre (pl. `Kovacs`) ebben a fájlban és a projektnevekben.

## 1. Cél és alapelvek

Könnyűsúlyú, zéró-függőségű, ROP-mentes (Railway-Oriented Programming nélküli) hibakezelési alapcsomag modern .NET alkalmazásokhoz.

- **Target Framework:** `net8.0`
- **Fordító beállítások:** `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
- **Külső függőségek:** 0 (csak .NET BCL)
- **Allokáció:** `Result` és `Result<T>` legyen `readonly struct` (nincs heap-allokáció a hot path-on).
- **`default` biztonság:** Egy `default(Result)` vagy `default(Result<T>)` példány **nem** lehet sikeres. A belső mező `_isSuccess` (`false` alapértelmezéssel), hibaként pedig `Error.Uninitialized` adódik vissza.
- **Kizárt elemek (NE implementáld):** `Maybe<T>`, `Bind`, `Map`, `Tap`, `Ensure`, `Task`/`ValueTask` overloadok, `Entity`, `ValueObject`, JSON konverterek.

---

## 2. Projektstruktúra

```text
White.Functional.sln
├── src/
│   └── White.Functional/
│       ├── White.Functional.csproj
│       ├── ErrorType.cs
│       ├── Error.cs
│       ├── ValidationError.cs
│       ├── IResult.cs
│       ├── Result.cs
│       ├── ResultOfT.cs
│       └── ResultExtensions.cs
└── tests/
    └── White.Functional.Tests/
        ├── White.Functional.Tests.csproj   (xUnit)
        ├── ErrorTests.cs
        ├── ResultTests.cs
        ├── ResultOfTTests.cs
        └── ResultExtensionsTests.cs
```

---

## 3. Típusok specifikációja

### 3.1. `ErrorType.cs`

```csharp
namespace White.Functional;

public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5
}
```

### 3.2. `Error.cs`

- `public record Error(string Code, string Message, ErrorType Type = ErrorType.Failure)` (nem `sealed`, mert a `ValidationError` örököl belőle).
- Statikus példányok:
  - `public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);`
  - `public static readonly Error Uninitialized = new("Result.Uninitialized", "Result was not initialized.", ErrorType.Failure);`
- Statikus factory metódusok:
  - `Failure(string code, string message)` -> `ErrorType.Failure`
  - `Validation(string code, string message)` -> `ErrorType.Validation`
  - `NotFound(string code, string message)` -> `ErrorType.NotFound`
  - `Conflict(string code, string message)` -> `ErrorType.Conflict`
  - `Unauthorized(string code, string message)` -> `ErrorType.Unauthorized`
  - `Forbidden(string code, string message)` -> `ErrorType.Forbidden`

### 3.3. `ValidationError.cs`

- `public sealed record ValidationError : Error`
- Property: `public IReadOnlyList<Error> Errors { get; }`
- Konstruktor: `public ValidationError(IReadOnlyList<Error> errors) : base("Validation.Multiple", "One or more validation errors occurred.", ErrorType.Validation)`
- Validáció: `ArgumentNullException.ThrowIfNull(errors);`

### 3.4. `IResult.cs`

```csharp
namespace White.Functional;

public interface IResult
{
    bool IsSuccess { get; }
    bool IsFailure { get; }
    Error Error { get; }
}
```

### 3.5. `Result.cs`

- `public readonly struct Result : IResult`
- Belső mezők: `private readonly bool _isSuccess;` és `private readonly Error? _error;`
- Propertyk:
  - `public bool IsSuccess => _isSuccess;`
  - `public bool IsFailure => !_isSuccess;`
  - `public Error Error => _isSuccess ? Error.None : (_error ?? Error.Uninitialized);`
- Invariánsok a privát konstruktorban:
  - `isSuccess && error != Error.None` -> `ArgumentException`
  - `!isSuccess && (error is null || error == Error.None)` -> `ArgumentException`
- Factory metódusok:
  - `public static Result Success()`
  - `public static Result Failure(Error error)`
  - `public static Result<T> Success<T>(T value)`
  - `public static Result<T> Failure<T>(Error error)`
- Implicit operátor:
  - `public static implicit operator Result(Error error) => Failure(error);`

### 3.6. `ResultOfT.cs` (`Result<T>`)

- `public readonly struct Result<T> : IResult`
- Belső mezők: `private readonly bool _isSuccess;`, `private readonly T? _value;`, `private readonly Error? _error;`
- Propertyk:
  - `public bool IsSuccess => _isSuccess;`
  - `public bool IsFailure => !_isSuccess;`
  - `public Error Error => _isSuccess ? Error.None : (_error ?? Error.Uninitialized);`
  - `public T Value => _isSuccess ? _value! : throw new InvalidOperationException($"Cannot access Value of a failed Result. Error: {Error.Code}");`
- Invariánsok:
  - Failure konstruktorban `error is null || error == Error.None` -> `ArgumentException`.
- Factory metódusok:
  - `public static Result<T> Success(T value)`
  - `public static Result<T> Failure(Error error)`
- Implicit operátorok:
  - `public static implicit operator Result<T>(T value) => Success(value);`
  - `public static implicit operator Result<T>(Error error) => Failure(error);`

### 3.7. `ResultExtensions.cs`

Szinkron kiegészítő metódusok:

1. **`Match`:**
   - `public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<Error, TOut> onFailure)`
   - `public static TOut Match<T, TOut>(this Result<T> result, Func<T, TOut> onSuccess, Func<Error, TOut> onFailure)`
2. **`Combine`:**
   - `public static Result Combine(params IResult[] results)`
   - Működés:
     - Ha `results` üres -> `Result.Success()`.
     - Összegyűjti az összes `IsFailure` elem hibáját egy listába.
     - Ha egy elem hibája `ValidationError`, akkor annak belső `Errors` elemeit adja hozzá (lapítás / flattening).
     - 0 hiba -> `Result.Success()`.
     - 1 hiba -> `Result.Failure(errors[0])` (nem csomagolja feleslegesen `ValidationError`-ba).
     - 2 vagy több hiba -> `Result.Failure(new ValidationError(errors))`.

---

## 4. Aider Promptok (lépésről lépésre)

Indítsd az Aidert a repó gyökeréből:

```bash
aider --read SPEC.md
```

### 1. prompt – Error típusok és tesztek
> Implementáld a `SPEC.md` 3.1, 3.2 és 3.3 pontjait (`ErrorType`, `Error`, `ValidationError`) a `src/White.Functional` projektben. Írd meg hozzá az `ErrorTests.cs` xUnit teszteket a tesztprojektben (értékalapú egyenlőség, minden factory metódus, `Error.None`, `Error.Uninitialized`, `ValidationError` null-ellenőrzés). Futtasd a `dotnet test` parancsot, és ellenőrizd, hogy nincs fordítási figyelmeztetés.

### 2. prompt – `IResult`, `Result`, `Result<T>` és tesztek
> Implementáld a `SPEC.md` 3.4, 3.5 és 3.6 pontjait (`IResult`, `Result`, `Result<T>`). Írd meg a `ResultTests.cs` és `ResultOfTTests.cs` teszteket az alábbi esetekre:
> - `default(Result)` és `default(Result<int>)` esetén `IsFailure == true` és `Error == Error.Uninitialized`
> - `Result.Failure(Error.None)` és `Result<int>.Failure(Error.None)` esetén `ArgumentException`
> - sikertelen `Result<T>.Value` elérésekor `InvalidOperationException`
> - implicit konverziók (`Error` -> `Result`, `T` -> `Result<T>`, `Error` -> `Result<T>`)
> Futtasd a `dotnet test` parancsot.

### 3. prompt – `Match`, `Combine` és tesztek
> Implementáld a `SPEC.md` 3.7 pontját (`ResultExtensions.cs` – `Match` és `Combine`). Írd meg a `ResultExtensionsTests.cs` teszteket:
> - `Match` siker és hiba ág mind `Result`, mind `Result<T>` esetén
> - `Combine` 0 hibával (Success), 1 hibával (eredeti `Error` visszaadása), 2+ hibával (`ValidationError`), beágyazott `ValidationError` lapításával, valamint vegyes típusok (`Result`, `Result<string>`, `Result<int>`) kombinálásával.
> Futtasd a `dotnet test` parancsot.

### 4. prompt – Dokumentáció AI-fogyasztáshoz (`API_REFERENCE.md` és `README.md`)
> Készíts egy rövid, tömör `API_REFERENCE.md` fájlt a repó gyökerébe, amely kizárólag a publikus típusok szignatúráit és 2 rövid C# példát (Early Return és `Match` + `Combine`) tartalmazza, hogy más projektek AI-instrukcióiba közvetlenül bemásolható legyen. Készíts egy rövid `README.md`-t is a NuGet csomaghoz.