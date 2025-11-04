using UnityEngine;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class RoomGenerator : MonoBehaviour {
    public RoomTemplate template;
    public GameObject parentPrefab;

    void Start() {
        //GenerateRoom();
    }


    #if UNITY_EDITOR
    [ContextMenu("Generate Room")]
    public void GenerateRoom() {
        GameObject go = Instantiate(parentPrefab) as GameObject;
        foreach(RoomObject obj in template.objects) {
            obj.CreateRoomObject(go.transform);
            //GameObject go = Instantiate(obj.data.go, obj.data.pos+transform.position, Quaternion.identity) as GameObject;
            //go.transform.localScale = obj.data.scale;
            //go.transform.Rotate(obj.data.rot);
        }
    }
    #endif
}