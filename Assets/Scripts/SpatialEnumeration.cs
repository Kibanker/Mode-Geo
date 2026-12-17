using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Crée une représentation volumique de sphères par énumération spatiale. Une boîte englobante cubique est calculée autour de toutes les sphères, puis découpée en cubes dont la taille est réglable (ce qui fixe la résolution de la représentation). Un cube est affiché selon l'opérateur choisi (union ou intersection) appliqué aux sphères de la liste.
/// </summary>
public class SpatialEnumeration : MonoBehaviour
{
    public enum BlendOperator { Union, Intersection }

    [SerializeField] private List<Transform> spheres = new List<Transform>();
    [SerializeField] private BlendOperator blendOperator = BlendOperator.Union;
    [SerializeField] private float cubeSize = 0.25f;
    [SerializeField] private Material cubeMaterial;

    private readonly List<GameObject> cubes = new List<GameObject>();

    /// <summary>
    /// Génère l'énumération spatiale au lancement de la scène.
    /// </summary>
    private void Start()
    {
        Generate();
    }

    /// <summary>
    /// Supprime les cubes existants puis reconstruit l'énumération spatiale. Le nombre de cubes par axe est déduit de la taille de cube choisie et de la taille de la boîte englobante. Chaque cellule est testée au niveau de son centre, et un cube est créé si ce centre appartient à la forme obtenue avec l'opérateur courant. Peut aussi être lancée depuis le menu contextuel du composant pour tester une nouvelle taille de cube.
    /// </summary>
    [ContextMenu("Generate")]
    public void Generate()
    {
        ClearCubes();

        if (spheres.Count == 0 || cubeSize <= 0f)
        {
            return;
        }

        Bounds box = ComputeBoundingBox();
        int cellCount = Mathf.CeilToInt(box.size.x / cubeSize);
        Vector3 minCorner = box.center - Vector3.one * cellCount * cubeSize * 0.5f;

        for (int x = 0; x < cellCount; x++)
        {
            for (int y = 0; y < cellCount; y++)
            {
                for (int z = 0; z < cellCount; z++)
                {
                    Vector3 center = minCorner + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * cubeSize;

                    if (IsInsideShape(center))
                    {
                        CreateCube(center, cubeSize);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Calcule la boîte englobante cubique qui contient toutes les sphères de la liste. La boîte est rendue cubique en reprenant la plus grande de ses dimensions.
    /// </summary>
    private Bounds ComputeBoundingBox()
    {
        Bounds box = new Bounds(spheres[0].position, Vector3.zero);

        foreach (Transform sphere in spheres)
        {
            float radius = GetRadius(sphere);
            box.Encapsulate(new Bounds(sphere.position, Vector3.one * radius * 2f));
        }

        float side = Mathf.Max(box.size.x, box.size.y, box.size.z);
        return new Bounds(box.center, Vector3.one * side);
    }

    /// <summary>
    /// Retourne le rayon d'une sphère Unity à partir de son échelle (la sphère primitive a un diamètre de 1).
    /// </summary>
    private float GetRadius(Transform sphere)
    {
        return sphere.lossyScale.x * 0.5f;
    }

    /// <summary>
    /// Indique si un point appartient à une sphère donnée, c'est-à-dire si sa distance au centre est inférieure ou égale au rayon.
    /// </summary>
    private bool IsInsideSphere(Vector3 point, Transform sphere)
    {
        return Vector3.Distance(point, sphere.position) <= GetRadius(sphere);
    }

    /// <summary>
    /// Applique l'opérateur de mélange courant : en union, le point doit appartenir à au moins une sphère ; en intersection, il doit appartenir à toutes les sphères.
    /// </summary>
    private bool IsInsideShape(Vector3 point)
    {
        if (blendOperator == BlendOperator.Union)
        {
            foreach (Transform sphere in spheres)
            {
                if (IsInsideSphere(point, sphere))
                {
                    return true;
                }
            }
            return false;
        }

        foreach (Transform sphere in spheres)
        {
            if (!IsInsideSphere(point, sphere))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Crée un cube à la position donnée, avec la taille donnée, et l'enregistre dans la liste pour pouvoir le supprimer plus tard. Le collider est retiré car il n'est pas utile ici.
    /// </summary>
    private void CreateCube(Vector3 position, float size)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(cube.GetComponent<Collider>());
        cube.transform.SetParent(transform, true);
        cube.transform.position = position;
        cube.transform.localScale = Vector3.one * size;

        if (cubeMaterial != null)
        {
            cube.GetComponent<MeshRenderer>().sharedMaterial = cubeMaterial;
        }

        cubes.Add(cube);
    }

    /// <summary>
    /// Détruit tous les cubes générés précédemment.
    /// </summary>
    private void ClearCubes()
    {
        foreach (GameObject cube in cubes)
        {
            Destroy(cube);
        }
        cubes.Clear();
    }
}