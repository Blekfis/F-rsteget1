using UnityEngine;
using TMPro;

public class NPCTalkAndPatrol : MonoBehaviour
{
    [Header("Patrullering")]
    public Transform[] points;
    public float speed = 2f;
    public float waitTime = 1f;

    [Header("Dialog & Interaktion")]
    public GameObject interactPrompt;
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    [TextArea(2, 5)]
    public string[] dialogueLines;
    public bool facePlayerWhenTalking = true;

    [Header("Ljud")]
    public AudioSource audioSource;
    public AudioClip dialogueSound;
    [Range(0.8f, 1.2f)]
    public float minPitch = 0.95f;
    [Range(0.8f, 1.2f)]
    public float maxPitch = 1.05f;

    private Animator animator;
    private Transform playerTransform;
    private int currentPoint = 0;
    private float waitTimer = 0f;
    private int currentLine = 0;
    private bool playerInRange = false;
    private bool isTalking = false;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isTalking)
                StartDialogue();
            else
                NextLine();
        }

        if (isTalking)
        {
            SetIdleState();

            if (facePlayerWhenTalking && playerTransform != null)
            {
                Vector3 lookTarget = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
                transform.LookAt(lookTarget);
            }
            return;
        }

        Patrol();
    }

    void Patrol()
    {
        if (points == null || points.Length == 0) return;

        Transform target = points[currentPoint];
        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, target.position.z);
        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            transform.LookAt(targetPos);

            if (animator != null)
                animator.SetBool("isWalking", true);
        }
        else
        {
            SetIdleState();

            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                currentPoint = (currentPoint + 1) % points.Length;
                waitTimer = 0f;
            }
        }
    }

    void SetIdleState()
    {
        if (animator != null)
        {
            animator.SetBool("isWalking", false);
        }
    }

    void StartDialogue()
    {
        if (dialogueLines == null || dialogueLines.Length == 0) return;

        isTalking = true;
        currentLine = 0;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowLine();
        SetIdleState();
    }

    void NextLine()
    {
        currentLine++;
        if (currentLine < dialogueLines.Length)
        {
            ShowLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowLine()
    {
        if (dialogueText != null)
            dialogueText.text = dialogueLines[currentLine];

        PlayDialogueSound();
    }

    void PlayDialogueSound()
    {
        if (audioSource != null && dialogueSound != null)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(dialogueSound);
        }
    }

    void EndDialogue()
    {
        isTalking = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (interactPrompt != null && playerInRange)
            interactPrompt.SetActive(true);

        SetIdleState();
        waitTimer = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            playerTransform = other.transform;

            if (interactPrompt != null && !isTalking)
                interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerTransform = null;

            if (interactPrompt != null)
                interactPrompt.SetActive(false);

            if (isTalking)
                EndDialogue();
        }
    }
}