using UnityEngine;

public class Colisiones : MonoBehaviour {
    void Start() {

        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();
        
        foreach (MeshFilter mf in meshFilters) {

            if (mf.GetComponent<MeshCollider>() == null) {
                MeshCollider collider = mf.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = mf.sharedMesh;
                collider.convex = false; 
            }
        }
        
        
        Destroy(this);
    }
}