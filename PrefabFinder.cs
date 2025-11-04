using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PrefabFinder : MonoBehaviour {

    #if UNITY_EDITOR
    [ContextMenu("Find Prefab")]
    public void FindPrefab(){
        GameObject go = PrefabUtility.GetPrefabParent(gameObject) as GameObject;
        Debug.Log("prefab: "+go.name);
    }
    #endif
}