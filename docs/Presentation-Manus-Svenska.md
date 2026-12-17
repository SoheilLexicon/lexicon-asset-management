# Presentation — IT Asset Management, 17–18 December 2026

**Target: 18 minutes including questions.** Use this as speaking support; do not memorize or claim work you did not personally do.

## 1. Introduction (2 min)

Hej, jag heter Soheil Mohajer. Mitt projekt heter IT Asset Management. Syftet är att hjälpa en IT-avdelning att hålla ordning på datorer, mobiltelefoner och annan utrustning. En vanlig användare kan se och söka efter utrustning. Administratören kan dessutom lägga till, ändra och radera utrustning.

Projektet är en lokal fullstackprototyp.

## 2. Planning and system design (3 min)

Visa docs/System-Design.md.

- Jag utgick från ett litet MVP med de obligatoriska funktionerna.
- Sitemap: startsida/dashboard, login, register, utrustningslista samt adminfunktioner.
- Wireframe: navigering, dashboardkort, sökfält, lista och formulär.
- ER-diagram: en kategori kan ha flera tillgångar. Varje tillgång har en CategoryId som främmande nyckel.
- Identity har separata tabeller för användare och roller; AspNetUserRoles länkar dem.

## 3. Development and live demo (8 min)

Teknik (3 min): visa Models/Asset.cs, Models/Category.cs, Data/ApplicationDbContext.cs, Controllers/AssetsController.cs, Program.cs och en Razor-vy. Förklara att C# hanterar reglerna och EF Core kommunicerar med SQL Server. MVC valdes för att följa kursens senast dokumenterade MVC/Identity-exempel. Dashboardens JavaScript hämtar statistik från ett API.

Live demo (5 min):
1. Öppna lokal startsida.
2. Logga in med det lokala Admin-demokontot.
3. Visa dashboarden och utrustningslistan.
4. Lägg till en fiktiv dator, sök efter den, redigera status och radera den.
5. Logga ut och logga in med vanlig användare: visa att ändringsknapparna saknas.
6. Visa API:t /api/assets/summary och förklara JSON-resultatet.


### Koppling till kursens EF Core-exempel (stöd vid frågor)

- I raketexemplet motsvarar klassen Rocket en tabell. I mitt projekt motsvarar Asset och Category tabellerna Assets och Categories.
- Läraren visar hur DbContext representerar databasen. Här heter den ApplicationDbContext och skickas till controllern genom dependency injection.
- Add och SaveChanges sparar en ny rad. Mitt webbprojekt använder Add och SaveChangesAsync.
- Find, Where och ToList används för läsning och sökning. I mitt projekt används bland annat FindAsync, Where och ToListAsync.
- Lärarens Rocket/RocketCrew visar en relation mellan två tabeller. Här har varje Asset en CategoryId; flera Assets kan tillhöra samma Category. Include hämtar även kategoriuppgiften.
- Visa gärna Data/ApplicationDbContext.cs, Models/Asset.cs, Models/Category.cs och Controllers/AssetsController.cs om läraren vill se hur principerna används i webbappen.

Detta är en jämförelse med utvalda kursbilder från 9–11 november, inte ett påstående att koden är identisk med lärarens. Anpassa förklaringen så att du kan beskriva den med egna ord.
## 4. Experience and reflection (3 min)

Anpassa följande punkter efter din verkliga upplevelse.

- Utmaning: koppla ihop databas, MVC, Identity och behörigheter.
- Planera och prioritera: bygg en liten fungerande version först; testa varje del.
- Felsökning: programmet validerar kategori, skyddar formulär med antiforgery och kontrollerar Admin-behörighet.
- Tidsplan och stress: beskriv ärligt hur du prioriterade nära deadline.
- AI: jag använde AI som stöd för att granska utvalda kursbilder, sammanställa planeringen, generera och granska kod samt köra tester. Förklara vad du själv har förstått, testat eller ändrat.
- Nästa gång: börja tidigare, testa mindre steg och lägga mer tid på design och produktion.
- Förbättringar: riktig e-postbekräftelse, fler rapporter och produktionssäkerhet.

## 5. Q&A (2 min)

Förbered svar:
- Vad är CRUD? Create, Read, Update, Delete.
- Vad gör en DbContext? Kopplar modellklasser till databasen; EF hanterar frågor och ändringar.
- Varför främmande nyckel? För att ett Asset alltid ska tillhöra en giltig Category.
- Varför Admin? Endast behörig personal får ändra inventariet.
- Vad är ett API? En väg för applikationer att begära data; dashboarden läser JSON från API:t.
- Vad är fortfarande en prototyp? Ingen riktig e-postleverans eller offentlig drift. Lokal demo med fiktiva uppgifter.

## Pre-presentation checklist

- [ ] Öppna appen i webbläsaren och verifiera gränssnittet på dator och mobilstorlek.
- [ ] Säkerställ att GitHub-repot är åtkomligt för läraren.
- [ ] Öva live-demo, visa rätt kodfiler och diagram.
- [ ] Kontrollera att SQL Server Express körs och att demokontona fungerar.
- [ ] Gör egna ändringar i manus så reflektionen är sanningsenlig.
