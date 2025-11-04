using UnityEngine;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class RoomGenerator : MonoBehaviour {
    public RoomTemplate template;

    void Start() {
        //GenerateRoom();
    }


    #if UNITY_EDITOR
    [ContextMenu("Generate Room")]
    public void GenerateRoom() {
        foreach(RoomObject obj in template.objects) {
            GameObject go = Instantiate(obj.data.go, obj.data.pos, Quaternion.identity) as GameObject;
            go.transform.localScale = obj.data.scale;
            go.transform.Rotate(obj.data.rot);
        }
    }
    #endif
}