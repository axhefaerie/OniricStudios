using NUnit.Framework.Internal;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CustomerSpawner : MonoBehaviour
{
    [Header("CLIENTES")]
    public GameObject customerPrefab;       // client
    public Transform spawnPoint;            // punto de spawn del cliente

    // Lista de los clientes posibles
    public List<CustomerType> normalCustomers;     // los normales disponibles
    public List<CustomerType> specialCustomers;    // los especiales disponibles

    [Header("MISIONES")]
    public MissionManager missionManager;
    public CardExchangeMissionManager cardExchangeMissionManager;

    [Header("CONFIGURACION CLIENTES")]
    // Clientes normales min y max para cliente especial
    public int minNormals = 2;    // mínimo de normales antes de un especial
    public int maxNormals = 4;    // máximo

    [Header("TEMPORIZADOR")]
    public Slider timerBar;
    public float maxTime = 120f;        // 2 min

    // Gestión de cliente actual y cambio de cliente
    private GameObject currentCustomer;     // Cliente actual 
    private bool changingCustomer = false;
    private bool spawning = false;      // Guarda si está cambiandose el cliente para uqe no se instancien varios a alvez   

    [Header("CONFIGURACION DIALOGOS")]
    public float spawnDelay = 0.5f;
    public TextMeshProUGUI recipeText; //configurar dialogos y esas cosas(?

    [Header("DIÁLOGOS DE PRESENTACIÓN")]
    public float introDialogueDuration = 2.5f;

    [Header("GESTION DE ERRORES")]
    public int maxWrongDeliveries = 3;   // intentos máximos fallidos
    private int wrongDeliveries = 0;     // fallos acumulados del cliente actual

    // Tiempo de comida
    public float eatingDuration = 2f;       // El tiempo que tarda en comer

    [Header("ANIMACION ENTRADA")]
    public float silhouetteFadeIn = 0.8f;   // silueta de 0 a negro
    public float fadeDuration = 1.2f;   // cuánto tarda en subir la opacidad
    public float bellLeadIn = 0.35f;     // pausa entre la campanita y la animación
    
    private bool spawnAnimating = false;

    [Header("ANIMACION SALIDA")]
    public float exitHoldBefore = 0.1f;      // espera antes de empezar a irse
    public float exitFadeDuration = 0.6f;    // sprite real a negro
    public float exitSilhouetteFadeOut = 0.3f; // negro a transparente
    
    public float nextCustomerDelay = 0.6f;  // espera antes del siguiente

    [Header("SONIDOS CLIENTE")]
    public string happyClientSound = "happyClientSound";
    public string angryClientSound = "angryClientSound";
    public string enterSoundBell = "doorbellSound";      // sonido de entrada
    //public string exitSoundBell = "clientExitSound"; // suena al desaparecer del todo
    

    // Variable de lectura
    public bool IsChangingCustomer => changingCustomer;

    //variables para las propinas(cada cliente tiene una probabilidad de dar propina)
    [Header("PROPINAS")]
    [Range(0f, 1f)]
    public float probabilityNoTip = 0.00f;
    public TipPopup tipPopup;

    private bool missionDialogueActive = false;

    private void Start()
    {
        GameManager.Instance.StartDayTimer();

        if (GameManager.Instance.nextNormalsTarget <= 0) 
        { 
            GameManager.Instance.nextNormalsTarget = Random.Range(minNormals, maxNormals + 1); 
        }

        //GameManager.Instance.totalSpecialCustomers = specialCustomers.Count;    // Se cuenta la cantidad de especiales que hay en el juego

        // Si se tiene ya previamente un cliente se muestra ese, sino se saca uno nuevo
        if (GameManager.Instance != null && GameManager.Instance.hasCustomer) { SpawnSavedCustomer(); }
        else { SpawnCustomer(); }
    }

    // Restaura el cliente que estaba previamente esperando
    // Restaura el cliente que ya estaba esperando al volver a la escena
    private void SpawnSavedCustomer()
    {
        if (currentCustomer != null) { Destroy(currentCustomer); }

        var gm = GameManager.Instance;
        CustomerType type = gm.customerType;
        Vector3 pos = type != null ? type.spawnPosition : spawnPoint.position;

        currentCustomer = Instantiate(customerPrefab, pos, Quaternion.identity);

        var sr = currentCustomer.GetComponent<SpriteRenderer>();

        if (sr != null)
            sr.sprite = GetCustomerSprite(type);

        // Restaurar el tipo de cliente guardado
        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
        randomizer.customerType = gm.customerType;

        // Restaurar la receta pedida SIN generar una nueva
        randomizer.RestoreOrder(gm.requestedRecipe, gm.requestedFlower, gm.orderText);

        // Globo visible otra vez
        if (randomizer.balloon != null) randomizer.balloon.SetActive(true);
        if (recipeText != null)
        {
            recipeText.gameObject.SetActive(true);
            recipeText.text = gm.orderText;
        }

        // Fallos que llevaba acumulados con este cliente
        gm.wrongDeliveries = gm.wrongDeliveries;

        // Temporizador: continúa, no reinicia
        if (gm.remainingTime <= 0f) gm.remainingTime = gm.maxTime;
        gm.timerRunning = true;
        gm.customerTimedOut = false;

        if (timerBar != null)
        {
            timerBar.maxValue = gm.maxTime;
            timerBar.value = gm.remainingTime;
        }

        changingCustomer = false;
        spawning = false;
    }

    // Genera aleatoriamente un cliente
    public void SpawnCustomer()
    {
        if (spawning) return;
        if (spawnAnimating) return;
        spawning = true;

        GameManager.Instance.wrongDeliveries = 0;

        if (currentCustomer != null)
        {
            Destroy(currentCustomer);
            currentCustomer = null;
        }

        CustomerType type = PickCustomerType();
        if (type == null)
        {
            spawning = false;  
            return;
        }

        Vector3 pos = type.spawnPosition;
        currentCustomer = Instantiate(customerPrefab, pos, Quaternion.identity);

        // Se resetea el libro de recetas para que vuelva a aparecer en la primera pagina
        if (GameManager.Instance != null) { GameManager.Instance.recipeBookPage = 0; }
        var book = FindObjectOfType<RecipeBook>();
        if (book != null) book.ResetBook();

        // Sprite desde el CustomerType
        Sprite initialSprite = GetCustomerSprite(type);

        var sr = currentCustomer.GetComponent<SpriteRenderer>();
        sr.sprite = initialSprite;
        sr.color = new Color(0f, 0f, 0f, 0f);
        sr.enabled = false;

        // Asignar el tipo ANTES de generar la receta
        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
        randomizer.customerType = type;

        // Se oculta el globo
        if (randomizer.balloon != null) { randomizer.balloon.SetActive(false); }
        if (recipeText != null) { recipeText.gameObject.SetActive(false); }

        randomizer.GenerateRandomRecipe();

        // Guardar estado para el cambio de escena
        GameManager.Instance.customerType = type;
        GameManager.Instance.customerSprite = initialSprite;
        GameManager.Instance.requestedRecipe = randomizer.requestedRecipe;
        GameManager.Instance.requestedFlower = randomizer.requestedFlower;
        GameManager.Instance.orderText = randomizer.orderText;
        GameManager.Instance.recipeText = randomizer.orderText;
        GameManager.Instance.hasCustomer = true;

        // Reiniciar temporizador, lo gestiona el gamemanager para que sobreviva al cambio de escena
        GameManager.Instance.remainingTime = GameManager.Instance.maxTime;
        GameManager.Instance.timerRunning = true;
        GameManager.Instance.customerTimedOut = false;

        changingCustomer = false;
        spawning = false;

        StartCoroutine(SpawnAnimation(currentCustomer, sr, initialSprite));
    }

    // Decide si toca normal o especial (2-4 normales → 1 especial)
    private CustomerType PickCustomerType()
    {
        // Ver que clientes estan disponibles (cuales pueden pedir recetas desbloqueadas)
        List<CustomerType> availableNormals = new List<CustomerType>();
        List<CustomerType> availableSpecials = new List<CustomerType>();

        var gm = GameManager.Instance;

        if (missionManager == null)
            missionManager = FindObjectOfType<MissionManager>();

        foreach (CustomerType customer in normalCustomers)
        {
            if (missionManager != null)
            {
                // La pareja no puede aparecer hasta completar la misión
                if (!gm.characterMissionCompleted &&
                    customer == missionManager.joinedMissionCustomer)
                    continue;

                // Los dos personajes individuales desaparecen al completar la misión
                if (gm.characterMissionCompleted &&
                    (customer == missionManager.firstMissionCustomer ||
                     customer == missionManager.secondMissionCustomer))
                    continue;
            }

            if (HasUnlockedPreference(customer))
                availableNormals.Add(customer);

            //if (HasUnlockedPreference(customer))
            //  availableNormals.Add(customer);
        }

        if (gm.characterMissionCompleted && missionManager != null &&
            missionManager.joinedMissionCustomer != null &&
            !availableNormals.Contains(missionManager.joinedMissionCustomer) &&
            HasUnlockedPreference(missionManager.joinedMissionCustomer))
        {
            availableNormals.Add(missionManager.joinedMissionCustomer);
        }

        foreach (CustomerType customer in specialCustomers)
        {
            if (gm.characterMissionCompleted && missionManager != null &&
            (customer == missionManager.firstMissionCustomer ||
             customer == missionManager.secondMissionCustomer))
                continue;

            if (HasUnlockedPreference(customer))
                availableSpecials.Add(customer);
        }

        bool canNormal = availableNormals.Count > 0; //specialCustomers != null && specialCustomers.Count > 0;
        bool canSpecial = availableSpecials.Count > 0;  //normalCustomers != null && normalCustomers.Count > 0;

        if (!canNormal && !canSpecial) 
            return null;

        if (!canNormal)
            return GetNextCustomer(availableSpecials, gm.specialCustomerBag, ref gm.lastSpecialCustomer);

        if (!canSpecial)
            return GetNextCustomer(availableNormals, gm.normalCustomerBag, ref gm.lastNormalCustomer);

        //if (gm == null)
          //  return normalCustomers[Random.Range(0, normalCustomers.Count)];

        if (gm.normalCount >= gm.nextNormalsTarget)
        {
            gm.normalCount = 0;
            gm.nextNormalsTarget = Random.Range(minNormals, maxNormals + 1);

            return GetNextCustomer(availableSpecials, gm.specialCustomerBag, ref gm.lastSpecialCustomer);
            //return availableSpecials[Random.Range(0, availableSpecials.Count)]; //return specialCustomers[Random.Range(0, specialCustomers.Count)];
        }

        gm.normalCount++;

        return GetNextCustomer(availableNormals, gm.normalCustomerBag, ref gm.lastNormalCustomer);
        //return availableNormals[Random.Range(0, availableNormals.Count)]; // return normalCustomers[Random.Range(0, normalCustomers.Count)];
    }

    // METODO que se encarga de sacar clientes de la bolsa
    private CustomerType GetNextCustomer(List<CustomerType> available, List<CustomerType> bag, ref CustomerType lastCustomer)
    {
        // Eliminar clientes que ya no esten disponibles
        bag.RemoveAll(customer => !available.Contains(customer));

        // Si la bolsa esta vacía, introducir todos los disponibles
        if (bag.Count == 0)
        {
            bag.AddRange(available);

            // Mezclar la bolsa
            for (int i = 0; i < bag.Count; i++)
            {
                int randomIndex = Random.Range(i, bag.Count);

                CustomerType temp = bag[i];
                bag[i] = bag[randomIndex];
                bag[randomIndex] = temp;
            }

            // Evitar que el primero sea el mismo que el último anterior
            if (bag.Count > 1 && bag[0] == lastCustomer)
            {
                int randomIndex = Random.Range(1, bag.Count);

                CustomerType temp = bag[0];
                bag[0] = bag[randomIndex];
                bag[randomIndex] = temp;
            }
        }

        CustomerType selected = bag[0];
        bag.RemoveAt(0);

        lastCustomer = selected;

        return selected;
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        if (timerBar != null)
        {
            timerBar.maxValue = GameManager.Instance.maxTime;
            timerBar.value = GameManager.Instance.remainingTime;
        }
        if (GameManager.Instance.customerTimedOut && !changingCustomer)
        {
            GameManager.Instance.customerTimedOut = false;
            OnCustomerTimeOut();
        }

        // Si mientras se va un cliente y entra otro se termina el día, se pasa igalmente al siguiente (no se queda colgado por si acaso)
        if (GameManager.Instance.dayCompleted && !changingCustomer && currentCustomer == null)
        {
            GoToEndOfDayScene();
            return;
        }
    }

    //
    public void OnMissionInteraction(string dialogue)
    {
        if (changingCustomer || currentCustomer == null)
            return;

        changingCustomer = true;

        GameManager.Instance.timerRunning = false;
        GameManager.Instance.hasCustomer = false;

        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();

        if (randomizer != null)
        {
            randomizer.CancelRestore();

            if (randomizer.balloon != null)
                randomizer.balloon.SetActive(true);

            if (randomizer.recipeText != null)
            {
                randomizer.recipeText.gameObject.SetActive(true);
                randomizer.recipeText.text = dialogue;
            }
        }

        if (recipeText != null)
        {
            recipeText.gameObject.SetActive(true);
            recipeText.text = dialogue;
        }

        StartCoroutine(CustomerLeavesAfterDelay());
    }

    // Secuencia de dialogos
    public void OnMissionDialogueSequence(List<string> dialogues, float duration)
    {
        if (changingCustomer || currentCustomer == null)
            return;

        missionDialogueActive = true;
        changingCustomer = true;

        GameManager.Instance.timerRunning = false;
        GameManager.Instance.hasCustomer = false;

        GameObject customer = currentCustomer;
        var randomizer = customer.GetComponent<RecipeRandomizer>();

        if (randomizer != null)
        {
            randomizer.CancelRestore();

            if (randomizer.balloon != null)
                randomizer.balloon.SetActive(true);
        }

        StartCoroutine(ShowMissionDialogues(customer, randomizer, dialogues, duration));
    }

    private IEnumerator ShowMissionDialogues(GameObject customer,RecipeRandomizer randomizer,List<string> dialogues, float duration)
    {
        foreach (string dialogue in dialogues)
        {
            if (customer == null)
                yield break;

            if (randomizer != null && randomizer.recipeText != null)
                randomizer.recipeText.text = dialogue;

            if (recipeText != null)
            {
                recipeText.gameObject.SetActive(true);
                recipeText.text = dialogue;
            }

            yield return new WaitForSeconds(duration);
        }

        if (customer == null)
            yield break;

        SpriteRenderer sr = customer.GetComponent<SpriteRenderer>();
        yield return StartCoroutine(DespawnAnimation(customer, sr));
    }

    public bool OnExchangeDialogueSequence(List<string> dialogues, float duration, bool continueOrderAfter)
    {
        if (changingCustomer || currentCustomer == null)
            return false;

        missionDialogueActive = true;
        changingCustomer = true;

        GameManager.Instance.timerRunning = false;

        GameObject customer = currentCustomer;
        RecipeRandomizer randomizer = customer.GetComponent<RecipeRandomizer>();

        if (randomizer != null)
        {
            randomizer.CancelRestore();

            if (randomizer.balloon != null)
                randomizer.balloon.SetActive(true);
        }

        StartCoroutine(ShowExchangeDialogues(customer, randomizer, dialogues, duration, continueOrderAfter));

        return true;
    }

    private IEnumerator ShowExchangeDialogues(GameObject customer,RecipeRandomizer randomizer,List<string> dialogues,float duration,bool continueOrderAfter)
    {
        foreach (string dialogue in dialogues)
        {
            if (customer == null)
                yield break;

            if (randomizer != null && randomizer.recipeText != null)
                randomizer.recipeText.text = dialogue;

            if (recipeText != null)
            {
                recipeText.gameObject.SetActive(true);
                recipeText.text = dialogue;
            }

            yield return new WaitForSeconds(duration);
        }

        if (continueOrderAfter)
            ContinueAfterExchange();
    }

    public void ContinueAfterExchange()
    {
        if (currentCustomer == null)
            return;

        missionDialogueActive = false;
        changingCustomer = false;

        GameManager.Instance.hasCustomer = true;
        GameManager.Instance.timerRunning = true;

        RecipeRandomizer randomizer = currentCustomer.GetComponent<RecipeRandomizer>();

        if (randomizer != null)
        {
            randomizer.DisplayOrder();

            if (randomizer.balloon != null)
                randomizer.balloon.SetActive(true);
        }

        if (recipeText != null)
        {
            recipeText.gameObject.SetActive(true);

            if (randomizer != null)
                recipeText.text = randomizer.orderText;
        }
    }

    // Se llama cuando el cliente recibe su pedido
    public void OnCustomerServed()
    {
        if (changingCustomer) return;
        // Se atribuye puntuación al cliente segun los intentos del jugador
        //AwardStars();

        GiveTip();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(happyClientSound);
        }

        //MarkCustomerHandled();

        // Cada pedido correcto suma un cliente -> cuando se alcanza el objetivo, la jornada termina
        GameManager.Instance.clientsServedToday++;

        /*
        if (GameManager.Instance.clientsServedToday >= GameManager.Instance.clientsRequiredPerDay)
        {
            GameManager.Instance.dayCompleted = true;
            GameManager.Instance.timerRunning = false;
        }
        */

        // Se para el tiempo
        GameManager.Instance.timerRunning = false;

        // Se marca que se está cambiadndo el cliente
        changingCustomer = true;

        // Liberar el cliente guardado
        GameManager.Instance.hasCustomer = false;

        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
        GameManager.Instance.UnlockCustomer(randomizer.customerType.customerName);

        RecipeComponent delivered = GameManager.Instance.bakedRecipe; // o el que uses para saber qué se entregó
        RecipeReaction reaction = randomizer.customerType.GetReactionFor(delivered);

        StartCoroutine(ChangeCustomerAfterDelay(randomizer, reaction));
    }

    // Se llama cuando se entrega mal un pedido (si se llama 3 veces con elmismo cliente, se va)
    public void OnCustomerWrongDelivery()
    {
        if (changingCustomer) return;
        if (currentCustomer == null) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(angryClientSound);
        }

        /*
        CustomerType type = currentCustomer.GetComponent<RecipeRandomizer>().customerType;

        // Comprobar si la receta entregada enfada al cliente
        if (type.recipesThatAnger != null &&
            type.recipesThatAnger.Contains(deliveredRecipe))
        {
            OnCustomerAngeredByRecipe();
            return;
        }
*/

        // Si no le enfada, se aplica el sistema normal de fallos
        GameManager.Instance.wrongDeliveries++;

        if (GameManager.Instance.wrongDeliveries >= maxWrongDeliveries)
        {
            // Se acabaron los intentos: el cliente se va
            OnCustomerWrongTooMany();   
        }
        else 
        {
            var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
            var clientComp = currentCustomer.GetComponent<ClientComponent>();

            if (clientComp != null)
            {
                clientComp.ShowAngry();
                StartCoroutine(RestoreAngryAfterDelay(clientComp, 1.5f));
            }
            if (randomizer != null) { randomizer.OnWrongPlate(); }
            // si no llega a 3, no pasa nada: el cliente sigue esperando
        }
    }

    // Metodo que hace que se marche si le das la receta prohibida
    public void OnCustomerAngeredByRecipe()
    {
        if (changingCustomer || currentCustomer == null) return;

        changingCustomer = true;
        GameManager.Instance.timerRunning = false;
        GameManager.Instance.hasCustomer = false;

        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
        var clientComp = currentCustomer.GetComponent<ClientComponent>();

        if (clientComp != null)
            clientComp.ShowAngry();

        if (randomizer != null)
            randomizer.ShowAngryRecipe();

        StartCoroutine(CustomerLeavesAfterDelay());
    }

    // Se llama cuando el jugador se equivoca 3 veces con elmismo cliente
    private void OnCustomerWrongTooMany()
    {
        if (changingCustomer) return;
        changingCustomer = true;

        // Se resta 1 a la puntuación
        //GameManager.Instance.totalStarsEarned -= 1;
        // Se suma 3 a la puntuación global (la máxima posible de la partida)
        //GameManager.Instance.totalStarsPossible += 3;

        CustomerType type = currentCustomer.GetComponent<RecipeRandomizer>().customerType;

        if (type.stealsAllMoney)
        {
            int stolen = Mathf.Min(Random.Range(type.minSteal, type.maxSteal + 1), GameManager.Instance.dailyTips);
            if (stolen > 0)
            {
                Debug.Log(type.customerName + " te ha robado toda la propina! " + GameManager.Instance.totalMoney + " pabo");
                tipPopup.MostrarPropinaPerdida(stolen);
                GameManager.Instance.dailyTips -= stolen; // Te quita las propinas que llevabas
                GameManager.Instance.totalMoney -= stolen; ; // No te da propina obv
            }
            GameManager.Instance.currentTip = 0;    // Si la propina ya era 0 o menor que el numero de robo de propina, se queda en 0 para no ser negativo
        }


        //MarkCustomerHandled();  // Se marca como atendido

        var randomizer = currentCustomer.GetComponent<RecipeRandomizer>();
        var clientComp = currentCustomer.GetComponent<ClientComponent>();
        if (clientComp != null) 
        { 
            clientComp.ShowAngry(); 
        }

        if (randomizer != null)
        {
            randomizer.ShowWrongTooMany();   // frase de despedida en el bocadillo del cliente
        }

        GameManager.Instance.hasCustomer = false;
        StartCoroutine(CustomerLeavesAfterDelay());
    }

    // Se llama cuando se agota el tiempo
    private void OnCustomerTimeOut()
    {
        if (changingCustomer) return;
        // Se pone que se está cambiando el cliente
        changingCustomer = true;

        // Se resta 1 a la puntuacón del jugador
        //GameManager.Instance.totalStarsEarned -= 1;
        // Se suma 3 a la puntuación máxima de la partida
        //GameManager.Instance.totalStarsPossible += 3;
        //MarkCustomerHandled();  // se cmarca como ateniddo

        var clientComp = currentCustomer != null ? currentCustomer.GetComponent<ClientComponent>() : null;
        if (clientComp != null) { clientComp.ShowAngry(); }
        
        if (recipeText != null) { recipeText.text = "Que tardón... Me piro"; }

        // Liberar el cliente guardado
        GameManager.Instance.hasCustomer = false;

        StartCoroutine(CustomerLeavesAfterDelay());
        GameManager.Instance.timerRunning = false;
    }

    //metodo para calcular las propinas
    private void GiveTip()
    {
        CustomerType type = currentCustomer.GetComponent<RecipeRandomizer>().customerType;

        // Comprobar si el cliente no quiere dejar propina
        if (Random.value < type.probabilityNoTip)
        {
            GameManager.Instance.currentTip = 0;
            Debug.Log(type.customerName + " no deja propina.");
            return;
        }

        int wrong = GameManager.Instance.wrongDeliveries;
        int tip;

        if (type.givesFixedTip) {
            tip = type.fixedTip;
        }
        else
        {
            if (wrong == 0) tip = Random.Range(7, 11);
            else if (wrong == 1) tip = Random.Range(4, 8);
            else if (wrong == 2) tip = Random.Range(1, 5);
            else tip = 0;
        }
        
        // Mostrar el texto de la propina
        if (tip > 0 && tipPopup != null)
        {
            tipPopup.MostrarPropina(tip);
        }

        GameManager.Instance.currentTip = tip;
        GameManager.Instance.totalMoney += tip;
        GameManager.Instance.dailyTips += tip;

        Debug.Log("CLIENTE: " + type.customerName);
        Debug.Log("PROPINA: " + tip + " €");
        Debug.Log("DINERO TOTAL: " + GameManager.Instance.totalMoney + " €");
    }

    // Comprueba elfinal del dia
    private void GoToEndOfDayScene()
    {
        GameManager gm = GameManager.Instance;
        gm.timerRunning = false;
        gm.dayTimerRunning = false;

        if (gm.IsLastDay() && gm.DidPassDay())
        {
            EndGame();   // tu EndGame actual, que ya decide victoria/derrota final
            return;
        }

        SceneManager.LoadScene(gm.GetEndOfDayScene());
    }

    // Este metodo termina el juego y cambia la escena para mostrar los resultados
    public void EndGame()
    {
        GameManager gm = GameManager.Instance;

        gm.timerRunning = false;
        gm.dayTimerRunning = false;

        bool victory = gm.totalMoney >= gm.minimumMoneyToWin;

        // Guardar resultado para la pantalla final
        gm.gameResult = victory ? "victory" : "defeat";
        //GameManager.Instance.finalStars = GameManager.Instance.totalStarsEarned;
        //GameManager.Instance.maxStars = GameManager.Instance.totalStarsPossible;

        if (victory) // SI GANAS -> SE DESBLOQUEA MODO INFINITO
        {
            gm.infiniteModeUnlocked = true;
            PlayerPrefs.SetInt("InfiniteModeUnlocked", 1);
            PlayerPrefs.Save();
        }

        // Cargar la escena de resultados
        SceneManager.LoadScene("VictoryDefeat");
    }

    // Se espera 2 segundos antes de irse
    private IEnumerator CustomerLeavesAfterDelay()
    {
        GameObject customer = currentCustomer;
        if (customer == null) yield break;
        var sr = customer.GetComponent<SpriteRenderer>();

        yield return new WaitForSeconds(2f);
        if (customer == null) yield break;
        yield return StartCoroutine(DespawnAnimation(customer, sr));
    }

    // Se cambia al sprite normal despues de un poco
    private IEnumerator RestoreAngryAfterDelay(ClientComponent clientComp, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (clientComp != null) { clientComp.RestoreNormalSprite(); }
    }

    // Al cambiar de cliente se espera un poco
    private IEnumerator ChangeCustomerAfterDelay(RecipeRandomizer randomizer, RecipeReaction reaction)
    {
        GameObject customer = currentCustomer;
        var clientComp = currentCustomer.GetComponent<ClientComponent>();

        // Ocultar el bocadillo mientras come
        if (randomizer != null && randomizer.balloon != null) { randomizer.balloon.SetActive(false); }
        // Se pone el sprite de comer
        if (clientComp != null) { clientComp.SetEating(true); }

        // Esperar 2 segundos  mientras come
        yield return new WaitForSeconds(eatingDuration);

        // Se pone de nuevo el sprite normal
        if (clientComp != null) 
        { 
            if (reaction != null && reaction.happySprite != null)
            {
                clientComp.ShowReaction(reaction);
            }
            else { 
                clientComp.ShowHappy(); 
            }
        }

        // Mostrarlo otra vez con el diálogo de acierto
        if (randomizer != null)
        {
            if (randomizer.balloon != null)
            { 
                randomizer.balloon.SetActive(true); 
            }
            randomizer.ShowCorrectOrder();
        }


        // Esperar otros dos segundo para queaparezca el siguiente
        yield return new WaitForSeconds(2f);

        var sr = customer.GetComponent<SpriteRenderer>();
        yield return StartCoroutine(DespawnAnimation(customer, sr));
    }

    // Metidi qye ejecuta la animacion de entrada de los personajkes
    private IEnumerator SpawnAnimation(GameObject customer, SpriteRenderer sr, Sprite finalSprite)
    {
        if (sr == null) yield break;

        spawnAnimating = true;
        sr.enabled = true;                 // ahora sí se puede dibujar
        sr.sprite = finalSprite;
        sr.color = new Color(0f, 0f, 0f, 0f);

        var randomizer = customer.GetComponent<RecipeRandomizer>();
        var blink = customer.GetComponent<ClientBlink>();

        // Estado inicial forzado en el mismo frame
        sr.sprite = finalSprite;
        sr.color = new Color(0f, 0f, 0f, 0f);

        // El globo fuera desde el primer frame
        if (randomizer != null && randomizer.balloon != null) { randomizer.balloon.SetActive(false); }
        if (recipeText != null) { recipeText.gameObject.SetActive(false); }
        if (blink != null) blink.SetPaused(true);

        // Campanita
        if (AudioManager.Instance != null && !string.IsNullOrEmpty(enterSoundBell)) { AudioManager.Instance.PlaySfx(enterSoundBell); }

        yield return null;

        // Primero aparece la silueta negra
        sr.sprite = finalSprite;
        sr.color = new Color(0f, 0f, 0f, 0f);

        float t = 0f;
        while (t < silhouetteFadeIn)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / silhouetteFadeIn);
            sr.color = new Color(0f, 0f, 0f, p);   // negro, pero cada vez más opaco
            KeepBalloonHidden(randomizer);
            yield return null;
        }
        sr.color = Color.black;   // silueta negra completa

        // Pausa
        float wait = 0f;
        while (wait < bellLeadIn)
        {
            wait += Time.deltaTime;
            KeepBalloonHidden(randomizer);
            yield return null;
        }

        // Segundo la silueta se va desvaneciendo mientras el sprite real sube
        t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / fadeDuration);
            sr.color = Color.Lerp(Color.black, Color.white, p);
            KeepBalloonHidden(randomizer);
            yield return null;
        }

        // Tercero aparece el sprite normal
        sr.color = Color.white;
        sr.sprite = finalSprite;

        // Reactivar parpadeo y globo
        spawnAnimating = false;
        if (blink != null)
        { 
            blink.SetPaused(false); 
            blink.ForceOpen(); 
        }

        // Diálogo de presentación
        string introDialogue = "";

        if (GameManager.Instance != null && randomizer != null)
        {
            introDialogue = GameManager.Instance.GetNextIntroDialogue(randomizer.customerType);
        }

        if (!string.IsNullOrEmpty(introDialogue))
        {
            if (randomizer != null && randomizer.balloon != null)
            {
                randomizer.balloon.SetActive(true);
            }

            if (randomizer != null && randomizer.recipeText != null)
            {
                randomizer.recipeText.gameObject.SetActive(true);
                randomizer.recipeText.text = introDialogue;
            }

            if (recipeText != null)
            {
                recipeText.gameObject.SetActive(true);
                recipeText.text = introDialogue;
            }

            yield return new WaitForSeconds(introDialogueDuration);
        }
            if (customer == null)
                yield break;

            if (missionDialogueActive || changingCustomer)
                yield break;

        // Comprobar si comienza la misión de intercambio
        if (cardExchangeMissionManager != null && randomizer != null)
        {
            if (cardExchangeMissionManager.OnCustomerSpawned(randomizer.customerType))
                yield break;
        }

        // Si no comienza ninguna misión, mostrar el pedido normal
        if (randomizer != null)
        {
            randomizer.DisplayOrder();

            if (randomizer.balloon != null)
                randomizer.balloon.SetActive(true);
        }

        if (recipeText != null)
            {
                recipeText.gameObject.SetActive(true);

                if (randomizer != null)
                    recipeText.text = randomizer.orderText;
            }
        
    }

    // Método que ejecuta la animación de salida de los personajes
    private IEnumerator DespawnAnimation(GameObject customer, SpriteRenderer sr)
    {
        if (sr == null) yield break;

        var randomizer = customer.GetComponent<RecipeRandomizer>();
        var blink = customer.GetComponent<ClientBlink>();

        // Congelar parpadeo y ocultar globo durante toda la salida
        if (blink != null) { blink.SetPaused(true); }
        spawnAnimating = true;

        // Pausa antes de empezar a irse
        float wait = 0f;
        while (wait < exitHoldBefore)
        {
            wait += Time.deltaTime;
            KeepBalloonHidden(randomizer);
            yield return null;
        }

        Sprite finalSprite = sr.sprite;

        // sprite real a negro
        float t = 0f;
        while (t < exitFadeDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / exitFadeDuration);
            sr.color = Color.Lerp(Color.white, Color.black, p);
            KeepBalloonHidden(randomizer);
            yield return null;
        }
        sr.color = Color.black;

        // negro a transparente
        t = 0f;
        while (t < exitSilhouetteFadeOut)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / exitSilhouetteFadeOut);
            sr.color = new Color(0f, 0f, 0f, 1f - p);
            KeepBalloonHidden(randomizer);
            yield return null;
        }
        sr.color = new Color(0f, 0f, 0f, 0f);

        // Campanita 2 al desaparecer del todo
        //if (AudioManager.Instance != null && !string.IsNullOrEmpty(exitSoundBell)) { AudioManager.Instance.PlaySfx(exitSoundBell); }

        spawnAnimating = false;
        if (currentCustomer == customer) { currentCustomer = null; }
        Destroy(customer);

        // Espera aleatoria de 1 a 2 segundos y entra el siguiente
        yield return new WaitForSeconds(nextCustomerDelay);

        //CheckEndGame();
        if (GameManager.Instance == null) { yield break; }

        if (GameManager.Instance.dayCompleted) // Si ha terminado el tiempo del dia
        {
            GoToEndOfDayScene();
            yield break;
        }

        //CheckEndGame();

        missionDialogueActive = false;

        changingCustomer = false;
        SpawnCustomer();

        /*
        if (GameManager.Instance.specialCustomersServed < GameManager.Instance.totalSpecialCustomers)
        {
            changingCustomer = false;
            SpawnCustomer();
        } 
        */
    }

    // Metodo que deja oculto el globo de texto mientras se ejecutan las corrutinas de animación de entrada y salida
    private void KeepBalloonHidden(RecipeRandomizer randomizer)
    {
        if (randomizer != null && randomizer.balloon != null && randomizer.balloon.activeSelf) { randomizer.balloon.SetActive(false); }
        if (recipeText != null && recipeText.gameObject.activeSelf) { recipeText.gameObject.SetActive(false); }
    }

    // Metodo que comprueba si el cliente tiene al menos una preferencia cuya receta esté desbloqueada
    private bool HasUnlockedPreference(CustomerType customer)
    {
        if (customer == null || customer.preferences == null)
            return false;

        foreach (Preference preference in customer.preferences)
        {
            if (preference.preferenceRecipe != null &&
                GameManager.Instance.IsRecipeUnlocked(preference.preferenceRecipe))
            {
                return true;
            }
        }

        return false;
    }

    private Sprite GetCustomerSprite(CustomerType type)
    {
        if (type == null)
            return null;

        GameManager gm = GameManager.Instance;

        if (gm != null && gm.IsCustomerTransformed(type) && type.reactionSprite != null)
            return type.reactionSprite;

        return type.sprite;
    }

    
}
