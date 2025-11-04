using System.Collections;
using UnityEngine;

[System.Serializable]
public class RoomObjectData {
    public GameObject go;
    public Vector3 pos;
    public Vector3 rot;
    public Vector3 scale;

    public RoomObjectData(GameObject go, Vector3 pos, Vector3 rot, Vector3 scale) {
        this.go = go;
        this.pos = pos;
        this.rot = rot;
        this.scale = scale;
    }
}