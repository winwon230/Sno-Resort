using UnityEngine;
using UnityEditor;

public class RemoveMeshColliders
{
    [MenuItem("GameObject/Remove All Mesh Colliders")]
    static void Remove()
    {
        foreach (GameObject go in Selection.gameObjects)
        {
            MeshCollider[] colliders =
                go.GetComponents<MeshCollider>();

            foreach (MeshCollider col in colliders)
            {
                Undo.DestroyObjectImmediate(col);
            }
        }
    }
}