using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName="RoomObject", menuName="Create Room Object", order=1)]
public class RoomObject : ScriptableObject {
    public RoomTemplate parentTemplate;
    [SerializeReference] public RoomObjectData data;

    public virtual void CreateRoomObject(Transform parent) {
        GameObject go = Instantiate(data.go, parent, false) as GameObject;
        go.transform.localPosition = data.pos;
        go.transform.localScale = data.scale;
        go.transform.Rotate(data.rot);
    }
}