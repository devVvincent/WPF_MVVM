# WpfApp3 --- Application WPF MVVM

## Description

WpfApp est une application WPF basée sur le modèle **MVVM**
(Model-View-ViewModel).\
Elle utilise **Entity Framework Core** pour la gestion des données et
**l'injection de dépendances (DI)** pour assurer un code modulaire et
maintenable.

## Fonctionnalités principales

-   Gestion des entités `Person` et `Product` (CRUD complet).
-   Navigation dynamique entre les vues grâce à un `NavigationService`.
-   Utilisation de **DataTemplates** pour lier automatiquement les
    `ViewModels` aux `Views`.
-   Injection de dépendances avec `IServiceProvider` pour éviter les
    instanciations manuelles.
-   Binding WPF complet (DataGrid, ComboBox, TextBox).

## Architecture

    WpfApp3
    ├── Models/          # Entités EF Core (Person, Product)
    ├── Services/        # Services métiers et de navigation
    ├── ViewModels/      # Logique de présentation (UcPersonViewModel, UcEditPersonViewModel)
    ├── Views/           # Interfaces graphiques (UserControls)
    ├── Resources/       # DataTemplates (liaison ViewModel ↔ View)
    └── App.xaml         # Configuration globale et démarrage DI

## Technologies utilisées

-   **.NET 8 / WPF**
-   **Entity Framework Core**
-   **CommunityToolkit.Mvvm**
-   **Microsoft.Extensions.DependencyInjection**

## Lancement

1.  Vérifiez la connexion à la base dans `AppDataContext.cs`\

2.  Appliquez les migrations EF Core :

    ``` bash
    dotnet ef database update
    ```

3.  Lancez l'application :

    ``` bash
    dotnet run
    ```

## Auteur

Projet exemple démontrant l'usage combiné de **MVVM**, **EF Core**,
**DI** et **DataTemplates** dans une application WPF moderne.
