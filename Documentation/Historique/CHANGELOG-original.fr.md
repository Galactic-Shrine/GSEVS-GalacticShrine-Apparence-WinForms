# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Apparence-WinForms` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.0] - 2026-07-04

### Résumé

Cette version initialise l’adaptateur WinForms du moteur Apparence. Elle permet de convertir les modèles Apparence vers `System.Drawing` et de rendre les thèmes dans des formulaires WinForms.

### Dépôt

- Projet `GalacticShrine.Apparence.WinForms` : dépôt `GSEVS-GalacticShrine-Apparence-WinForms`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine.Apparence`
- `GalacticShrine.Configuration.Apparence`
- `GalacticShrine.Pack`
- `GalacticShrine`
- `GalacticShrine.Images`

### Ajouté

- Ajout de `MoteurApparenceWinForms`.
- Ajout des convertisseurs WinForms pour les couleurs et images.
- Ajout du contexte de rendu et du rendu WinForms.
- Ajout de `FenetreWinForms` comme base de fenêtre custom.
- Ajout du gestionnaire, validateur et modèle de thème WinForms.
- Ajout des ressources de thèmes `Sombre` et `Lumineux`.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
