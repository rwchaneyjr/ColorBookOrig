using UnityEngine;
using UnityEngine.UI;

public class ColoringPageCycler : MonoBehaviour
{
    [Header("UI")]
    public Image coloringImage;

    [Header("Pages (drag your 10 sprites here in order)")]
    public Sprite[] pages;

    private int currentPage = 0;

    void Start()
    {
        if (pages == null || pages.Length == 0)
        {
            Debug.LogError("No pages assigned! Drag your sprites into the Pages array.");
            return;
        }

        ShowPage(0);
    }

    void ShowPage(int index)
    {
        currentPage = index;
        coloringImage.sprite = pages[currentPage];

        FindObjectOfType<ColoringSystem>().RebuildTexture();
    }


    public void NextPage()
    {
        if (pages == null || pages.Length == 0) return;

        currentPage++;

        // LOOP
        if (currentPage >= pages.Length)
            currentPage = 0;

        ShowPage(currentPage);
    }

    public void PreviousPage()
    {
        if (pages == null || pages.Length == 0) return;

        currentPage--;

        // LOOP
        if (currentPage < 0)
            currentPage = pages.Length - 1;

        ShowPage(currentPage);
    }
}
