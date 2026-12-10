using UnityEngine;

[CreateAssetMenu(fileName = "New Location", menuName = "Map/Location Data")]
public class LocationData : ScriptableObject
{
    public string locationKey;
    public string locationName;
    [TextArea] public string description;
    public Sprite locationImage;
}