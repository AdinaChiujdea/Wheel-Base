# Wheel Base

Aplicație desktop pentru gestionarea închirierilor de mașini, realizată ca proiect de atestat (C#, Windows Forms, SQL Server LocalDB).

## Funcționalități

- **Autentificare** cu utilizator și parolă (parolele sunt salvate ca hash PBKDF2 cu sare, nu în clar).
- **Mașini**: adăugare, modificare, ștergere și filtrare după disponibilitate.
- **Clienți**: adăugare, modificare și ștergere.
- **Închirieri**: o mașină disponibilă se închiriază unui client, iar mașina devine automat indisponibilă.
- **Returnări**: se calculează întârzierea și penalizarea (250 pe zi), iar mașina devine din nou disponibilă. Închirierea, returnarea și starea mașinii se salvează într-o singură tranzacție.
- **Utilizatori**: administrarea conturilor care au acces la aplicație.
- **Dashboard** cu numărul de mașini, clienți și utilizatori.

## Cum rulezi aplicația

Ai nevoie de Windows, Visual Studio 2022 (cu workload-ul „.NET desktop development”) și SQL Server LocalDB, care vine împreună cu Visual Studio.

1. Deschide `Atestat.sln` în Visual Studio.
2. Apasă **F5**.
3. La prima pornire, aplicația creează singură baza de date `CarRentaldb` în LocalDB, cu toate tabelele.
4. Autentifică-te cu utilizatorul implicit **admin** și parola **admin123**. Schimbă parola din ecranul **Users**.

## Tehnologii

- C# și .NET Framework 4.7.2
- Windows Forms
- SQL Server LocalDB, cu `System.Data.SqlClient`

## Structura proiectului

- `Db.cs` – conexiunea la baza de date și crearea automată a tabelelor
- `PasswordHasher.cs` – hash-uirea și verificarea parolelor
- `Login.cs`, `MainForm.cs`, `DashBoard.cs` – autentificare, meniu principal, statistici
- `Car.cs`, `Customer.cs`, `Rental.cs`, `Return.cs`, `Users.cs` – ecranele de gestionare
- Interogările folosesc parametri (nu se concatenează text introdus de utilizator în SQL).

## Posibile îmbunătățiri

- Separarea accesului la date de formulare (de exemplu un strat de repository).
- Roluri diferite pentru administrator și angajat.
- Teste automate pentru calculul penalizărilor.
