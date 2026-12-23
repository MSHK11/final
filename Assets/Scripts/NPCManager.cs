using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public enum NPCMode
{
    FixedPairShuffledOrder,
    RandomAnyRequest
}

[System.Serializable]
public class NPCEntry
{
    public string label;
    public Animator npcAnimator;
    public NPCRequestData request;
}

public class NPCManager : MonoBehaviour
{
    [Header("開始與結束介面")]
    public GameObject startMenuCanvas;
    public TextMeshProUGUI startGoalText; // 新增：拖入 StartMenuCanvas 底下的 GoalText
    public GameObject exitButtonObj;

    [Header("開場與結尾畫面設定")]
    public GameObject centerNoticePanel;
    public TextMeshProUGUI centerNoticeText;
    public float introDisplayDuration = 3.0f;
    private int successCount = 0;
    private int totalCustomers = 5;

    [Header("答對與答錯音效")]
    public AudioSource sfxSource;
    public AudioClip correctSFX;
    public AudioClip wrongSFX;

    [Header("模式切換")]
    public NPCMode mode = NPCMode.FixedPairShuffledOrder;

    [Header("固定NPC配對（只隨機順序）")]
    public NPCEntry[] npcEntries;

    [Header("單一NPC隨機抽題")]
    public NPCRequestData[] allRequests;
    public Animator npcAnimator;

    [Header("共用介面")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI missionText;

    [Header("打字機與互動距離設定")]
    public float typingSpeed = 0.05f;
    public float talkTriggerDistance = 2.5f;

    [Header("走動設定")]
    public Transform spawnSpot;
    public Transform counterSpot;
    public Transform exitSpot;
    public Transform playerCamera;
    public float walkSpeed = 1.5f;

    private Animator activeAnimator;
    private NPCRequestData currentRequest;
    private GameObject currentBookObject;
    private bool isChecking = false;
    private bool isWaitingForBook = false;

    private List<NPCEntry> shuffledQueue = new List<NPCEntry>();
    private int currentQueueIndex = 0;

    void Start()
    {
        successCount = 0;

        if (mode == NPCMode.FixedPairShuffledOrder && npcEntries != null)
        {
            totalCustomers = npcEntries.Length;
            foreach (var entry in npcEntries)
            {
                if (entry.npcAnimator != null)
                    entry.npcAnimator.gameObject.SetActive(false);
            }
            ShuffleEntries();
        }
        else
        {
            totalCustomers = 5;
        }

        // 自動更新 StartMenuCanvas 底下的開頭目標文字
        if (startGoalText != null)
            startGoalText.text = $"Today's Mission:\nServe {totalCustomers} customers!";

        // 先隱藏對話框、提示框與 Exit 按鈕，只顯示開始介面等玩家按 Start Game
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (centerNoticePanel != null) centerNoticePanel.SetActive(false);
        if (exitButtonObj != null) exitButtonObj.SetActive(false);
        if (startMenuCanvas != null) startMenuCanvas.SetActive(true);
    }

    // 給「Start Game」按鈕呼叫
    public void OnStartGameClicked()
    {
        if (startMenuCanvas != null) startMenuCanvas.SetActive(false);
        StartCoroutine(GameStartRoutine());
    }

    // 給「Exit」按鈕呼叫
    public void OnExitGameClicked()
    {
        Application.Quit();
        Debug.Log("遊戲已退出（打包進 VR 後才會真的關閉）");
    }

    IEnumerator GameStartRoutine()
    {
        if (centerNoticePanel != null) centerNoticePanel.SetActive(true);
        if (centerNoticeText != null)
            centerNoticeText.text = $"Today's Mission:\nServe {totalCustomers} customers!";

        yield return new WaitForSeconds(introDisplayDuration);

        if (centerNoticePanel != null) centerNoticePanel.SetActive(false);

        StartCoroutine(NPCArriveRoutine());
    }

    private void ShuffleEntries()
    {
        shuffledQueue.Clear();
        if (npcEntries == null || npcEntries.Length == 0) return;

        shuffledQueue.AddRange(npcEntries);
        for (int i = 0; i < shuffledQueue.Count; i++)
        {
            int randIndex = Random.Range(i, shuffledQueue.Count);
            var temp = shuffledQueue[i];
            shuffledQueue[i] = shuffledQueue[randIndex];
            shuffledQueue[randIndex] = temp;
        }
        currentQueueIndex = 0;
    }

    IEnumerator NPCArriveRoutine()
    {
        isWaitingForBook = false;

        if (mode == NPCMode.FixedPairShuffledOrder)
        {
            if (shuffledQueue.Count == 0) yield break;

            // 全部 NPC 都完成後顯示結尾結算畫面與 Exit 按鈕，不再重複循環
            if (currentQueueIndex >= shuffledQueue.Count)
            {
                if (dialoguePanel != null) dialoguePanel.SetActive(false);
                if (missionText != null) missionText.text = "none";

                if (centerNoticePanel != null) centerNoticePanel.SetActive(true);
                if (centerNoticeText != null)
                    centerNoticeText.text = $"End of the day!\nSuccessfully served {successCount}/{totalCustomers} customers!";

                if (exitButtonObj != null) exitButtonObj.SetActive(true);

                yield break;
            }

            NPCEntry nextEntry = shuffledQueue[currentQueueIndex];
            currentQueueIndex++;

            activeAnimator = nextEntry.npcAnimator;
            currentRequest = nextEntry.request;

            if (activeAnimator != null)
            {
                if (spawnSpot != null)
                    activeAnimator.transform.position = spawnSpot.position;

                activeAnimator.gameObject.SetActive(true);
            }
        }
        else
        {
            if (allRequests == null || allRequests.Length == 0) yield break;
            activeAnimator = npcAnimator;
            currentRequest = allRequests[Random.Range(0, allRequests.Length)];
        }

        if (currentRequest == null) yield break;

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (dialogueText != null) dialogueText.text = "";
        if (missionText != null) missionText.text = "none";

        // 走到櫃台
        if (counterSpot != null && activeAnimator != null)
        {
            activeAnimator.SetBool("isWalking", true);

            Vector3 npcFlat = new Vector3(activeAnimator.transform.position.x, 0, activeAnimator.transform.position.z);
            Vector3 targetFlat = new Vector3(counterSpot.position.x, 0, counterSpot.position.z);

            while (Vector3.Distance(npcFlat, targetFlat) > 0.25f)
            {
                MoveAndFace(counterSpot.position);
                npcFlat = new Vector3(activeAnimator.transform.position.x, 0, activeAnimator.transform.position.z);
                yield return null;
            }

            activeAnimator.SetBool("isWalking", false);
        }

        // 等玩家走到桌子邊才觸發對話
        if (playerCamera != null && counterSpot != null)
        {
            Vector3 targetSpotFlat = new Vector3(counterSpot.position.x, 0, counterSpot.position.z);
            while (true)
            {
                if (activeAnimator != null) FacePosition(playerCamera.position);

                Vector3 playerFlat = new Vector3(playerCamera.position.x, 0, playerCamera.position.z);
                if (Vector3.Distance(playerFlat, targetSpotFlat) <= talkTriggerDistance)
                {
                    break;
                }
                yield return null;
            }
        }

        // 顯示對話框，並全程維持說話動畫直到打字結束
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);

        yield return StartCoroutine(TypeText(currentRequest.requestDialogue));

        if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

        // 說完話才更新上方關鍵字，並開始等玩家放書
        if (missionText != null) missionText.text = currentRequest.requiredKeyword;
        isWaitingForBook = true;
    }

