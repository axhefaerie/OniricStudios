using System.Collections.Generic;
using UnityEngine;

// Esta clase permite que se guarde entre escenas el cliente y el plato (para que al cambiar entre preparación y horno sea lo mismo)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("CONDICION VICTORIA")]
    public int minimumMoneyToWin = 0;

    [Header("PROGRESO")]
    public int highestUnlockedDay = 1;

    [Header("CLIENTE ACTUAL")]
    // El cliente actual (se guarda y no se regenera)
    public RecipeComponent requestedRecipe;      // la receta que pide el cliente
    public IngredientComponent requestedFlower; // la flor que pide el cliente
    public string orderText;

    // CLIENTE
    [Header("CLIENTE")]
    public Sprite customerSprite;                // el aspecto del cliente
    public bool hasCustomer = false;             // si hay un cliente esperando
    public CustomerType customerType;
    public string recipeText;
    public int wrongDeliveries = 0;

    [Header("Personajes transformados")]
    public List<CustomerType> transformedCustomers = new List<CustomerType>();

    [Header("TEMPORIZADOR")]
    public float maxTime = 120f;
    public float remainingTime = 120f;
    public bool timerRunning = false;
    public bool customerTimedOut = false;

    [Header("PLATO")]
    public List<IngredientComponent> plateIngredients = new List<IngredientComponent>();
    public RecipeComponent bakedRecipe;          // la receta ya horneada (null si aún no)
    public bool isBaked = false;                 // si el plato ya pasó por el horno
    public Sprite bakedSprite;                 // Guarda el sprite del plato formado en el horno
    public bool isBurnt = false;

    [Header("JARRON")]
    public IngredientComponent vaseFlower;   // la flor que lleva puesta el jarrón

    [Header("CLIENTES NORMALES")]
    public int normalCount = 0;
    public int nextNormalsTarget = 0;

    [Header("DISTRIBUCIÓN DE CLIENTES")]
    public List<CustomerType> normalCustomerBag = new List<CustomerType>();
    public List<CustomerType> specialCustomerBag = new List<CustomerType>();

    public CustomerType lastNormalCustomer;
    public CustomerType lastSpecialCustomer;

    [Header("EASTER EGG PAREJITA")]
    public bool headDelivered = false;
    public bool missionCardAvailable = false;
    public bool characterMissionCompleted = false;

    // BOLSA ALEATORIA:
    // se mezclan todos los clientes disponibles y se van sacando uno a uno.
    // Cuando se han utilizado todos, se vuelve a mezclar la lista.


    [Header("DESBLOQUEO CLIENTES MOVIL")]
    public List<string> unlockedCustomers = new List<string>(); // Lista que guarda los clientes que se van desbloqueando
    private const string UnlockedKey = "unlocked_customers";

    [Header("PANTALLA FINAL")]
    public string gameResult;   // "victory" o "defeat"
    // public int finalStars;
    // public int maxStars;

    [Header("SISTEMA PROPINAS")]
    public int totalMoney = 0;
    public int currentTip = 0;

    [Header("PAGINA LIBRO RECETAS")]
    public int recipeBookPage = 0;   // está primero en 0 sin abrir
    public bool recipeBookWasOpened = false;

    [Header("PAGINA LIBRO PLANTAS")]
    public int plantBookPage = 0;

    [Header("PROGRESION POR DIAS")]
    public int currentDay = 1;
    //public int clientsRequiredPerDay = 5;
    public int clientsServedToday = 0;
    public float dayDuration = 180f; // Duracion de cada dia (en segundos)
    public float remainingDayTime = 180f;
    public bool dayTimerRunning = false;
    public int dailyTips = 0; // Dinero conseguido en cada dia
    public int moneyAtDayStart = 0;         // Guarda el dinero que se tiene al empezar el día
    public bool dayCompleted = false;

    public string dayResultsSceneName = "DayResults";
    public List<DayUnlocks> dayProgression = new List<DayUnlocks>();

    public List<IngredientComponent> unlockedIngredients = new List<IngredientComponent>();
    public List<RecipeComponent> unlockedRecipes = new List<RecipeComponent>();

    public string dayDefeatSceneName = "DefeatScene";

    [Header("MODO INFINITO")]
    public bool infiniteModeUnlocked = false;
    public bool isInfiniteMode = false;

    private Dictionary<CustomerType, int> introDialogueIndexes = new Dictionary<CustomerType, int>();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApplyUnlocksUpToCurrentDay();

        infiniteModeUnlocked = PlayerPrefs.GetInt("InfiniteModeUnlocked", 0) == 1;

        // Carga el progreso guardado
        highestUnlockedDay = PlayerPrefs.GetInt("HighestUnlockedDay", 1);
        LoadCustomers();
    }

    //para que el temporizador funcione aunque se cambie de escena
    private void Update()
    {
        // Timer del cliente
        if (!timerRunning) return;
        if (remainingTime <= 0f) return;

        remainingTime -= Time.deltaTime;

        // Temporizador cliente
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            timerRunning = false;
            customerTimedOut = true;   // el CustomerSpawner lo detecta y echa al cliente
        }

        // Temporizador dia
        if (dayTimerRunning && !dayCompleted)
        {
            remainingDayTime -= Time.deltaTime;

            // Se para el tiempo del día para acabarlo pero no se para el tiempo del cliente (el cliente sigue)
            if (remainingDayTime <= 0f)
            {
                remainingDayTime = 0f;
                customerTimedOut = false;
                dayCompleted = true;
            }
        }
    }

    // Guarda el estado del plato desde el PlateComponent
    public void SavePlate(List<IngredientComponent> ingredients, bool baked, RecipeComponent recipe)
    {
        plateIngredients = new List<IngredientComponent>(ingredients);
        isBaked = baked;
        bakedRecipe = recipe;
        // bakedSprite = finalSprite;
    }

    // Va guardando cuantas frases ha dicho cada personaje
    public string GetNextIntroDialogue(CustomerType customer)
    {
        if (customer == null || customer.enterLines == null)
            return "";

        if (!introDialogueIndexes.ContainsKey(customer))
            introDialogueIndexes[customer] = 0;

        int index = introDialogueIndexes[customer];

        if (index >= customer.enterLines.Count)
            return "";

        string dialogue = customer.enterLines[index];

        introDialogueIndexes[customer]++;

        return dialogue;
    }

    public void UnlockCustomer(string customerName)
    {
        if (unlockedCustomers.Contains(customerName)) return;
        unlockedCustomers.Add(customerName);
        SaveCustomers();
    }

    private void SaveCustomers()
    {
        PlayerPrefs.SetString(UnlockedKey, string.Join("|", unlockedCustomers));
        PlayerPrefs.Save();
    }

    private void LoadCustomers()
    {
        unlockedCustomers.Clear();
        string raw = PlayerPrefs.GetString(UnlockedKey, "");
        if (string.IsNullOrEmpty(raw)) return;

        foreach (string name in raw.Split('|'))
            if (!string.IsNullOrEmpty(name)) unlockedCustomers.Add(name);
    }

    public bool IsSpecialCustomer(CustomerType type)
    {
        // Asume que CustomerType tiene un bool isSpecial
        return type != null && type.isSpecial;
    }

    // Se resetea todo todo del gameaManager
    public void ResetRun()
    {
        // Dia
        currentDay = 1;
        clientsServedToday = 0;
        dailyTips = 0;
        dayCompleted = false;
        dayTimerRunning = false;
        remainingDayTime = dayDuration;
        isInfiniteMode = false;

        ApplyUnlocksUpToCurrentDay();

        // Cliente
        customerType = null;
        customerSprite = null;
        requestedRecipe = null;
        requestedFlower = null;
        recipeText = "";
        orderText = "";
        hasCustomer = false;

        transformedCustomers.Clear();

        // Easter egg parejita
        headDelivered = false;
        missionCardAvailable = false;
        characterMissionCompleted = false;

        // BOLSA ALEATORIA
        normalCustomerBag.Clear();
        specialCustomerBag.Clear();

        lastNormalCustomer = null;
        lastSpecialCustomer = null;

        // Temporizador
        remainingTime = maxTime;
        timerRunning = false;
        customerTimedOut = false;

        // Plato
        plateIngredients.Clear();
        bakedRecipe = null;
        isBaked = false;
        bakedSprite = null;
        isBurnt = false;

        // Jarron
        vaseFlower = null;

        // Contadores
        normalCount = 0;
        nextNormalsTarget = 0;
        //totalStarsEarned = 0;
        //totalStarsPossible = 0;
        //specialCustomersServed = 0;
        //totalSpecialCustomers = 0;

        // Resultado
        gameResult = "";
        // finalStars = 0;
        // maxStars = 0;

        //propinas
        totalMoney = 0;
        currentTip = 0;

        introDialogueIndexes.Clear();

        CardExchangeMissionManager.ResetProgress();
    }

    // Metodos de desbloqueo de dias
    public void ApplyUnlocksUpToCurrentDay()
    {
        if (isInfiniteMode) return;

        unlockedIngredients.Clear();
        unlockedRecipes.Clear();

        foreach (DayUnlocks day in dayProgression)
        {
            if (day == null) continue;

            //if (day.dayNumber == currentDay)
                //clientsRequiredPerDay = day.clientsRequired;

            if (day.dayNumber > currentDay) continue;

            foreach (IngredientComponent ingredient in day.ingredientsToUnlock)
                if (ingredient != null && !unlockedIngredients.Contains(ingredient))
                    unlockedIngredients.Add(ingredient);

            foreach (RecipeComponent recipe in day.recipesToUnlock)
                if (recipe != null && !unlockedRecipes.Contains(recipe))
                    unlockedRecipes.Add(recipe);
        }
    }

    public bool IsIngredientUnlocked(IngredientComponent ingredient)
    {
        return isInfiniteMode || unlockedIngredients.Contains(ingredient);
    }

    public bool IsRecipeUnlocked(RecipeComponent recipe)
    {
        return isInfiniteMode || unlockedRecipes.Contains(recipe);
    }

    public DayUnlocks GetUnlocksForDay(int dayNumber)
    {
        foreach (DayUnlocks day in dayProgression)
        {
            if (day != null && day.dayNumber == dayNumber)
                return day;
        }
        return null;
    }

    // avanzar dia
    public void AdvanceDay()
    {
        UnlockNextDay();

        currentDay++;
        moneyAtDayStart = totalMoney;
        clientsServedToday = 0;
        dailyTips = 0;
        dayCompleted = false;
        dayTimerRunning = false;
        remainingDayTime = dayDuration;
        timerRunning = false;
        customerTimedOut = false;
        recipeBookPage = 0;

        ApplyUnlocksUpToCurrentDay();
    }

    public bool DidPassDay()
    {
        if(isInfiniteMode) return true;

        DayUnlocks day = GetUnlocksForDay(currentDay);
        return day == null || dailyTips >= day.tipsRequired;
    }

    public string GetEndOfDayScene()
    {
        if (IsLastDay()) return DidPassDay() ? "VictoryDefeat" : dayDefeatSceneName;

        return DidPassDay() ? dayResultsSceneName : dayDefeatSceneName;
    }

    public void RetryDay()
    {
        ResetCurrentDay();
    }

    // Ultimo dia
    public int GetLastDayNumber()
    {
        int lastDay = 0;

        foreach (DayUnlocks day in dayProgression)
        {
            if (day != null && day.dayNumber > lastDay)
                lastDay = day.dayNumber;
        }

        return lastDay;
    }

    public bool IsLastDay()
    {
        return !isInfiniteMode && currentDay >= GetLastDayNumber();
    }

    // Temporizador tiempo del dia
    public void StartDayTimer()
    {
        if (dayCompleted || dayTimerRunning) return;
        if (isInfiniteMode && remainingDayTime <= 0f) return;

        if (remainingDayTime <= 0f)
            remainingDayTime = dayDuration;

        dayTimerRunning = true;
    }

    // Modo infinito
    public void StartInfiniteMode()
    {
        isInfiniteMode = true;
        currentDay = GetLastDayNumber() + 1;

        unlockedIngredients.Clear();
        unlockedRecipes.Clear();

        foreach (DayUnlocks day in dayProgression)
        {
            if (day == null) continue;

            foreach (IngredientComponent ingredient in day.ingredientsToUnlock)
            {
                if (ingredient != null && !unlockedIngredients.Contains(ingredient))
                    unlockedIngredients.Add(ingredient);
            }

            foreach (RecipeComponent recipe in day.recipesToUnlock)
            {
                if (recipe != null && !unlockedRecipes.Contains(recipe))
                    unlockedRecipes.Add(recipe);
            }
        }

        remainingDayTime = dayDuration;
        dayCompleted = false;
        dayTimerRunning = false;
        moneyAtDayStart = totalMoney;
    }

    public void UnlockNextDay()
    {
        int nextDay = currentDay + 1;

        if (nextDay > highestUnlockedDay)
        {
            highestUnlockedDay = nextDay;
            PlayerPrefs.SetInt("HighestUnlockedDay", highestUnlockedDay);
            PlayerPrefs.Save();
        }
    }

    public bool IsDayUnlocked(int day)
    {
        return day >= 1 && day <= highestUnlockedDay;
    }

    public void SelectDay(int day)
    {
        if (!IsDayUnlocked(day)) return;

        currentDay = day;
        dayCompleted = false;
        dayTimerRunning = false;
        remainingDayTime = dayDuration;
        timerRunning = false;
        customerTimedOut = false;

        ApplyUnlocksUpToCurrentDay();
        moneyAtDayStart = totalMoney;
    }

    // Este metodo resetea el dia actual si se sale al menú principal
    public void ResetCurrentDay()
    {
        clientsServedToday = 0;
        dailyTips = 0;
        dayCompleted = false;
        dayTimerRunning = false;
        remainingDayTime = dayDuration;

        // Cliente
        customerType = null;
        customerSprite = null;
        requestedRecipe = null;
        requestedFlower = null;
        orderText = "";
        recipeText = "";
        hasCustomer = false;
        wrongDeliveries = 0;

        // BOLSA ALEATORIA
        normalCustomerBag.Clear();
        specialCustomerBag.Clear();

        lastNormalCustomer = null;
        lastSpecialCustomer = null;

        // Propina
        totalMoney = moneyAtDayStart;
        currentTip = 0;

        // Temporizador de cliente
        remainingTime = maxTime;
        timerRunning = false;
        customerTimedOut = false;

        // Plato y jarrón
        plateIngredients.Clear();
        bakedRecipe = null;
        isBaked = false;
        bakedSprite = null;
        isBurnt = false;
        vaseFlower = null;

        // Contadores de clientes
        normalCount = 0;
        nextNormalsTarget = 0;

        recipeBookPage = 0;
        plantBookPage = 0;

        ApplyUnlocksUpToCurrentDay();
    }

    public bool IsCustomerTransformed(CustomerType customer)
    {
        return transformedCustomers.Contains(customer);
    }

    public void TransformCustomer(CustomerType customer)
    {
        if (customer != null && !transformedCustomers.Contains(customer))
            transformedCustomers.Add(customer);
    }
}

