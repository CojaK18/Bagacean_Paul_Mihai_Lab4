# Biblioteca · Laboratorul 4

Aplicație ASP.NET Core Razor Pages pentru administrarea cărților, autorilor și editurilor. Proiect realizat de Bagacean Paul Mihai.

## Pornire pe Windows

Instalează SDK-ul .NET 10 și SQL Server Express LocalDB. Deschide soluția `Bagacean_Paul_Mihai_Lab4.sln` în Visual Studio și pornește proiectul cu Ctrl+F5. Din terminal, în directorul proiectului, poți folosi și comenzile următoare.

```powershell
dotnet restore
dotnet run --urls http://localhost:5144
```

Deschide [catalogul](http://localhost:5144/Books). La prima rulare, Entity Framework Core creează baza de date `Bagacean_Paul_Mihai_Lab4` pe instanța `(localdb)\MSSQLLocalDB` și aplică automat migrările. Pentru altă instanță SQL Server, configurează variabila de mediu `ConnectionStrings__Library` înainte de pornire.

## Verificarea laboratorului 4

- În [Categorii](http://localhost:5144/Categories), selectează **Science-fiction**. Tabelul de sub listă afișează *Dune* și *Mântuitorul Dunei*, ambele de Frank Herbert. Selectează **Istorie** pentru a verifica o categorie fără cărți.
- În [Edituri](http://localhost:5144/Publishers), selectează **Humanitas**. Vei vedea *Solenoid* de Mircea Cărtărescu. Apasă pe titlu pentru detalii.
- În [Cărți](http://localhost:5144/Books), apasă de două ori pe **Titlu** sau **Autor** pentru a schimba ordinea de sortare. Săgeata indică direcția curentă.
- Caută după titlu, prenume, nume sau numele complet. Filtrul de autor și textul căutat se păstrează la sortare. **Resetează** afișează din nou tot catalogul.

Paginile de categorii și edituri folosesc modele de vizualizare separate. Interogările încarcă autorii doar pentru cărțile selecției curente. Sunt păstrate funcțiile de administrare și categoriile multiple din laboratorul 3. Prețurile și datele de publicare sunt exemple.
