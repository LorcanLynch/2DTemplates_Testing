using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue Configuration")]
    public DialogueConversation dialogue;

    [Header("Interaction Settings")]
    public bool requiresPlayerNearby = true;
    public float interactionDistance = 2f;
    public KeyCode interactionKey = KeyCode.E;

    [Header("Visual Feedback")]
    public GameObject interactionPrompt;

    private Transform player;
    private bool playerInRange = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Party")?.transform;
        print(player);
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null) return;

        // Check distance to player
        float distance = Vector2.Distance(transform.position, player.position);
        playerInRange = distance <= interactionDistance;

        // Show/hide interaction prompt
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(playerInRange && !DialogueManager.Instance.IsInDialogue());
        }

        // Handle interaction input
        if (playerInRange && Input.GetKeyDown(interactionKey))
        {
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
    {
        if (dialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartConversation(dialogue);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize interaction range in editor
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}