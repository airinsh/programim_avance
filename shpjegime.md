Lab01 - Shpjegime
Ne kete pune laboratori u zhvilluan keto hapa sipas rradhes: 
- U instalua .NET 10 dhe u krijua programi console me kete komande: dotnet new console -n Lab01_Airin_Shestani -f net10.0, 
duke qene se ne laptop kishte nje version tjeter ekzistues te .NET. 
- U instalua Sql Server Express dhe SSMS, ku u krijua baza e te dhenave StudentDB dhe tabela Studentet me tre rekorde 
me ane te nje scripti te thjeshte SQL: 
USE StudentDB;
CREATE TABLE Studentet(
Id INT IDENTITY PRIMARY KEY, 
Emri NVARCHAR(50) NOT NULL, 
Mbiemri NVARCHAR(50) NOT NULL);

INSERT INTO Studentet (Emri, Mbiemri)
VALUES
(N'Airin', N'Shestani'),
(N'Ana', N'Hoxha'),
(N'Klajdi', N'Shehu');

- Ne Visual Studio 2026 u punua pjesa e kodit, duke iu permbajtur udhezimeve dhe duke perdorur paketen Microsoft.Data.SqlClient.
- Connection string nuk ka kredenciale sensitive duke qene se perdoret autenitikimi i Windows, 
pra nuk ka nevoje te vendoset si user secret.
- Per te gjetur numrin e studenteve perdoret nje query me COUNT dhe me pas rezultati konvertohet ne integer me funksionin Convert.
- Se fundmi, u krijua repository i lendes ne git dhe u be commit-i i pare. Filet .vs, bin dhe obj u vendosen ne nje .gitignore.
