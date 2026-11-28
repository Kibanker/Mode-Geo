using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class MeshData
{
    public List<Vector3> vertices = new List<Vector3>();
    public List<int> triangles = new List<int>();

    // Adds a point and returns its index (needed to build triangles later).
    public int AddVertex(Vector3 p)
    {
        vertices.Add(p);
        return vertices.Count - 1;
    }

    // Adds ONE triangle. Order a,b,c = clockwise seen from the visible side.
    public void AddTriangle(int a, int b, int c)
    {
        triangles.Add(a);
        triangles.Add(b);
        triangles.Add(c);
    }

    // Adds a quad as TWO triangles. a,b,c,d must go around the quad in the
    // same (clockwise-from-front) order. Split: (a,b,d) + (b,c,d).
    public void AddQuad(int a, int b, int c, int d)
    {
        AddTriangle(a, b, d);
        AddTriangle(b, c, d);
    }

    // Converts our lists into a real Unity Mesh.
    public Mesh ToMesh()
    {
        var mesh = new Mesh();
        // 32-bit indices: allows more than 65535 vertices (high resolutions).
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals(); // needed for lighting
        mesh.RecalculateBounds();
        return mesh;
    }
}


public class MeshBuilder : MonoBehaviour
{
    public MeshEnum.MeshType meshType;
    const float Eps = 1e-5f;

    [Header("Cylindre / Sphere / Cone")]
    public float radius = 1f;
    public float height = 2f;          // cylindre et cone
    public int meridians = 24;
    public int parallels = 12;         // sphere 

    [Header("Cone")]
    public float cutHeight = 0f;

    [Header("Bonus: troncage, mal fait mais j'ai pas réussi à terminer")]
    [Range(10f, 360f)]
    public float angleDegrees = 360f;
    
    public bool rebuildMesh = false; // pour tester

    MeshData meshData;

    void Start()
    {
        BuildMesh();
    }

    void Update()
    {
        if (rebuildMesh)
        {
            rebuildMesh = false;
            BuildMesh();
        }
    }
   
   /// <summary>
   /// Construit le maillage en fonction du type de maillage sélectionné (cylindre, cône, sphère) et des paramètres spécifiés. Cette méthode crée un objet MeshData correspondant au type de maillage choisi, puis l'assigne à un composant MeshFilter du GameObject pour le rendre visible dans la scène Unity.
   /// </summary>
    public void BuildMesh()
    {
        //  Clamp
        int mer = Mathf.Max(3, meridians);
        int par = Mathf.Max(2, parallels);
        float thetaMax = angleDegrees * Mathf.Deg2Rad;

        meshData = null;
        switch (meshType)
        {
            case MeshEnum.MeshType.Cylinder:
                meshData = BuildCylinder(radius, height, mer, thetaMax);
                break;
            case MeshEnum.MeshType.Cone:
                meshData = BuildCone(radius, height, cutHeight, mer, thetaMax);
                break;
            case MeshEnum.MeshType.Sphere:
                meshData = BuildSphere(radius, par, mer, thetaMax);
                break;
            default:
                Debug.LogWarning("Mesh type not implemented: " + meshType);
                break;
        }

        if (meshData != null)
        {   
            MeshFilter meshFilter = GetComponent<MeshFilter>();
            if (meshFilter == null)
                meshFilter = gameObject.AddComponent<MeshFilter>();

            meshFilter.mesh = meshData.ToMesh();
        }
    }
    

