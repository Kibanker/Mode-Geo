# Mesh OFF -- TP 02

## Présentation du projet

Ce projet a pour objectif de générer des meshes en utilisant des fichiers .off.

## Organisation des scripts

Le projet contient deux scripts, un nommé `OffMesh` permettant de représenter un maillage 3D au format OFF avec des méthodes pour le manipuler.
L'autre, `OffViewer`, est responsable de la visualisation du maillage.

## Utilisation

1. Ouvrir Unity.
2. Ajouter un Empty GameObject, lui attribuer un Mesh Filter et un Mesh Renderer.
3. Ajouter le script `OffViewer` au GameObject précédemment crée.
4. Modifier les paramètres souhaités depuis l'Inspector.

Les meshes sont ainsi générés et modifiés grâce aux fichiers .off à partir des paramètres définis par l'utilisateur.
