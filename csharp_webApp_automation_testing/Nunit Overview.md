1. Dans l'Explorateur de solutions à droite, faites un clic droit sur Dépendances (ou sur le projet csharp_webApp_automation_testing) et cliquez sur Restaurer les packages NuGet.
2. Gérer les packages NuGet..., ouvrez l'onglet Parcourir et installez :
Microsoft.NET.Test.Sdk
NUnit
NUnit3TestAdapter
3. Ajouter la directive using NUnit.Framework : SetUp, Test ou Assert
4. Sous la section Sources de package, cliquez sur le bouton + Ajouter.
5. Remplissez les champs avec l'URL exacte de l'API :
	• Nom : nuget.org
	• Source : https://nuget.org ou https://api.nuget.org/v3/index.json
6. Cliquez sur le bouton bleu Enregistrer.
7. Cliquez sur le bouton droit de Dépendances et sélectionnez Régénérer.


# Links for Tests:
https://www.testmuai.com/blog/nunit-testing-tutorial-for-selenium-csharp/
https://docs.nunit.org/articles/nunit/running-tests/Console-Command-Line.html

# Setting Up NUnit Using the .NET CLI:
# Create a new NUnit test project
dotnet new nunit -n MyTests
cd MyTests

# Or add the three essential packages to an existing project
dotnet add package NUnit
dotnet add package NUnit3TestAdapter
dotnet add package Microsoft.NET.Test.Sdk

# Run the tests
dotnet test --filter "FullyQualifiedName~Tests.Test1" --logger "console;verbosity=detailed"

# Code Agent:
Outils → Options → Éditeur de texte
Sous Appel, cliquez sur le menu déroulant Automatique lors de la modification et manuelle et choisissez l'option Manuelle
Si la liste Prochaines suggestions de modification propose une option Désactivé ou Faible,
vous pouvez aussi décocher Afficher les suggestions dans les commentaires si vous ne voulez pas d'aide dans vos commentaires)

# ExtentReports:
dotnet add package ExtentReports