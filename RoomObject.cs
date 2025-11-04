using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName="RoomObject", menuName="Create Room Object", order=1)]
public class RoomObject : ScriptableObject {
    public RoomTemplate parentTemplate;
    public GameObject GO;
    public Vector3 pos;
    public Vector3 rot;
    public Vector3 scale;
}