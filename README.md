# CinemaSearchBridge

A CinemaSearchBridge egy full-stack filmkereső alkalmazás, amely egy technikai tesztfeladathoz készült.

Az alkalmazás célja, hogy két különböző külső filmes API-ból kérjen le adatokat, majd azokat egységes formátumban szolgáltassa ki egy saját REST API-n keresztül.

A felhasznált külső API-k:

- OMDb API
- TMDB API

A backend fő célja a gyors válaszidő, a cache használata, a keresések naplózása és a jól strukturált, bővíthető felépítés.

A frontend egy Angular alkalmazás, amelyen keresztül a felhasználó filmeket tud keresni a backend API segítségével.

---

## Használt technológiák

### Backend

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- IMemoryCache
- Swagger / OpenAPI
- xUnit

### Frontend

- Angular
- TypeScript
- HTML / CSS
- Angular HttpClient
- Jasmine / Karma tesztek

---

## Előfeltételek

A projekt futtatásához az alábbiak szükségesek:

- .NET 8 SDK
- SQL Server LocalDB vagy SQL Server Express
- Node.js és npm
- Angular CLI
- OMDb API kulcs
- TMDB API kulcs

Ha az `ng` parancs nem érhető el, az Angular CLI telepíthető:

```bash
npm install -g @angular/cli
```

Ha a `dotnet ef` parancs nem érhető el, az EF Core CLI telepíthető:

```bash
dotnet tool install --global dotnet-ef
```

vagy frissíthető:

```bash
dotnet tool update --global dotnet-ef
```

Fontos: a LocalDB használata elsősorban Windows fejlesztői környezetben kényelmes. Visual Studio telepítés mellett általában elérhető. Ha nincs LocalDB, használható SQL Server Express is, de ebben az esetben a connection stringet módosítani kell.

---

## Projektstruktúra

```text
CinemaSearchBridge
├── backend
│   └── CinemaBridge.Backend
│       ├── CinemaBridge.Api
│       ├── CinemaBridge.Application
│       ├── CinemaBridge.Domain
│       ├── CinemaBridge.Infrastructure
│       └── CinemaBridge.Tests
│
├── frontend
│   └── cinema-bridge-ui
│
├── .gitignore
└── README.md
```

---

## Backend felépítése

A backend több projektre van bontva, hogy a felelősségi körök jól elkülönüljenek.

### CinemaBridge.Api

Ez a REST API belépési rétege.

Itt találhatók:

- controllerek
- Swagger konfiguráció
- dependency injection beállítások
- alkalmazásindítás
- `Program.cs`
- `appsettings.json`

### CinemaBridge.Application

Ez tartalmazza az alkalmazáslogikát.

Ide tartozik:

- keresési folyamat vezérlése
- cache használata
- API-forrás kiválasztása
- interface-ek
- egységes válaszmodellek

### CinemaBridge.Domain

Ez tartalmazza a domain entitásokat.

Például:

- `SearchAuditEntry`

### CinemaBridge.Infrastructure

Ez tartalmazza a technikai megvalósításokat.

Ide tartozik:

- Entity Framework Core
- SQL Server / LocalDB kapcsolat
- `DbContext`
- OMDb API hívás
- TMDB API hívás
- külső API beállítások

### CinemaBridge.Tests

Ez tartalmazza a backend unit teszteket.

---

## Fő API endpoint

```http
GET /movies/{movieTitle}?api={apiName}
```

Példák:

```http
GET /movies/Avengers?api=omdb
GET /movies/Avengers?api=tmdb
```

Támogatott `api` értékek:

```text
omdb
tmdb
```

Példa válasz:

```json
{
  "movies": [
    {
      "Title": "The Avengers",
      "Year": "2012",
      "Director": [
        "Joss Whedon"
      ]
    }
  ]
}
```

---

## Cache működés

A backend `IMemoryCache` megoldást használ a külső API-hívások számának csökkentésére és a gyorsabb válaszidő érdekében.

Ha ugyanarra a filmcímre és ugyanazzal az API-forrással ismételt keresés történik, akkor az alkalmazás a cache-ből szolgálja ki a választ, amíg a cache bejegyzés érvényes.

A jelenlegi cache beállítás:

```text
Abszolút lejárat: 30 perc
Csúszó lejárat: 10 perc
```

Fontos: az `IMemoryCache` memóriaalapú cache, ezért az alkalmazás újraindítása után kiürül. (Ez a feladatkiírás alapján elfogadható megoldás, mivel a kiírás példaként a memória cache használatát is megengedte.)

---

## Keresések naplózása

Minden keresés eltárolásra kerül SQL Server LocalDB adatbázisban későbbi statisztikai célokra.

A naplózott adatok:

- keresett filmcím
- kiválasztott API
- keresés időpontja UTC szerint
- találatok száma
- cache-ből érkezett-e a válasz

Az adatbázistábla neve:

```text
SearchAuditEntries
```

---

## Szükséges API kulcsok

A projekt futtatásához szükség van saját API kulcsokra az alábbi szolgáltatásokhoz:

- OMDb
- TMDB

A valódi API kulcsok nincsenek feltöltve a repositoryba.

API kulcsok igénylése:

- OMDb API kulcs: az OMDb API Key oldalon igényelhető. Ingyenes kulcs is elérhető napi limittel.
- TMDB API kulcs: TMDB fiók létrehozása után az Account Settings / API részen igényelhető.

A projekt a TMDB v3 API `api_key` query paraméteres megoldását használja.

Példa konfigurációs fájl:

```text
backend/CinemaBridge.Backend/CinemaBridge.Api/appsettings.Development.example.json
```

Helyileg létrehozható saját fejlesztői konfiguráció:

```text
appsettings.Development.json
```

vagy használható a .NET User Secrets megoldás.

