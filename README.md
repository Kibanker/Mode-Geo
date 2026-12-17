# Modèles volumiques -- TP 03

## Présentation du projet

Ce projet a pour objectif de représenter de manière volumique des meshes avec la méthode d’énumération spatiale, et ensuite d'effectuer des opérations
(Union, Intersection) dessus.

## Organisation des scripts

Le projet contient un script nommé `SpatialEnumeration` permettant de générer des cubes là où ont été placées des sphères en fonction de l'opération
choisie ainsi que la taille des cubes.

## Utilisation

1. Ouvrir Unity.
2. Ajouter un Empty GameObject et y attacher le script `SpatialEnumeration`.
3. Ajouter plusieurs sphères (min. 2) à la scène: 3D Object > Sphere.
4. Désactiver le MeshRenderer de chacune.
5. Ajouter toute les sphères dans la liste 'Spheres' du script `SpatialEnumeration` sur l'Empty GameObject.
6. Modifier les paramètres souhaités depuis l'Inspector. Attention: une très petite valeur sur 'Cube Size' lorsque Union est choisi risque de faire
planter Unity. Des valeurs souhaitables seraient entre 0.1 et 0.5, environ. Mais vous pouvez en essayer des plus petites, à vos risques et périls.

Des cubes sont ainsi générés là où les sphères sont, en fonction de la taille et de l'opération choisie.

## Travaux effectués

Seulement les exercices 1 à 4 ont été faits.
