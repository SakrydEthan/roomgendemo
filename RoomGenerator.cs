using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RoomGenerator : MonoBehaviour {
    public RoomTemplate template;

    void Start() {
        GenerateRoom();
    }

    public void GenerateRoom() {
        foreach(RoomObject obj in template.objects) {
            Instantiate(obj.GO, obj.pos, transform.rotation);
        }
    }
}