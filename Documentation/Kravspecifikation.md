Kravspecifikation - Highway to Done

1. Inledning

1.1. Bakgrund
E. Pärsson har ett stort intresse för rockmusik och gillar att gå på konserter. 
Problemet är att han ofta har svårt att planera vilka spelningar han ska gå på och vilka saker han behöver göra inför dem. Det kan till exempel
handla om att köpa biljetter, boka tåg eller fråga om ledigt från jobbet.

Han har tidigare försökt hålla koll på allt genom att använda anteckningar, lappar 
och kalendrar, men det har inte fungerat särskilt bra. Därför vill han ha ett eget
program där han kan samla alla sina uppgifter och spelningar på ett och samma ställe.

1.2 Syfte
Syftet med projektet är att utveckla ett program som heter Highway to Done. Programmet ska hjälpa Pärsson
att få bättre ordning på sina uppgifter och göra det enklare att planera sin vardag och sina konserter.

Med hjälp av programmet ska han kunna se vad han behöver göra, vilka uppgifter
som är viktigast och när något behöver vara klart.

1.3 Mål
Målet är att skapa ett program där Pärsson enkelt kan lägga till, ändra och ta bort uppgifter. Han ska även kunna planera sina spelningar,
hålla koll på viktiga datum och se om två konserter krockar med varandra.

2. Funktionella krav
Programmet ska innehålla följande funktioner:

Krav 1 - Lägga till uppgifter
Användaren ska kunna lägga till nya uppgifter i programmet. Varje uppgift ska ha en titel, prioritet och kategori.
Det ska även finnas möjlighet att lägga till en anteckning.

Krav 2 - Ändra och ta bort uppgifter
Användaren ska kunna ändra information i en uppgift om planerna förändras. Det ska också gå att ta bort uppgifter som inte längre behövs.

Krav 3 - Markera uppgifter som klara
Användaren ska kunna markera en uppgift som klar när den är genomförd. Det ska fortfarande gå 
att se vilka uppgifter som har slutförts.

Krav 4 - Sortera uppgifter
Användaren ska kunna sortera sina uppgifter efter prioritet och datum för att enklare se vad som behöver göras först.

Krav 5 - Söka och filtrera uppgifter
Användaren ska kunna söka efter ett visst band eller ord bland sina uppgifter. 
Det ska även gå att filtrera listan så att endast en viss kategori visas, exempelvis biljetter eller resor.

Krav 6 - Hålla koll på sista datum
Användaren ska kunna ange ett sista datum för en uppgift. programmet ska hjälpa användaren att se vilka uppgifter som har deadlines som snart närmar sig.

Krav 7 - Lägga till spelningar och upptäcka krockar
Användaren ska kunna lägga till spelningar med information om datum, tid, band och spelställe. programmet ska även kunna visa om två spelningar krockar med varandra.

Krav 8 - Koppla uppgifter till spelningar
Användaren ska kunna koppla olika uppgifter till en specifik spelning. Det kan exempelvis vara att köpa biljett,
boka tåg eller ordna hotell. På så sätt ska användaren enkelt kunna se allt som behöver göras inför en viss konsert.

3. Datahantering
Programmet ska hantera uppgifter och spelningar.

Varje uppgift ska innehålla information om vad som ska göras, vilken prioritet och kategori den har, om den är klar eller inte och om det finns någon
anteckning eller ett sista datum.

För spelningar ska programmet kunna hantera information om band, datum, tid, spelställe, stad och pris.

Det finns även en färdig CSV-fil med kommande spelningar som ska användas i programmet. Informationen från filen ska kunna läsas in så att användaren kan
se och planera spelningarna.

4. Tekniska krav
Programmet ska utvecklas i C# och visual studio ska användas under utvecklingen. Programmet ska
byggas upp med hjälp av klasser och objekt. Den tillhandahållna CSV-filen ska användas för att läsa in spelningar.

5. Avgränsningar
Programmet ska hjälpa användaren att planera och hålla koll på sina uppgifter och spelningar. Det ska
däremot inte genomföra faktiska biljettköp, tågbokningar eller hotellbokningar. Sådana saker ska användaren själv ordna,
men kan hålla koll på genom att skapa uppgifter i programmet.