# Polyhèdres et Quadriques -- TP 01

## Présentation du projet

Ce projet a pour objectif de générer des meshes de manière procédurale directement dans Unity, sans utiliser de modèles 3D préexistants.

Le projet est organisé en deux parties principales : **Planes** et **Poly**, chacune gérée par un script dédié.

## Organisation de la scène

La scène contient un GameObject vide nommé `Meshes`, qui sert de parent aux deux éléments principaux :

```text
Meshes
├── Planes
└── Poly
```

### 1. Planes

Le GameObject `Planes` contient le script responsable de la génération des plans.

- Génère un plan composé de triangles.
- Le nombre de subdivisions peut être modifié directement depuis l'Inspector grâce aux paramètres `nbLines` et `nbColumns`.
- Plus ces valeurs sont élevées, plus le nombre de faces et de triangles générés augmente, permettant d'obtenir un maillage plus détaillé.

### 2. Poly

Le GameObject `Poly` contient le script principal de génération des meshes.

- Permet de choisir le type de mesh à générer directement depuis l'Inspector, grâce à un Enum.
- Propose différents paramètres modifiables selon le type de mesh sélectionné :
  - **Radius** : rayon de l'objet.
  - **Height** : hauteur de l'objet (cylindre et cone).
  - **Meridians** : nombre de méridiens.
  - **Parallels** : nombre de parallèles (sphere).
- Permet également de tronquer l'objet généré.
- Offre la possibilité de reconstruire le mesh après une modification des paramètres afin d'appliquer les changements.

Tous ces paramètres sont accessibles directement depuis l'Inspector de Unity.

### 3. MeshType (Enum)

Un troisième script est dédié au stockage des types de meshes disponibles.

Cela permet de séparer la définition des types de meshes de leur génération.

## Utilisation

1. Ouvrir la scène Unity.
2. Sélectionner `Planes` ou `Poly` dans la hiérarchie, sous le GameObject `Meshes`.
3. Modifier les paramètres souhaités depuis l'Inspector.
4. Dans le cas de `Poly`, sélectionner le type de mesh désiré et ajuster ses paramètres.
5. Reconstruire le mesh pour appliquer les modifications si nécessaire.

Les meshes sont ainsi générés et modifiés directement dans Unity à partir des paramètres définis par l'utilisateur.