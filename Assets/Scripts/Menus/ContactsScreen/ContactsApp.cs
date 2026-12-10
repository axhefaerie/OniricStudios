using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ContactsApp : MonoBehaviour
{
    public CustomerDatabase database;       // Base de datos de los clientes

    // Pantalla de la lista con los personajes
    public GameObject listScreen;       // referencia a la pantalla
    public RectTransform content;       // Lo que ocupa el contenido
    public GameObject rowPrefab;        // El prefab de cada casilla (1 casilla por personaje)

    // Pantalla de detalles (de cad personaje) 
    public GameObject detailScreen;     // referencia a la pantalla
    // Son referencias de donde iría cada cosa en la pantalla
    public Image detailPhoto;           // Sprite del personaje
    public TextMeshProUGUI detailName;      // Nombre del personaje
    public GameObject detailCrown;          // Icono de si es especial (sale unos brillitos/corona si es especual)
    public TextMeshProUGUI detailAge;      // Edad personaje
    public TextMeshProUGUI detailHeight;        // Altura del personaje
    public TextMeshProUGUI detailDescription;       // Descripción breve del personaje
    public Image detailRecipeImage;                 // Imagen de su receta fav
   // public TextMeshProUGUI detailRecipeName;        // Nombre de receta fav
    public Image detailFlowerImage;                 // Imagen de su flor fav
  //  public TextMeshProUGUI detailFlowerName;        // nombre de su flor fab

    private void OnEnable()
    {
        ShowList();
    }

    // PANTALLA LISTA
    public void ShowList()
    {
        listScreen.SetActive(true);
        detailScreen.SetActive(false);
        RefreshList();
    }

    // Se actualiza la lista con los nuevos contactos
    public void RefreshList()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        if (GameManager.Instance == null) return;

        List<CustomerType> unlocked = new List<CustomerType>();
        foreach (string name in GameManager.Instance.unlockedCustomers)
        {
            CustomerType c = database.FindByName(name);
            if (c != null) unlocked.Add(c);
        }

        // Especiales primero, y dentro de cada grupo por orden de desbloqueo
        unlocked.Sort((a, b) =>
        {
            if (a.isSpecial != b.isSpecial) return a.isSpecial ? -1 : 1;
            return GameManager.Instance.unlockedCustomers.IndexOf(a.customerName)
                 .CompareTo(GameManager.Instance.unlockedCustomers.IndexOf(b.customerName));
        });

        foreach (CustomerType c in unlocked)
        {
            GameObject go = Instantiate(rowPrefab, content);
            go.GetComponent<CustomerRow>().Setup(c, this);
        }
    }

    // PANTALLA DE DETALLES
    public void OpenDetail(CustomerType c)
    {
        // Se desactiva la pantalla de lista y se activa la de detalles
        listScreen.SetActive(false);
        detailScreen.SetActive(true);

        // Datos del personaje (sprite, nombre y si es especial)
        detailPhoto.sprite = c.sprite;
        detailName.text = c.customerName;
        detailCrown.SetActive(c.isSpecial);

        // Datos de texto
        detailAge.text = string.IsNullOrEmpty(c.age) ? "—" : c.age;
        detailHeight.text = string.IsNullOrEmpty(c.height) ? "—" : c.height;
        detailDescription.text = string.IsNullOrEmpty(c.description) ? "" : c.description;

        // Receta favorita
        bool hasRecipe = c.favoriteRecipe != null;
        detailRecipeImage.gameObject.SetActive(hasRecipe);
      //  detailRecipeName.gameObject.SetActive(hasRecipe);
        if (hasRecipe)
        {
            detailRecipeImage.sprite = c.favoriteRecipe.recipeSprite;
            //detailRecipeName.text = c.favoriteRecipe.name;
        }

        // Flor favorita
        bool hasFlower = c.assignedFlower != null;
        detailFlowerImage.gameObject.SetActive(hasFlower);
     //   detailFlowerName.gameObject.SetActive(hasFlower);
        if (hasFlower)
        {
            detailFlowerImage.sprite = c.assignedFlower.sprite;
          //  detailFlowerName.text = c.assignedFlower.name; // o el campo de nombre que tengas
        }
    }

    // Botón atrás de la ficha
    public void BackToList()
    {
        ShowList();
    }

}
