using UnityEngine;
using UnityEditor;

public class RandomRoomObjectGO : RoomObjectGO {
    public float chance = 50f;

    public virtual RoomObject CreateRoomObjectSO() {
        RandomRoomObject obj = ScriptableObject.CreateInstance<RandomRoomObject>();
        obj.data = CreateData();
        obj.chance = chance;
        
        return obj as RandomRoomObject;
    }
}