    /// <summary>
    /// Construit un maillage de frustum (cylindre tronqué ou cône tronqué) en fonction des paramètres spécifiés, tels que les rayons supérieur et inférieur, les hauteurs, le nombre de méridiens et l'angle maximum. Cette méthode génère les sommets et les triangles nécessaires pour représenter le frustum dans l'espace 3D.
    /// </summary>
    /// <param name="rBottom"></param>
    /// <param name="rTop"></param>
    /// <param name="yBottom"></param>
    /// <param name="yTop"></param>
    /// <param name="meridians"></param>
    /// <param name="thetaMax"></param>
    /// <returns></returns>
    public static MeshData Frustum(float rBottom, float rTop,
                                   float yBottom, float yTop,
                                   int meridians, float thetaMax)
    {   
        MeshData meshData = new MeshData();

        bool full = thetaMax >= 2f * Mathf.PI - 1e-4f;
        int ringCount = full ? meridians : meridians + 1;

        bool hasTop = rTop > Eps;

        // ---------- CORPS ----------
        int[] bottom = new int[ringCount];
        int[] top = new int[ringCount];

        for (int i = 0; i < ringCount; i++)
        {
            float theta = thetaMax * i / meridians;
            float c = Mathf.Cos(theta);
            float s = Mathf.Sin(theta);

            bottom[i] = meshData.AddVertex(new Vector3(rBottom * c, yBottom, rBottom * s));
            if (hasTop)
                top[i] = meshData.AddVertex(new Vector3(rTop * c, yTop, rTop * s));
        }

        for (int i = 0; i < meridians; i++)
        {
            int n = (i + 1) % ringCount;

            if (hasTop)
            {
                // Si le cône est tronqué, on ajoute un quadrilatère entre les sommets du bas et du haut. 
                meshData.AddQuad(bottom[i], top[i], top[n], bottom[n]);
            }
            else
            {
                // Sinon, on ajoute un triangle reliant les sommets du bas et le sommet de l'apex du cône.
                int apex = meshData.AddVertex(new Vector3(0f, yTop, 0f));
                meshData.AddTriangle(bottom[i], apex, bottom[n]);
            }
        }

        // HAUT 
        // On ajoute les disques de fermeture en haut et en bas du frustum si nécessaire. Le disque du bas est toujours ajouté, tandis que le disque du haut n'est ajouté que si le rayon supérieur est supérieur à une petite valeur epsilon (Eps).
        AddCap(meshData, rBottom, yBottom, meridians, ringCount, thetaMax, false);
        if (hasTop)
            AddCap(meshData, rTop, yTop, meridians, ringCount, thetaMax, true);

        // TRONCAGE 
        if (!full)
        {
            AddFrustumCutFace(meshData, rBottom, rTop, yBottom, yTop, 0f, false);
            AddFrustumCutFace(meshData, rBottom, rTop, yBottom, yTop, thetaMax, true);
        }

        return meshData;
    }

    /// <summary>
    ///  Ajoute un disque de fermeture (cap) à un maillage de frustum. Cette méthode génère les sommets et les triangles nécessaires pour créer un disque plat à l'une des extrémités du frustum, en fonction du rayon, de la hauteur, du nombre de méridiens et de l'orientation spécifiée (facingUp). Le disque est représenté par un sommet central et un anneau de sommets autour de celui-ci, formant des triangles pour remplir la surface du disque.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="radius"></param>
    /// <param name="y"></param>
    /// <param name="meridians"></param>
    /// <param name="ringCount"></param>
    /// <param name="thetaMax"></param>
    /// <param name="facingUp"></param>
    static void AddCap(MeshData m, float radius, float y, int meridians,
                       int ringCount, float thetaMax, bool facingUp)
    {
        int centre = m.AddVertex(new Vector3(0f, y, 0f));
        int[] ring = new int[ringCount];
        for (int i = 0; i < ringCount; i++)
        {
            float theta = thetaMax * i / meridians;
            ring[i] = m.AddVertex(new Vector3(radius * Mathf.Cos(theta), y,
                                              radius * Mathf.Sin(theta)));
        }

        for (int i = 0; i < meridians; i++)
        {
            int n = (i + 1) % ringCount;
            if (facingUp) m.AddTriangle(centre, ring[n], ring[i]);
            else          m.AddTriangle(centre, ring[i], ring[n]);
        }
    }

