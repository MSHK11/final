using UnityEngine;

public class BookSubmissionZone : MonoBehaviour
{
    public NPCManager npcManager; // 拖入掛有NPCManager的物件

    private void OnTriggerEnter(Collider other)
    {
        // 尋找碰進來的物體身上有沒有BookItem腳本
        BookItem book = other.GetComponentInParent<BookItem>();
        
        if (book != null && book.data != null)
        {
            npcManager.CheckBook(book.data);
        }
    }
}