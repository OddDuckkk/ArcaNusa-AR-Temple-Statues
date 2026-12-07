
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewStatueData",
    menuName = "Pura AR/Statue Data"
)]
public class StatueData : ScriptableObject
{
    [Header("Basic Information")]
    public string statueID;
    public string statueName;

    [TextArea(3, 6)]
    public string description;

    [TextArea(3, 6)]
    public string history;

    [TextArea(3, 6)]
    public string philosophicalMeaning;

    [Header("Visual")]
    public Sprite thumbnail;
    public GameObject statuePrefab;
}
