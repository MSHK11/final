using UnityEngine;

[CreateAssetMenu(fileName = "NewRequest", menuName = "Library/NPC Request")]
public class NPCRequestData : ScriptableObject
{
    [TextArea(2, 4)]
    public string requestDialogue; // NPC 說的話（例如：「我想找跟宇宙黑洞有關的書！」）
    public string requiredKeyword; // 過關關鍵字（例如："宇宙"，必須跟 BookData 裡的 keywords 對得上！）
}