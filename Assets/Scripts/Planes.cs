using System;
using UnityEngine;

/// <summary>
/// Cette classe est responsable de la génération d'un maillage de type "planes" (planches) dans Unity. Elle crée un maillage procédural basé sur le nombre de lignes et de colonnes spécifié, en générant les sommets et les triangles correspondants.
/// </summary>

public class Planes : MonoBehaviour
{
    protected MeshFilter meshFilter;
    protected Mesh mesh;

    public int nbLines = 5;    // Nombre de lignes du maillage
    public int nbColumns = 2;  // Nombre de colonnes du maillage


    void Start()
    {
        Initialize();
    }

    /// <summary>
    /// Initialise le maillage en créant un objet Mesh, en ajoutant un composant MeshFilter au GameObject, et en générant les sommets et les triangles pour le maillage. Cette méthode configure également les normales et les limites du maillage pour assurer un rendu correct dans Unity.
    /// </summary>
    void Initialize()
    {
        mesh = new Mesh
        {
            name = "Procedural Planes"
        };

        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshFilter.mesh = mesh;

        mesh.vertices = GenerateVertices(nbLines, nbColumns);
        mesh.triangles = GenerateTriangles(nbLines, nbColumns);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    /// <summary>
    /// Génère un tableau d'indices de triangles pour le maillage en fonction du nombre de lignes et de colonnes spécifié. Chaque cellule du maillage est représentée par deux triangles, et les indices sont calculés pour former ces triangles à partir des sommets générés.
    /// </summary>
    /// <param name="nbLines"></param>
    /// <param name="nbColumns"></param>
    /// <returns></returns>
    private int[] GenerateTriangles(int nbLines, int nbColumns)
    {
        int[] triangles = new int[nbLines * nbColumns * 6];
        int index = 0;
        for (int i = 0; i < nbLines; i++)
        {
            for (int j = 0; j < nbColumns; j++)
            {
                int vertexIndex = i * (nbColumns + 1) + j;

                triangles[index++] = vertexIndex;
                triangles[index++] = vertexIndex + nbColumns + 1;
                triangles[index++] = vertexIndex + 1;

                triangles[index++] = vertexIndex + 1;
                triangles[index++] = vertexIndex + nbColumns + 1;
                triangles[index++] = vertexIndex + nbColumns + 2;
            }
        }
        return triangles;
    }
    
    /// <summary>
    /// Génère un tableau de sommets pour le maillage en fonction du nombre de lignes et de colonnes spécifié. Les sommets sont disposés dans un plan, avec des coordonnées x et z correspondant aux indices de ligne et de colonne, et une coordonnée y fixe (0) pour créer un maillage plat.
    /// </summary>
    /// <param name="nbLines"></param>
    /// <param name="nbColumns"></param>
    /// <returns></returns>
    private Vector3[] GenerateVertices(int nbLines, int nbColumns)
    {
        Vector3[] vertices = new Vector3[(nbLines + 1) * (nbColumns + 1)];
        int index = 0;
        for (int i = 0; i <= nbLines; i++)
        {
            for (int j = 0; j <= nbColumns; j++)
            {
                vertices[index] = new Vector3(j, 0, i);
                index++;
            }
        }
        return vertices;
    }
}
