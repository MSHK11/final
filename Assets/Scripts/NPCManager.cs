using System.Collections;
using UnityEngine;
using TMPro;

public class NPCManager : MonoBehaviour
{
    [Header("NPC 題庫與介面")]
    public NPCRequestData[] allRequests;
    public TextMeshProUGUI dialogueText;
    public Animator npcAnimator;

    [Header("走動設定 (可選)")]
    public Transform counterSpot; // 櫃台前要站的位置
    public float walkSpeed = 1.5f;

    private NPCRequestData currentRequest;
    private bool isChecking = false; // 防止玩家連續塞書導致動畫錯亂

    void Start()
    {
        StartCoroutine(NPCArriveRoutine());
    }

    // 1. NPC 走來 ➔ 提需求
    IEnumerator NPCArriveRoutine()
    {
        if (allRequests.Length == 0) yield break;

        // 隨機抽題
        currentRequest = allRequests[Random.Range(0, allRequests.Length)];

        // 如果有設定櫃台目標點，就慢慢走過去
        if (counterSpot != null && npcAnimator != null)
        {
            dialogueText.text = ""; // 走路時先不顯示文字
            while (Vector3.Distance(npcAnimator.transform.position, counterSpot.position) > 0.05f)
            {
                npcAnimator.transform.position = Vector3.MoveTowards(
                    npcAnimator.transform.position,
                    counterSpot.position,
                    walkSpeed * Time.deltaTime
                );
                yield return null;
            }
        }

        // 走到定位，開始說話提需求！
        if (npcAnimator != null) npcAnimator.SetTrigger("Talk");
        if (dialogueText != null) dialogueText.text = currentRequest.requestDialogue;
    }

    // 2. 玩家放書上櫃台時由 BookSubmissionZone 呼叫
    public void CheckBook(BookData submittedBook)
    {
        if (isChecking || currentRequest == null || submittedBook == null) return;
        StartCoroutine(CheckBookRoutine(submittedBook));
    }

    // 3. 思考 1.5 秒 ➔ 揭曉結果（開心 / 搖頭）
    IEnumerator CheckBookRoutine(BookData submittedBook)
    {
        isChecking = true;

        // 先做思考動作
        if (dialogueText != null) dialogueText.text = "嗯...讓我看看這本書...";
        if (npcAnimator != null) npcAnimator.SetTrigger("Think");

        yield return new WaitForSeconds(1.5f); // 思考停頓時間

        // 比對關鍵字
        bool isMatch = false;
        foreach (string kw in submittedBook.keywords)
        {
            if (kw == currentRequest.requiredKeyword)
            {
                isMatch = true;
                break;
            }
        }

        if (isMatch)
        {
            if (dialogueText != null) dialogueText.text = "太感謝你了！這正是我要找的書！";
            if (npcAnimator != null) npcAnimator.SetTrigger("Thank");
            yield return new WaitForSeconds(2.5f);
            isChecking = false;
            StartCoroutine(NPCArriveRoutine()); // 換下一題／下一位
        }
        else
        {
            if (dialogueText != null) dialogueText.text = "這好像不是我要找的書耶，可以再幫我看看嗎？";
            if (npcAnimator != null) npcAnimator.SetTrigger("Wrong");
            yield return new WaitForSeconds(1.5f);
            isChecking = false;
        }
    }
}