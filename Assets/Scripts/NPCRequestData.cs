using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCRequest", menuName = "Library/NPC Request")]
public class NPCRequestData : ScriptableObject
{
    [Header("任務提示與答案")]
    public string requiredKeyword;
    public string requiredBookID;

    [Header("獨立劇情台詞")]
    [TextArea(2, 5)]
    public string requestDialogue;

    [TextArea(2, 5)]
    public string correctDialogue;

    [TextArea(2, 5)]
    public string wrongDialogue;
}