    IEnumerator TypeText(string fullText)
    {
        if (dialogueText == null) yield break;

        dialogueText.text = "";
        foreach (char c in fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    // 同時傳入書本GameObject，答對時可以讓書本消失
    public void CheckBook(BookData submittedBook, GameObject bookObject)
    {
        if (!isWaitingForBook || isChecking || currentRequest == null || submittedBook == null) return;
        currentBookObject = bookObject;
        StartCoroutine(CheckBookRoutine(submittedBook));
    }

    IEnumerator CheckBookRoutine(BookData submittedBook)
    {
        isChecking = true;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (activeAnimator != null) activeAnimator.SetTrigger("Think");
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);
        yield return StartCoroutine(TypeText("Hmm......"));
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

        yield return new WaitForSeconds(1.5f);

        bool isMatch = (submittedBook.bookID == currentRequest.requiredBookID);

        if (isMatch)
        {
            isWaitingForBook = false;
            successCount++;

            if (sfxSource != null && correctSFX != null)
                sfxSource.PlayOneShot(correctSFX);

            if (activeAnimator != null) activeAnimator.SetTrigger("Thank");
            if (missionText != null) missionText.text = "none";

            string reply = string.IsNullOrEmpty(currentRequest.correctDialogue)
                ? "Thanks!This is the book I want!"
                : currentRequest.correctDialogue;

            if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);
            yield return StartCoroutine(TypeText(reply));
            if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

            yield return new WaitForSeconds(1.5f);

            if (currentBookObject != null)
            {
                currentBookObject.SetActive(false);
                currentBookObject = null;
            }

            yield return StartCoroutine(NPCLeaveAndNextRoutine());
        }
        else
        {
            isWaitingForBook = false;

            if (sfxSource != null && wrongSFX != null)
                sfxSource.PlayOneShot(wrongSFX);

            if (activeAnimator != null) activeAnimator.SetTrigger("Wrong");
            if (missionText != null) missionText.text = "none";

            string reply = string.IsNullOrEmpty(currentRequest.wrongDialogue)
                ? "This isn't the book I want......"
                : currentRequest.wrongDialogue;

            if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);
            yield return StartCoroutine(TypeText(reply));
            if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

            yield return new WaitForSeconds(1.5f);

            yield return StartCoroutine(NPCLeaveAndNextRoutine());
        }
    }

    public void CheckWrongDecoBook()
    {
        if (!isWaitingForBook || isChecking || currentRequest == null) return;
        StartCoroutine(WrongDecoBookRoutine());
    }

    IEnumerator WrongDecoBookRoutine()
    {
        isChecking = true;
        isWaitingForBook = false;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (activeAnimator != null) activeAnimator.SetTrigger("Think");
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);
        yield return StartCoroutine(TypeText("Hmm......"));
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

        yield return new WaitForSeconds(1.2f);

        if (sfxSource != null && wrongSFX != null)
            sfxSource.PlayOneShot(wrongSFX);

        if (activeAnimator != null) activeAnimator.SetTrigger("Wrong");
        if (missionText != null) missionText.text = "none";

        string reply = string.IsNullOrEmpty(currentRequest.wrongDialogue)
            ? "This isn't the book I want......"
            : currentRequest.wrongDialogue;

        if (activeAnimator != null) activeAnimator.SetBool("isTalking", true);
        yield return StartCoroutine(TypeText(reply));
        if (activeAnimator != null) activeAnimator.SetBool("isTalking", false);

        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(NPCLeaveAndNextRoutine());
    }

    IEnumerator NPCLeaveAndNextRoutine()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (exitSpot != null && activeAnimator != null)
        {
            if (dialogueText != null) dialogueText.text = "";
            activeAnimator.SetBool("isWalking", true);

            yield return new WaitForSeconds(0.15f);

            Vector3 npcFlat = new Vector3(activeAnimator.transform.position.x, 0, activeAnimator.transform.position.z);
            Vector3 exitFlat = new Vector3(exitSpot.position.x, 0, exitSpot.position.z);

            while (Vector3.Distance(npcFlat, exitFlat) > 0.25f)
            {
                MoveAndFace(exitSpot.position);
                npcFlat = new Vector3(activeAnimator.transform.position.x, 0, activeAnimator.transform.position.z);
                yield return null;
            }

            activeAnimator.SetBool("isWalking", false);
            yield return new WaitForSeconds(0.5f);
        }

        if (mode == NPCMode.FixedPairShuffledOrder && activeAnimator != null)
        {
            activeAnimator.gameObject.SetActive(false);
        }

        isChecking = false;

        StartCoroutine(NPCArriveRoutine());
    }

    private void MoveAndFace(Vector3 targetPos)
    {
        Vector3 currentPos = activeAnimator.transform.position;
        Vector3 toTarget = targetPos - currentPos;
        toTarget.y = 0;

        if (toTarget.sqrMagnitude < 0.01f) return;

        Vector3 moveDir = toTarget.normalized;

        Vector3 rayOrigin = currentPos + Vector3.up * 0.6f;
        if (Physics.Raycast(rayOrigin, moveDir, 1.0f))
        {
            Vector3 rightDir = Vector3.Cross(Vector3.up, moveDir).normalized;
            if (!Physics.Raycast(rayOrigin, rightDir, 1.0f))
            {
                moveDir = (moveDir + rightDir * 1.5f).normalized;
            }
            else
            {
                moveDir = (moveDir - rightDir * 1.5f).normalized;
            }
        }

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            activeAnimator.transform.rotation = Quaternion.Slerp(
                activeAnimator.transform.rotation,
                targetRot,
                Time.deltaTime * 8f
            );
        }

        Vector3 nextPos = currentPos + moveDir * walkSpeed * Time.deltaTime;
        nextPos.y = currentPos.y;
        activeAnimator.transform.position = nextPos;
    }

    private void FacePosition(Vector3 targetPos)
    {
        Vector3 lookPos = targetPos - activeAnimator.transform.position;
        lookPos.y = 0;
        if (lookPos != Vector3.zero)
        {
            activeAnimator.transform.rotation = Quaternion.LookRotation(lookPos);
        }
    }
}