using System.Collections;
using UnityEngine;

[System.Serializable]
public class RandomElement {
    [SerializeReference] public RoomObjectData data;
    public float multiplier = 1f;

    public RandomElement(RoomObjectData data, float multiplier) {
        this.data = data;
        this.multiplier = multiplier;
    }
}