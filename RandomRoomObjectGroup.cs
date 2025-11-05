using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName="RoomObject", menuName="Create Random Room Object Group", order=1)]
public class RandomRoomObjectGroup : RoomObject {
    public List<RandomElement> randomObjects = new List<RandomElement>();

    public override void CreateRoomObject(Transform parent) {
        int rand = Random.Range(0, randomObjects.Count);
        data = randomObjects[rand].data;
        base.CreateRoomObject(parent);
    }
}