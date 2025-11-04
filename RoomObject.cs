using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName="RoomObject", menuName="Create Room Object", order=1)]
public class RoomObject : ScriptableObject {
    public RoomTemplate parentTemplate;
    [SerializeReference] public RoomObjectData data;
}