    /// <summary>
    ///  Ajoute une face de troncage à un maillage de frustum. Cette méthode génère les sommets et les triangles nécessaires pour créer une face plate qui ferme un coin du frustum à un angle donné.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="rB"></param>
    /// <param name="rT"></param>
    /// <param name="yB"></param>
    /// <param name="yT"></param>
    /// <param name="theta"></param>
    /// <param name="flip"></param>
    static void AddFrustumCutFace(MeshData m, float rB, float rT,
                                  float yB, float yT, float theta, bool flip)
    {
        float c = Mathf.Cos(theta);
        float s = Mathf.Sin(theta);

        int a = m.AddVertex(new Vector3(0f, yB, 0f));
        int b = m.AddVertex(new Vector3(rB * c, yB, rB * s));
        int d = m.AddVertex(new Vector3(0f, yT, 0f));

        if (rT > Eps) // trapezoid
        {
            int cc = m.AddVertex(new Vector3(rT * c, yT, rT * s));
            if (!flip) m.AddQuad(a, d, cc, b);
            else       m.AddQuad(a, b, cc, d);
        }
        else          // pointed cone: the profile is a triangle
        {
            if (!flip) m.AddTriangle(a, d, b);
            else       m.AddTriangle(a, b, d);
        }
    }


    //  EXERCICE 2: CYLINDRE
    /// <summary>
    /// Construit un maillage de cylindre en utilisant la méthode Frustum avec des rayons supérieur et inférieur identiques. Cette méthode génère les sommets et les triangles nécessaires pour représenter un cylindre dans l'espace 3D, en fonction du rayon, de la hauteur, du nombre de méridiens et de l'angle maximum spécifiés.
    /// </summary>
    /// <param name="radius"></param>
    /// <param name="height"></param>
    /// <param name="meridians"></param>
    /// <param name="thetaMax"></param>
    /// <returns></returns>
    public static MeshData BuildCylinder(float radius, float height, int meridians,
                                    float thetaMax = 2f * Mathf.PI)
    {
        return Frustum(radius, radius, -height / 2f, height / 2f, meridians, thetaMax);
    }
    //  EXERCICE 4: CONE
    /// <summary>
    /// Construit un maillage de cône en utilisant la méthode Frustum avec un rayon supérieur nul. Cette méthode génère les sommets et les triangles nécessaires pour représenter un cône dans l'espace 3D, en fonction du rayon, de la hauteur, de la hauteur de coupe (cutHeight), du nombre de méridiens et de l'angle maximum spécifiés. Si le cutHeight est supérieur à zéro et inférieur à la hauteur totale, le cône sera tronqué.
    /// </summary>
    /// <param name="radius"></param>
    /// <param name="height"></param>
    /// <param name="cutHeight"></param>
    /// <param name="meridians"></param>
    /// <param name="thetaMax"></param>
    /// <returns></returns>
    public static MeshData BuildCone(float radius, float height, float cutHeight,
                                int meridians, float thetaMax = 2f * Mathf.PI)
    {
        bool truncated = cutHeight > 0f && cutHeight < height;
        float yTop = truncated ? cutHeight : height;
        float rTop = truncated ? radius * (1f - cutHeight / height) : 0f;
        return Frustum(radius, rTop, 0f, yTop, meridians, thetaMax);
    }


