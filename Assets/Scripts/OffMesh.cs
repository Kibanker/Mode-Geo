using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Cette classe représente un maillage 3D au format OFF et fournit des méthodes pour le charger, le centrer, le normaliser, calculer les normales, supprimer des faces aléatoires, et l'exporter. Elle offre également une conversion vers un Mesh Unity pour l'affichage dans la scène.
/// </summary>

public class OffMesh
{
    public List<Vector3> vertices = new List<Vector3>();
    public List<Vector3Int> triangles = new List<Vector3Int>();
    public List<Vector3> faceNormals = new List<Vector3>();
    public List<Vector3> vertexNormals = new List<Vector3>();

    /// <summary>
    /// Charge un maillage OFF depuis le chemin spécifié, en lisant les sommets et les facettes, et en construisant la structure de données correspondante. Les commentaires dans le fichier OFF sont ignorés.
    /// </summary>
    public static OffMesh Load(string path)
    {
        var ci = CultureInfo.InvariantCulture;

        var tokens = new List<string>();
        foreach (string rawLine in File.ReadAllLines(path))
        {
            string line = rawLine;
            int hash = line.IndexOf('#');
            if (hash >= 0) line = line.Substring(0, hash);
            tokens.AddRange(line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        }

        int p = 0;

        if (tokens.Count == 0 || tokens[p++] != "OFF")
            throw new Exception("Fichier invalide : il doit commencer par OFF");

        int nbVertices = int.Parse(tokens[p++], ci);
        int nbFaces = int.Parse(tokens[p++], ci);
        p++;

        var mesh = new OffMesh();

        for (int i = 0; i < nbVertices; i++)
        {
            float x = float.Parse(tokens[p++], ci);
            float y = float.Parse(tokens[p++], ci);
            float z = float.Parse(tokens[p++], ci);
            mesh.vertices.Add(new Vector3(x, y, z));
        }

        for (int f = 0; f < nbFaces; f++)
        {
            int n = int.Parse(tokens[p++], ci); // nb de sommets de la facette
            int[] idx = new int[n];
            for (int k = 0; k < n; k++)
                idx[k] = int.Parse(tokens[p++], ci);
            for (int k = 1; k < n - 1; k++)
                mesh.triangles.Add(new Vector3Int(idx[0], idx[k], idx[k + 1]));
        }

        return mesh;
    }

    /// <summary>
    /// Calcule le centre de gravité du maillage en faisant la moyenne des positions de tous les sommets. Cette méthode est utile pour centrer le maillage autour de l'origine.
    /// </summary>
    public Vector3 ComputeCentre()
    {
        Vector3 sum = Vector3.zero;
        foreach (Vector3 v in vertices) sum += v;
        return sum / vertices.Count;
    }

    /// <summary>
    /// Centre le maillage autour de l'origine en soustrayant le centre de gravité de chaque sommet. Après cette opération, le centre de gravité du maillage devrait être proche de (0, 0, 0).
    /// </summary>
    public void Center()
    {
        Vector3 c = ComputeCentre();
        for (int i = 0; i < vertices.Count; i++)
            vertices[i] -= c;
    }

    /// <summary>
    /// Calcule la plus grande coordonnée absolue parmi tous les sommets du maillage. Cette valeur est utilisée pour normaliser le maillage afin qu'il tienne dans un cube de taille 1.
    /// </summary>
    public float ComputeMaxAbsCoordinate()
    {
        float max = 0f;
        foreach (Vector3 v in vertices)
        {
            max = Mathf.Max(max, Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        }
        return max;
    }

    /// <summary>
    /// Normalise le maillage en divisant chaque sommet par la plus grande coordonnée absolue. Après cette opération, le maillage devrait tenir dans un cube de taille 1 centré à l'origine.
    /// </summary>
    public void Normalize()
    {
        float max = ComputeMaxAbsCoordinate();
        if (max <= 0f) return; // maillage vide ou réduit à un point
        for (int i = 0; i < vertices.Count; i++)
            vertices[i] /= max;
    }

    /// <summary>
    /// Calcule les normales des faces et des sommets du maillage. Les normales des faces sont calculées à partir des vecteurs de deux arêtes de chaque triangle, et les normales des sommets sont obtenues en faisant la moyenne des normales des faces adjacentes. Cette méthode est essentielle pour l'affichage correct du maillage avec un éclairage réaliste.
    /// </summary>
    public void ComputeNormals()
    {
        faceNormals.Clear();
        vertexNormals = new List<Vector3>(new Vector3[vertices.Count]); // tout à zéro

        foreach (Vector3Int t in triangles)
        {
            Vector3 a = vertices[t.x];
            Vector3 b = vertices[t.y];
            Vector3 c = vertices[t.z];

            Vector3 n = Vector3.Cross(b - a, c - a); // longueur = 2 x aire

            faceNormals.Add(n.normalized);

            vertexNormals[t.x] += n;
            vertexNormals[t.y] += n;
            vertexNormals[t.z] += n;
        }

        for (int i = 0; i < vertexNormals.Count; i++)
            vertexNormals[i] = vertexNormals[i].normalized;
    }

    /// <summary>
    /// Enregistre le maillage actuel dans un fichier OFF à l'emplacement spécifié. Le format OFF est respecté, avec le nombre de sommets et de faces, suivi des coordonnées des sommets et des indices des triangles. Cette méthode est utile pour exporter le maillage après avoir effectué des modifications telles que la suppression de faces.
    /// </summary>
    public void Save(string path)
    {
        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();

        sb.AppendLine("OFF");
        sb.AppendLine(vertices.Count + " " + triangles.Count + " 0");

        foreach (Vector3 v in vertices)
            sb.AppendLine(v.x.ToString("R", ci) + " " + v.y.ToString("R", ci) + " " + v.z.ToString("R", ci));

        foreach (Vector3Int t in triangles)
            sb.AppendLine("3 " + t.x + " " + t.y + " " + t.z);

        File.WriteAllText(path, sb.ToString());
    }

    /// <summary>
    /// Supprime un nombre aléatoire de faces du maillage actuel, en utilisant une graine pour le générateur de nombres aléatoires afin de garantir la reproductibilité. Après la suppression des faces, les sommets inutilisés sont également supprimés, et les normales sont recalculées pour l'affichage. Cette méthode est utile pour réduire la complexité du maillage ou pour créer des effets visuels intéressants.
    /// </summary>
    public void RemoveRandomFaces(int n, int seed = 0)
    {
        n = Mathf.Clamp(n, 0, triangles.Count);
        var rng = new System.Random(seed);
        for (int k = 0; k < n; k++)
            triangles.RemoveAt(rng.Next(triangles.Count));

        RemoveUnusedVertices();
    }

    /// <summary>
    /// Supprime les sommets inutilisés du maillage actuel en identifiant quels sommets sont encore référencés par les triangles. Les sommets utilisés sont conservés et renumérotés, tandis que les sommets inutilisés sont supprimés. Après cette opération, les indices des triangles sont mis à jour pour refléter les nouveaux indices des sommets. Les normales calculées précédemment ne sont plus valables après cette opération et doivent être recalculées si nécessaire.
    /// </summary>
    public void RemoveUnusedVertices()
    {
        // a) Quels sommets sont encore utilisés ?
        bool[] used = new bool[vertices.Count];
        foreach (Vector3Int t in triangles)
        {
            used[t.x] = true;
            used[t.y] = true;
            used[t.z] = true;
        }

        // b) On garde les utilisés et on note leur nouvel indice
        int[] remap = new int[vertices.Count]; // ancien indice -> nouvel indice
        var newVertices = new List<Vector3>();
        for (int i = 0; i < vertices.Count; i++)
        {
            if (used[i])
            {
                remap[i] = newVertices.Count;
                newVertices.Add(vertices[i]);
            }
            else remap[i] = -1;
        }
        vertices = newVertices;

        // c) On renumérote les triangles
        for (int k = 0; k < triangles.Count; k++)
        {
            Vector3Int t = triangles[k];
            triangles[k] = new Vector3Int(remap[t.x], remap[t.y], remap[t.z]);
        }

        // Les normales calculées avant ne sont plus valables
        faceNormals.Clear();
        vertexNormals.Clear();
    }

    /// <summary>
    /// Convertit un point du système de coordonnées du maillage OFF au système de coordonnées Unity. Cette conversion est nécessaire car les axes peuvent être orientés différemment entre les deux systèmes. Dans ce cas, l'axe X est inversé pour correspondre à la convention de Unity.
    /// </summary>
    static Vector3 ToUnity(Vector3 p)
    {
        return new Vector3(-p.x, p.y, p.z);
    }

    /// <summary>
    /// Convertit le maillage OFF en un Mesh Unity, en appliquant le flat shading si nécessaire. Si le flat shading est activé, chaque face du maillage est représentée par trois sommets distincts avec la même normale de face. Sinon, les normales des sommets sont utilisées pour un rendu plus lisse. Cette méthode est essentielle pour afficher correctement le maillage dans la scène Unity.
    /// </summary>
    public Mesh ToUnityMesh(bool flat)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var idx = new List<int>();

        if (flat)
        {
            for (int f = 0; f < triangles.Count; f++)
            {
                Vector3Int t = triangles[f];
                int b = verts.Count; // indice du 1er sommet de CE triangle

                verts.Add(ToUnity(vertices[t.x]));
                verts.Add(ToUnity(vertices[t.y]));
                verts.Add(ToUnity(vertices[t.z]));

                Vector3 n = ToUnity(faceNormals[f]);
                norms.Add(n);
                norms.Add(n);
                norms.Add(n);

                idx.Add(b);
                idx.Add(b + 2); // ordre inversé : (a, c, b)
                idx.Add(b + 1);
            }
        }
        else
        {
            for (int i = 0; i < vertices.Count; i++)
            {
                verts.Add(ToUnity(vertices[i]));
                norms.Add(ToUnity(vertexNormals[i]));
            }
            foreach (Vector3Int t in triangles)
            {
                idx.Add(t.x);
                idx.Add(t.z); // ordre inversé : (a, c, b)
                idx.Add(t.y);
            }
        }

        var mesh = new Mesh();
        mesh.indexFormat = IndexFormat.UInt32; // gros maillages (> 65535 sommets)
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(idx, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}