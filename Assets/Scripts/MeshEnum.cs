using UnityEngine;
/// <summary>
/// Cette classe contient l'énumération des types de maillages disponibles pour les objets 3D.
/// </summary>

public class MeshEnum : MonoBehaviour
{
    public enum MeshType
    {
        Cylinder,
        Sphere,
        Cone,

        Truncated
    }
}