### API kulcsok beállítása User Secrets használatával

A repository gyökérmappájából futtasd:

```bash
dotnet user-secrets set "ExternalMovieApis:Omdb:ApiKey" "YOUR_OMDB_API_KEY" --project backend/CinemaBridge.Backend/CinemaBridge.Api

dotnet user-secrets set "ExternalMovieApis:Tmdb:ApiKey" "YOUR_TMDB_API_KEY" --project backend/CinemaBridge.Backend/CinemaBridge.Api
```

### Alternatív megoldás: appsettings.Development.json

Másold le ezt a fájlt:

```text
backend/CinemaBridge.Backend/CinemaBridge.Api/appsettings.Development.example.json
```

erre a névre:

```text
backend/CinemaBridge.Backend/CinemaBridge.Api/appsettings.Development.json
```

Majd írd be a saját API kulcsaidat:

```json
{
  "ConnectionStrings": {
    "CinemaBridgeDatabase": "Server=(localdb)\\MSSQLLocalDB;Database=CinemaBridgeDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },

  "ExternalMovieApis": {
    "Omdb": {
      "BaseUrl": "http://www.omdbapi.com/",
      "ApiKey": "YOUR_OMDB_API_KEY"
    },
    "Tmdb": {
      "BaseUrl": "https://api.themoviedb.org/3/",
      "ApiKey": "YOUR_TMDB_API_KEY"
    }
  }
}
```

Az `appsettings.Development.json` fájl szándékosan szerepel a `.gitignore` fájlban, ezért helyi fejlesztői konfigurációként használható, de nem kerül feltöltésre a repositoryba.

---

## Backend indítása

A repository gyökérmappájából futtasd:

```bash
dotnet restore backend/CinemaBridge.Backend/CinemaBridge.Backend.sln
```

Adatbázis létrehozása vagy frissítése EF Core migration alapján:

```bash
dotnet ef database update --project backend/CinemaBridge.Backend/CinemaBridge.Infrastructure --startup-project backend/CinemaBridge.Backend/CinemaBridge.Api --context CinemaBridgeDbContext
```

Backend indítása:

```bash
dotnet run --project backend/CinemaBridge.Backend/CinemaBridge.Api
```

A Swagger felület az indítás után a konzolban megjelenő címen érhető el, például:

```text
https://localhost:7289/swagger
```

A tényleges port a helyi fejlesztői környezettől függhet. Ha a backend nem a `7289` porton indul, akkor a frontend konfigurációban is módosítani kell a backend címét.

---

## Backend tesztek futtatása

A repository gyökérmappájából:

```bash
dotnet test backend/CinemaBridge.Backend/CinemaBridge.Backend.sln
```

---

## Frontend indítása

Lépj be az Angular projekt mappájába:

```bash
cd frontend/cinema-bridge-ui
```

Függőségek telepítése:

```bash
npm install
```

Fejlesztői szerver indítása:

```bash
ng serve
```

Böngészőben nyisd meg:

```text
http://localhost:4200
```

A frontend alapértelmezetten ezen a címen várja a backendet:

```text
https://localhost:7289
```

Ha a backend más porton fut, akkor ezt a fájlt kell módosítani:

```text
frontend/cinema-bridge-ui/src/app/cinema-api.config.ts
```

Példa:

```ts
export const CINEMA_API_CONFIG = {
  baseUrl: 'https://localhost:7289'
};
```

---

## Frontend tesztek futtatása

Az Angular projekt mappájából:

```bash
ng test
```

A frontend unit tesztekhez nem szükséges, hogy a backend fusson, mert a komponens tesztek mockolt service-t használnak.

---

## Frontend build

Az Angular projekt mappájából:

```bash
ng build
```

A build eredménye itt jön létre:

```text
frontend/cinema-bridge-ui/dist
```

---

## Kipróbálás menete röviden

1. API kulcsok igénylése OMDb és TMDB szolgáltatáshoz.
2. API kulcsok beállítása User Secrets-ben vagy saját `appsettings.Development.json` fájlban.
3. Backend függőségek visszaállítása `dotnet restore` paranccsal.
4. Backend adatbázis létrehozása EF Core migration alapján.
5. Backend indítása.
6. Swagger ellenőrzése.
7. Frontend függőségek telepítése `npm install` paranccsal.
8. Frontend indítása.
9. Filmkeresés kipróbálása Angular felületen.

---

## Funkciók rövid összefoglalása

- Filmkeresés OMDb API használatával.
- Filmkeresés TMDB API használatával.
- A két külső API eltérő válaszainak egységesítése.
- Rendező(k) lekérése részletes filmes adatokból / credits adatokból.
- REST API endpoint Swagger dokumentációval.
- Memória cache a gyorsabb válaszidő és a kevesebb külső API-hívás érdekében.
- Keresések mentése SQL Server LocalDB adatbázisba statisztikai célokra.
- Angular frontend keresőfelülettel.
- Backend és frontend unit tesztek.

---

## Megjegyzések

- A valódi API kulcsok szándékosan nincsenek feltöltve.
- A `node_modules`, `dist`, `bin`, `obj`, `.vs` és helyi fejlesztői fájlok ki vannak zárva a `.gitignore` fájlban.
- A backend Swaggerből önállóan is kipróbálható.
- A frontend nem közvetlenül az OMDb vagy TMDB API-t hívja, hanem kizárólag a saját backend API-t.
- A keresések naplózása külön adatbázistáblába történik statisztikai célokra.
- Az ismételt keresések memória cache-ből kerülnek kiszolgálásra, amíg a cache bejegyzés érvényes.
- A memória cache alkalmazás-újraindítás után kiürül. Ez szándékos választás volt, mert a feladat tetszőleges cache-megoldást engedett meg, például memória cache-t is.