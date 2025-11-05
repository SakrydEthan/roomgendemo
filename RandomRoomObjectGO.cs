using UnityEngine;
using UnityEditor;

public class RandomRoomObjectGO : RoomObjectGO {
    public float chance = 50f;

    public override RoomObject CreateRoomObjectSO() {
        RandomRoomObject obj = ScriptableObject.CreateInstance<RandomRoomObject>();
        obj.data = CreateData();
        obj.chance = chance;
        
        Debug.Log("Adding random room object");
        return obj as RandomRoomObject;
    }
}