using UnityEngine;
using TMPro;

public class NpcProximityTest : MonoBehaviour
{
    public float distanceLimit = 4f;
    public TextMeshProUGUI promptText;
    public string messageWhenPressed = "Hej! Du tryckte E.";

    private Transform player;
    private bool talked = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;

        Debug.Log("NpcProximityTest startade. Hittade Player: " + (player != null ? player.name : "NEJ"));

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;

        float d = Vector3.Distance(transform.position, player.position);
        bool near = d <= distanceLimit;

        if (promptText != null)
            promptText.gameObject.SetActive(near);

        if (near && Input.GetKeyDown(KeyCode.E))
        {
            talked = !talked;
            Debug.Log("E trycktes! Avstånd: " + d);
            if (promptText != null)
                promptText.text = talked ? messageWhenPressed : "Tryck E";
        }
    }
}