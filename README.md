\# Vidéothèque - Base de Données de Jeux Vidéo



Ce projet est une application de gestion de base de données pour des jeux vidéo.  

Il permet d’enregistrer, consulter, modifier et supprimer des informations sur des jeux, éditeurs, genres, plateformes, etc.



---



\## Fonctionnalités principales



\- \*\*Ajout, consultation, modification et suppression\*\* de jeux vidéo dans la base.

\- \*\*Gestion des éditeurs, développeurs, genres et plateformes.\*\*

\- \*\*Formulaires de saisie ergonomiques :\*\* ajout/édition d’un jeu, d’une plateforme, d’un éditeur, etc.

\- \*\*Recherche et filtres\*\* sur de nombreux critères : titre, genre, date de sortie, plateforme, etc.

\- \*\*Affichage détaillé des informations de chaque jeu.\*\*

\- \*\*Gestion des relations (plusieurs genres par jeu, etc.)\*\*.



---



\## Technologies utilisées



\- \*\*Backend :\*\* C# (.NET), ou Python, Java, PHP (à adapter selon votre projet).

\- \*\*Interface utilisateur :\*\* WinForms (pour C#), Tkinter (pour Python), Swing (Java) ou Web.

\- \*\*Base de données :\*\* SQLite, MySQL, PostgreSQL, ou SQL Server, selon la configuration choisie.

\- \*\*ORM (facultatif) :\*\* Entity Framework, SQLAlchemy, Hibernate, etc.



---



\## Installation



\### Prérequis



\- Environnement de développement adapté (Visual Studio, VS Code, PyCharm, Eclipse, etc.)

\- .NET Framework/.NET 6+, Python 3.x, Java 8+ ou PHP selon votre projet.

\- SGBD SQLite/MySQL/PostgreSQL/SQL Server ou système embarqué.



\### Clonage du dépôt



```bash

git clone https://github.com/votre-utilisateur/votre-repo-jeux-video.git

cd votre-repo-jeux-video

```



\### Configuration de la base



\- Le projet crée la base à la première exécution \*\*ou\*\* utilisez le script SQL fourni dans le dossier `/sql` pour créer les tables.



\### Lancement



\- Ouvrir la solution dans Visual Studio/Eclipse/IDLE/etc.

\- Lancer le projet (`F5`, bouton Run, ou `dotnet run`, `python app.py`...)



---



\## Structure du projet



\- `/Model` : classes de modèle (Jeu, Plateforme, Editeur, Genre…)

\- `/DAL` : couche d’accès aux données (Data Access Layer)

\- `/Forms` ou `/Views` : interfaces et formulaires utilisateur

\- `/sql` : scripts SQL de création/destruction/remplissage de la base (optionnel)

\- `Program.cs` ou `main.py` ou `index.php` : point d’entrée de l’application



---



\## Exemples de tables



| Table        | Attributs principaux                      |

|--------------|-------------------------------------------|

| Jeu          | Id, Nom, DateSortie, Editeur, Plateforme, Genre |

| Editeur      | Id, Nom, Pays                             |

| Plateforme   | Id, Nom, Constructeur                     |

| Genre        | Id, Libelle                               |



---



\## Fonctionnalités à venir



\- Import/export de listes de jeux (CSV, JSON)

\- Statistiques (nombre de jeux par plateforme, genre, etc.)

\- Gestion multilingue

\- Authentification utilisateur (optionnel)



---



\## Contribution



\- Forkez le projet pour proposer vos améliorations.

\- Merci de documenter vos ajouts dans vos pull requests.



---



\## Licence



Licence MIT (adaptable selon vos besoins pédagogiques).



---



\## Remerciements



Projet réalisé dans le cadre d’un module de base de données / application métier.



---

