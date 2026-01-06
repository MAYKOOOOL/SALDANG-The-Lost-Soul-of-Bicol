using UnityEngine;

public class Portal : MonoBehaviour
{
    StageManager stageManager;
    PlayerMovement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stageManager = FindAnyObjectByType<StageManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerMovement != null && playerMovement.interact)
        {
            stageManager.TriggerStageComplete();
            playerMovement.transform.position = new Vector2(0, 0); // Move player to center to avoid issues
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerMovement = collision.GetComponent<PlayerMovement>();
            UIScript uiScript = FindAnyObjectByType<UIScript>();
            uiScript.InteractText("Press E to enter the portal", true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            UIScript uiScript = FindAnyObjectByType<UIScript>();
            uiScript.InteractText("", false);
        }
    }
}
