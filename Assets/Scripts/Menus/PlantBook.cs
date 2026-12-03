using UnityEngine;

public class PlantBook : MonoBehaviour
{
    public Animator bookAnimator; // Animator del libro
    private int currentPage = 0;

    public void NextPage()
    {
        currentPage++;
        bookAnimator.SetTrigger("NextPage");
    }

    public void PreviousPage()
    {
        if (currentPage <= 0) return;

        currentPage--;
        bookAnimator.SetTrigger("PreviousPage");
    }
}
