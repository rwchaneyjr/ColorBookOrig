
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ColoringSystem : MonoBehaviour
{
    [Header("UI")]
    public Image coloringImage;

    [Header("Debug / Prompt Text (TMP)")]
    public TMP_Text promptText; // Drag your TMP Text object here (ex: "ProblemText")

    [Header("Color State")]
    public Color currentColor = Color.red;

    // ✅ This prevents “default color mess-ups”
    private bool hasSelectedColor = false;

    private Texture2D texture;
    private Sprite sprite;
    [Header("Selected Color UI")]
    public Image selectedSwatch;
    public TMP_Text selectedLabel;

    void Start()
    {
        // If you forgot to assign things, show the problem on screen
        if (coloringImage == null)
        {
            ShowPrompt("ERROR: Coloring Image is not assigned");
            return;
        }

        // Prompt user at startup
        ShowPrompt("Choose a color to start!");

        // Build a readable texture copy from the sprite
        sprite = coloringImage.sprite;
        if (sprite == null)
        {
            ShowPrompt("ERROR: No sprite on ColoringImage");
            return;
        }

        Rect r = sprite.textureRect;
        Texture2D src = sprite.texture;

        texture = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);

        // NOTE: Requires Read/Write Enabled on the texture import settings
        Color[] pixels = src.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height);
        texture.SetPixels(pixels);
        texture.Apply();

        coloringImage.sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );
    }

    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        // ✅ If they didn’t pick a color yet, don’t fill
        if (!hasSelectedColor)
        {
            ShowPrompt("Please choose a color first!");
            return;
        }

        if (texture == null)
        {
            ShowPrompt("ERROR: Texture not ready.");
            return;
        }

        // Convert mouse position -> local point inside UI Image
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            coloringImage.rectTransform,
            Input.mousePosition,
            null,
            out localPoint
        );

        Rect rect = coloringImage.rectTransform.rect;

        // Convert local point -> 0..1
        float x01 = (localPoint.x - rect.x) / rect.width;
        float y01 = (localPoint.y - rect.y) / rect.height;

        // Convert 0..1 -> texture pixel
        int texX = Mathf.FloorToInt(x01 * texture.width);
        int texY = Mathf.FloorToInt(y01 * texture.height);

        // If click is outside image bounds, show prompt
        if (texX < 0 || texX >= texture.width || texY < 0 || texY >= texture.height)
        {
            ShowPrompt("Click inside the picture.");
            return;
        }

        // ✅ Clear prompt when things are working
        ClearPrompt();

        // Bucket fill
        Color clickedColor = texture.GetPixel(texX, texY);
        FloodFill(texX, texY, clickedColor, currentColor);
        texture.Apply();
    }

    // -------------------------
    // PROMPT HELPERS (TMP TEXT)
    // -------------------------
    void ShowPrompt(string msg)
    {
        if (promptText != null)
            promptText.text = msg;

        Debug.LogWarning(msg);
    }

    void ClearPrompt()
    {
        if (promptText != null)
            promptText.text = "";
    }

    // -------------------------
    // FLOOD FILL (BUCKET FILL)
    // -------------------------
    void FloodFill(int x, int y, Color targetColor, Color fillColor)
    {
        // If you clicked a pixel already the fill color, do nothing
        if (ColorsAreSimilar(targetColor, fillColor))
            return;

        // Optional: Do not fill black outlines
        if (IsBlack(targetColor))
            return;

        Queue<Vector2Int> q = new Queue<Vector2Int>();
        q.Enqueue(new Vector2Int(x, y));

        while (q.Count > 0)
        {
            Vector2Int p = q.Dequeue();
            int px = p.x;
            int py = p.y;

            if (px < 0 || px >= texture.width || py < 0 || py >= texture.height)
                continue;

            Color cur = texture.GetPixel(px, py);
            if (!ColorsAreSimilar(cur, targetColor))
                continue;

            texture.SetPixel(px, py, fillColor);

            q.Enqueue(new Vector2Int(px + 1, py));
            q.Enqueue(new Vector2Int(px - 1, py));
            q.Enqueue(new Vector2Int(px, py + 1));
            q.Enqueue(new Vector2Int(px, py - 1));
        }
    }

    // WebGL-safe / anti-alias tolerant compare
    bool ColorsAreSimilar(Color a, Color b)
    {
        float tolerance = 0.05f;
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }

    bool IsBlack(Color c)
    {
        return c.r < 0.1f && c.g < 0.1f && c.b < 0.1f;
    }

    // -------------------------
    // 16 BUTTON FUNCTIONS
    // Each one sets the color AND sets the bool = true
    // -------------------------
    // public void Pick01_Black() { SelectColor(Color.black, "Black"); }
    public void Pick02_White() { SelectColor(Color.white, "White"); }
    public void Pick03_Red() { SelectColor(Color.red, "Red"); }
    public void Pick04_Green() { SelectColor(Color.green, "Green"); }
    public void Pick05_Blue() { SelectColor(Color.blue, "Blue"); }
    public void Pick06_Yellow() { SelectColor(Color.yellow, "Yellow"); }
    public void Pick07_Cyan() { SelectColor(Color.cyan, "Cyan"); }
    public void Pick08_Magenta() { SelectColor(Color.magenta, "Magenta"); }

    public void Pick09_Orange() { SelectColor(new Color(1f, 0.55f, 0.15f, 1f), "Orange"); }
    public void Pick10_Brown() { SelectColor(new Color(0.45f, 0.28f, 0.12f, 1f), "Brown"); }
    public void Pick11_Peach() { SelectColor(new Color(1f, 0.78f, 0.68f, 1f), "Peach"); }
    public void Pick12_Lavender() { SelectColor(new Color(0.78f, 0.72f, 0.95f, 1f), "Lavender"); }
    public void Pick13_Mint() { SelectColor(new Color(0.70f, 0.95f, 0.82f, 1f), "Mint"); }
    public void Pick14_Sky() { SelectColor(new Color(0.60f, 0.80f, 1f, 1f), "Sky"); }
    public void Pick15_Gray() { SelectColor(new Color(0.55f, 0.55f, 0.55f, 1f), "Gray"); }
    public void Pick16_DarkNavy() { SelectColor(new Color(0.08f, 0.12f, 0.25f, 1f), "Navy"); }
    // Called whenever a new page is loaded
    public void RebuildTexture()
    {
        Sprite sprite = coloringImage.sprite;

        Rect r = sprite.textureRect;
        Texture2D src = sprite.texture;

        texture = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        texture.SetPixels(src.GetPixels(
            (int)r.x,
            (int)r.y,
            (int)r.width,
            (int)r.height));

        texture.Apply();

        sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        coloringImage.sprite = sprite;
    }

    void SelectColor(Color c, string name)
    {
        currentColor = c;
        hasSelectedColor = true;

        // Update UI cue
        if (selectedSwatch != null)
            selectedSwatch.color = c;

        if (selectedLabel != null)
            selectedLabel.text = "Selected: " + name;

        ClearPrompt(); // remove “choose a color” message
    }

}
