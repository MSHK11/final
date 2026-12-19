using UnityEngine;

[CreateAssetMenu(fileName = "NewBook", menuName = "Library/Book Data")]
public class BookData : ScriptableObject
{
    public string bookID;          // 書本編號
    public string bookTitle;       // 書名
    [TextArea(2, 5)]
    public string description;     // 書本描述(給內部看的)
    public string[] keywords;      // 關鍵字/標籤(程式要抓取的)
}