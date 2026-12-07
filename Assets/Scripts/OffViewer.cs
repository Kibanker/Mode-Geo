using System.IO;
using UnityEngine;

/// <summary>
/// Cette classe est responsable de la visualisation d'un maillage 3D au format OFF dans Unity. Elle permet de charger un fichier OFF, de centrer et normaliser le maillage, de calculer les normales pour l'affichage, et de gérer l'exportation du maillage modifié. Elle offre également des options pour le rendu, telles que le flat shading et la suppression aléatoire de faces.
/// </summary>

public class OffViewer : MonoBehaviour
{
    public string fileName = "bunny.off";

    public bool centerMesh = true;      // exercice 2
    public bool normalizeMesh = true;   // exercice 3

    public bool flatShading = true;     // exercice 4
    public int facesToRemove = 100;     // exercice 5

    OffMesh current;

    string InputPath => Path.Combine(Application.streamingAssetsPath, fileName);

    string OutputPath => Path.Combine(Application.dataPath, "..",
                             Path.GetFileNameWithoutExtension(fileName) + "_out.off");

    void Start()
    {
        LoadAndShow();
    }

    /// <summary>
    /// Charge le maillage OFF depuis le chemin spécifié, effectue les opérations de centrage et de normalisation si nécessaire, calcule les normales pour l'affichage, et met à jour la visualisation dans Unity.
    /// </summary>
    public void LoadAndShow()
    {
        // Exercice 1
        current = OffMesh.Load(InputPath);
        Debug.Log($"Chargé {fileName} : {current.vertices.Count} sommets, {current.triangles.Count} triangles");

        // Exercice 2
        Debug.Log("Centre de gravité avant : " + current.ComputeCentre());
        if (centerMesh)
        {
            current.Center();
            Debug.Log("Centre de gravité après : " + current.ComputeCentre() + " (doit être ~ 0,0,0)");
        }

        // Exercice 3
        Debug.Log("Plus grande coordonnée (abs) avant : " + current.ComputeMaxAbsCoordinate());
        if (normalizeMesh)
        {
            current.Normalize();
            Debug.Log("Plus grande coordonnée (abs) après : " + current.ComputeMaxAbsCoordinate() + " (doit être 1)");
        }

        // Exercice 4
        current.ComputeNormals();

        Show();
    }

    /// <summary>
    /// Met à jour la visualisation du maillage dans Unity en convertissant le maillage OFF en un Mesh Unity, en appliquant le flat shading si nécessaire, et en assignant un matériau par défaut si aucun n'est présent.
    /// </summary>
    public void Show()
    {
        if (current == null) { Debug.LogWarning("Rien à afficher, fais d'abord 'Load and show'."); return; }

        Mesh mesh = current.ToUnityMesh(flatShading);
        mesh.name = fileName;
        GetComponent<MeshFilter>().sharedMesh = mesh;

        // Matériau par défaut, sinon l'objet est rose / invisible
        var rend = GetComponent<MeshRenderer>();
        if (rend.sharedMaterial == null || rend.sharedMaterial.name.Contains("Default-Material"))
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit"); // projet URP
            if (sh == null) sh = Shader.Find("Standard");              // pipeline classique
            rend.sharedMaterial = new Material(sh) { color = Color.white };
        }
    }

    /// <summary>
    /// Supprime un nombre aléatoire de faces du maillage actuel, recalcul les normales pour l'affichage, et met à jour la visualisation dans Unity. Affiche également le nombre de sommets et de faces avant et après la suppression.
    /// </summary>
    public void RemoveFaces()
    {
        if (current == null) { Debug.LogWarning("Charge d'abord un maillage."); return; }

        int v0 = current.vertices.Count;
        int f0 = current.triangles.Count;

        current.RemoveRandomFaces(facesToRemove);
        current.ComputeNormals(); // les normales doivent être recalculées

        Debug.Log($"Avant : {v0} sommets / {f0} faces -> Après : " +
                  $"{current.vertices.Count} sommets / {current.triangles.Count} faces");
        Show();
    }

    /// <summary>
    /// Export le maillage actuel vers un fichier OFF à l'emplacement spécifié. Si aucun maillage n'est chargé, affiche un avertissement. Affiche également le chemin complet du fichier exporté dans la console Unity.
    /// Exercice 5
    /// </summary>
    public void Export()
    {
        if (current == null) { Debug.LogWarning("Rien à exporter."); return; }

        current.Save(OutputPath);
        Debug.Log("Exporté vers : " + Path.GetFullPath(OutputPath));
    }
}