    // EXERCICE 3: SPHERE
    /// <summary>
    /// Construit un maillage de sphère en générant les sommets et les triangles nécessaires pour représenter une sphère dans l'espace 3D, en fonction du rayon, du nombre de parallèles, du nombre de méridiens et de l'angle maximum spécifiés. Cette méthode crée des anneaux de sommets pour chaque parallèle et relie ces anneaux avec des quadrilatères formés par deux triangles, tout en ajoutant des triangles pour les pôles nord et sud. Si l'angle maximum est inférieur à 360 degrés, des faces de troncage sont également ajoutées pour créer une ouverture dans la sphère.
    /// </summary>
    /// <param name="radius"></param>
    /// <param name="parallels"></param>
    /// <param name="meridians"></param>
    /// <param name="thetaMax"></param>
    /// <returns></returns>
    public static MeshData BuildSphere(float radius, int parallels, int meridians,
                                  float thetaMax = 2f * Mathf.PI)
    {
        MeshData meshData = new MeshData();

        bool full = thetaMax >= 2f * Mathf.PI - 1e-4f;
        int ringCount = full ? meridians : meridians + 1;

        int north = meshData.AddVertex(new Vector3(0f, radius, 0f));
        int south = meshData.AddVertex(new Vector3(0f, -radius, 0f));

        int[,] ring = new int[parallels, ringCount];
        for (int j = 0; j < parallels; j++)
        {
            float phi = Mathf.PI * (j + 1) / (parallels + 1);
            for (int i = 0; i < ringCount; i++)
            {
                float theta = thetaMax * i / meridians;
                ring[j, i] = meshData.AddVertex(SpherePoint(radius, phi, theta));
            }
        }

        for (int j = 0; j < parallels - 1; j++)
        {
            for (int i = 0; i < meridians; i++)
            {
                int n = (i + 1) % ringCount;
                int A = ring[j, i];
                int B = ring[j, n];
                int C = ring[j + 1, i];
                int D = ring[j + 1, n];
                meshData.AddQuad(C, A, B, D);
            }
        }

        int last = parallels - 1;
        for (int i = 0; i < meridians; i++)
        {
            int n = (i + 1) % ringCount;
            meshData.AddTriangle(north, ring[0, n], ring[0, i]);
            meshData.AddTriangle(south, ring[last, i], ring[last, n]);
        }

        // BONUS 
        if (!full)
        {
            AddSphereCutFace(meshData, radius, parallels, 0f, false);
            AddSphereCutFace(meshData, radius, parallels, thetaMax, true);
        }
        return meshData;
    }

    /// <summary>
    /// Calcule les coordonnées d'un point sur la surface d'une sphère en utilisant les angles sphériques phi et theta, ainsi que le rayon spécifié. Cette méthode convertit les coordonnées sphériques en coordonnées cartésiennes (x, y, z) pour représenter un point sur la sphère dans l'espace 3D.
    /// </summary>
    /// <param name="r"></param>
    /// <param name="phi"></param>
    /// <param name="theta"></param>
    /// <returns></returns>
    static Vector3 SpherePoint(float r, float phi, float theta)
    {
        return new Vector3(r * Mathf.Sin(phi) * Mathf.Cos(theta),
                           r * Mathf.Cos(phi),
                           r * Mathf.Sin(phi) * Mathf.Sin(theta));
    }

    /// <summary>
    /// Ajoute une face de troncage à un maillage de sphère. Cette méthode génère les sommets et les triangles nécessaires pour créer une face plate qui ferme un coin de la sphère à un angle donné. Les sommets sont calculés en fonction du rayon, du nombre de parallèles, de l'angle spécifié et de l'orientation (flip) pour assurer que la face est correctement orientée par rapport à la surface de la sphère.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="r"></param>
    /// <param name="parallels"></param>
    /// <param name="theta"></param>
    /// <param name="flip"></param>
    static void AddSphereCutFace(MeshData m, float r, int parallels,
                                 float theta, bool flip)
    {
        int centre = m.AddVertex(Vector3.zero);
        int prev = m.AddVertex(SpherePoint(r, 0f, theta));

        for (int k = 1; k <= parallels + 1; k++)
        {
            float phi = Mathf.PI * k / (parallels + 1);  
            int cur = m.AddVertex(SpherePoint(r, phi, theta));

            if (!flip) m.AddTriangle(centre, prev, cur);
            else       m.AddTriangle(centre, cur, prev);

            prev = cur;
        }
    }
}
