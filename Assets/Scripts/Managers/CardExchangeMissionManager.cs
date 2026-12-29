
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CardExchangeMissionManager : MonoBehaviour
{
    [Header("PERSONAJES")]
    public CustomerType firstCustomer;
    public CustomerType secondCustomer;

    [Header("CARTAS")]
    public GameObject cardAPrefab;
    public Transform cardAPosition;
    public GameObject cardBPrefab;
    public Transform cardBPosition;

    [Header("DIÁLOGOS")]
    public List<string> firstCustomerDialogues = new List<string>();
    public List<string> secondCustomerDialogues = new List<string>();
    public List<string> secondCustomerThanks = new List<string>();
    public List<string> firstCustomerThanks = new List<string>();

    [Header("RECOMPENSAS")]
    public int rewardForFirstExchange = 50;
    public int rewardForCompletingMission = 100;

    [Header("DURACIÓN")]
    public float dialogueDuration = 2.5f;

    [Header("DÍA DE INICIO DE LA MISIÓN")]
    public int missionDay = 2;

    private CustomerSpawner spawner;
    private GameObject currentCard;

    // Progreso: 0 = sin empezar, 1 = carta A disponible,
    // 2 = B esperando la carta A, 3 = intercambio en curso,
    // 4 = carta B disponible, 5 = misión completada.
    private static int missionStage;
   

    private void Start()
    {
        spawner = FindObjectOfType<CustomerSpawner>();

        SpawnPendingCard();
    }

    public static void ResetProgress()
    {
        missionStage = 0;       
    }

    public bool OnCustomerSpawned(CustomerType customerType)
    {
        if (customerType == firstCustomer &&
        missionStage == 0 &&
        GameManager.Instance.currentDay == missionDay)
        {
            if (spawner.OnExchangeDialogueSequence(
                firstCustomerDialogues,
                dialogueDuration,
                true))
            {
                missionStage = 1;
                StartCoroutine(SpawnCardAAfterDialogues());
                return true;
            }
        }

        if (customerType == secondCustomer && missionStage == 1)
        {
            if (spawner.OnExchangeDialogueSequence(
                secondCustomerDialogues,
                dialogueDuration,
                false))
            {
                missionStage = 2;
                return true;
            }
        }

        return false;
    }

    private IEnumerator SpawnCardAAfterDialogues()
    {
        yield return new WaitForSeconds(
            firstCustomerDialogues.Count * dialogueDuration
        );

        SpawnCard(cardAPrefab, cardAPosition);
    }

    public bool TryDeliverCard(ClientComponent client)
    {
        if (client == null)
            return false;

        CustomerType customerType = client.CustomerType;

        // Entregar carta A a B.
        if (missionStage == 2 && customerType == secondCustomer)
        {
            missionStage = 3;

            DestroyCurrentCard();

            AddReward(rewardForFirstExchange);

            StartCoroutine(CompleteFirstExchange());

            return true;
        }

        // Entregar carta B a A.
        if (missionStage == 4 && customerType == firstCustomer)
        {
            missionStage = 5;

            DestroyCurrentCard();

            AddReward(rewardForCompletingMission);

            spawner.OnExchangeDialogueSequence(
                firstCustomerThanks,
                dialogueDuration,
                true
            );

            return true;
        }

        return false;
    }

    private IEnumerator CompleteFirstExchange()
    {
        spawner.OnExchangeDialogueSequence(
            secondCustomerThanks,
            dialogueDuration,
            false
        );

        yield return new WaitForSeconds(
            secondCustomerThanks.Count * dialogueDuration
        );

        SpawnCard(cardBPrefab, cardBPosition);

        missionStage = 4;

        // B ya puede continuar con su pedido normal.
        spawner.ContinueAfterExchange();
    }

    private void SpawnPendingCard()
    {
        if (missionStage == 1 || missionStage == 2)
            SpawnCard(cardAPrefab, cardAPosition);

        if (missionStage == 4)
            SpawnCard(cardBPrefab, cardBPosition);
    }

    private void SpawnCard(GameObject prefab, Transform position)
    {
        if (currentCard != null)
            return;

        if (prefab == null || position == null)
        {
            Debug.LogWarning("Falta asignar el prefab o la posición de una carta.");
            return;
        }

        currentCard = Instantiate(
            prefab,
            position.position,
            position.rotation
        );

        DragCard dragCard = currentCard.GetComponent<DragCard>();

        if (dragCard != null)
            dragCard.exchangeMissionManager = this;
        else
            Debug.LogWarning("El prefab de la carta necesita DragCard.");
    }

    private void DestroyCurrentCard()
    {
        if (currentCard != null)
        {
            Destroy(currentCard);
            currentCard = null;
        }
    }

    private void AddReward(int amount)
    {
        GameManager gm = GameManager.Instance;

        if (gm == null)
            return;

        gm.totalMoney += amount;
        gm.dailyTips += amount;
    }
}
