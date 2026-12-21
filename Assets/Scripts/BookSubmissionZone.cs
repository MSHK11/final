using UnityEngine;

public class BookSubmissionZone : MonoBehaviour
{
    public NPCManager npcManager;

    private void OnTriggerEnter(Collider other)
    {
        if (npcManager == null) return;

        // 1. 先檢查是不是「任務書」（有掛 BookItem 且有填 bookData）
        BookItem bookItem = other.GetComponentInParent<BookItem>();
        if (bookItem != null && bookItem.bookData != null)
        {
            npcManager.CheckBook(bookItem.bookData, bookItem.gameObject);
            return;
        }

        // 2. 如果是「裝飾書」（沒有 BookItem，但 Tag 設為 Book）
        if (other.CompareTag("Book") || (other.transform.parent != null && other.transform.parent.CompareTag("Book")))
        {
            npcManager.CheckWrongDecoBook();
        }
    }
}