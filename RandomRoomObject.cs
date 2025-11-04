using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName="RoomObject", menuName="Create Random Room Object", order=1)]
public class RandomRoomObject : RoomObject {
    public float chance = 100f;

    public override void CreateRoomObject(Transform parent) {
        float rand = Random.Range(0f, 100f);
        if(rand < chance) base.CreateRoomObject(parent);
    }
}