using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    [Header("PERSONAJES")]
    public CustomerType firstMissionCustomer;
    public CustomerType secondMissionCustomer;
    public CustomerType joinedMissionCustomer;

    [Header("CABEZA")]
    public IngredientComponent headIngredient;

    [Header("TARJETA")]
    public GameObject cardPrefab;
    public Transform cardPosition;

    [Header("DIÁLOGOS")]
    public List<string> santiDialogues = new List<string>();
    public List<string> antonioDialogues = new List<string>();

    [Header("DURACIÓN")]
    public float dialogueDuration = 2.5f;

    private CustomerSpawner spawner;
    private GameObject currentCard;

    private void Start()
    {
        spawner = FindObjectOfType<CustomerSpawner>();

        if (GameManager.Instance != null &&
            GameManager.Instance.missionCardAvailable &&
            !GameManager.Instance.characterMissionCompleted)
        {
            SpawnCard();
        }
    }

    public void OnHeadDelivered()
    {
        GameManager gm = GameManager.Instance;

        if (gm == null || gm.headDelivered || gm.characterMissionCompleted)
            return;

        if (spawner == null)
            spawner = FindObjectOfType<CustomerSpawner>();

        gm.headDelivered = true;
        gm.missionCardAvailable = true;

        if (spawner != null)
        {
            spawner.OnMissionDialogueSequence(santiDialogues, dialogueDuration);
            StartCoroutine(SpawnCardAfterDelay(santiDialogues.Count));
        }
    }

    private IEnumerator SpawnCardAfterDelay(int dialogueCount)
    {
        float waitTime = dialogueCount * dialogueDuration
        + spawner.exitHoldBefore
        + spawner.exitFadeDuration
        + spawner.exitSilhouetteFadeOut
        + spawner.nextCustomerDelay;

        yield return new WaitForSeconds(waitTime);

        SpawnCard();
    }

    public bool TryDeliverCard(ClientComponent client)
    {
        GameManager gm = GameManager.Instance;

        if (gm == null || client == null)
            return false;

        if (!gm.missionCardAvailable || gm.characterMissionCompleted)
            return false;

        if (client.CustomerType != secondMissionCustomer)
            return false;

        if (spawner == null || spawner.IsChangingCustomer)
            return false;

        gm.missionCardAvailable = false;
        gm.characterMissionCompleted = true;

        if (currentCard != null)
        {
            Destroy(currentCard);
            currentCard = null;
        }

        spawner.OnMissionDialogueSequence(antonioDialogues, dialogueDuration);

        return true;
    }

    private void SpawnCard()
    {
        if (currentCard != null)
            return;

        GameManager gm = GameManager.Instance;

        if (gm == null || !gm.missionCardAvailable || gm.characterMissionCompleted)
            return;

        if (cardPrefab == null || cardPosition == null)
        {
            Debug.LogWarning("Falta asignar el prefab o la posición de la tarjeta.");
            return;
        }

        currentCard = Instantiate(cardPrefab, cardPosition.position, cardPosition.rotation);

        DragCard dragCard = currentCard.GetComponent<DragCard>();

        if (dragCard != null)
            dragCard.missionManager = this;
        else
            Debug.LogWarning("El prefab de la tarjeta necesita el componente DragCard.");
    }


}