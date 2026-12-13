using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class TeamSlotHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    static Texture2D cursor;
    static TeamSlotHover owner;
    Image portrait;
    TMP_Text caption, hint;
    UnityEngine.UI.Outline glow;
    Button target;
    float progress;
    bool inside;
    public bool Picking { get; private set; }

    public void Bind(ShowUnitDataMenue slot)
    {
        target = GetComponent<Button>();
        portrait = slot.icon;
        caption = slot.race.targetText;
        glow = portrait.gameObject.AddComponent<UnityEngine.UI.Outline>();
        glow.useGraphicAlpha = true;
        glow.effectDistance = new Vector2(2, -2);
        hint = UnitMenuUI.Label(slot.transform, "Change hint", 0, -88, 218, 21);
        Paint(0);
    }

    public void SetPicker(bool open)
    {
        Picking = open;
        ResetHover();
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (Picking || !target.IsInteractable()) return;
        inside = true;
        hint.text = (int)RecursosPersistentes.instancia.myLenguage == 0 ? "Clic para cambiar" : "Click to change";
        if (!cursor) cursor = Hand();
        owner = this;
        Cursor.SetCursor(cursor, new Vector2(9, 2), CursorMode.Auto);
    }

    void Release()
    {
        inside = false;
        if (owner != this) return;
        owner = null;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData e) => Release();
    void OnDisable() => ResetHover();

    void ResetHover()
    {
        Release();
        if (portrait && caption && hint) Paint(0);
    }

    void Update()
    {
        float goal = inside ? 1 : 0;
        if (progress != goal) Paint(Mathf.MoveTowards(progress, goal, Time.unscaledDeltaTime / .15f));
    }

    void Paint(float value)
    {
        progress = value;
        float t = Mathf.SmoothStep(0, 1, value);
        portrait.rectTransform.localScale = Vector3.one * (1 + .055f * t);
        caption.color = Color.Lerp(UnitMenuUI.Ivory, UnitMenuUI.Gold, t);
        hint.alpha = t;
        glow.enabled = t > 0;
        glow.effectColor = new Color(1, .78f, .21f, .85f * t);
    }

    // A small RGBA pointer with a dark outline that also reads over ivory artwork.
    static Texture2D Hand()
    {
        var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        bool Body(int x, int y)
        {
            if (x < 0 || y < 0 || y > 28) return false;
            if (x >= 8 && x <= 11 && y >= 2 && y <= 19) return true;
            if (x >= 13 && x <= 16 && y >= 9 && y <= 17) return true;
            if (x >= 18 && x <= 21 && y >= 11 && y <= 17) return true;
            if (x >= 23 && x <= 25 && y >= 13 && y <= 17) return true;
            if (y < 15) return false;
            int inset = Mathf.Max(0, y - 21) / 2;
            return (x >= 8 + inset && x <= 25 - inset) ||
                   (y <= 25 && x >= y - 13 && x <= y - 9);
        }
        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            bool edge = Body(x-1,y) || Body(x+1,y) || Body(x,y-1) || Body(x,y+1);
            tex.SetPixel(x, 31-y, Body(x,y) ? Color.white : edge ? Color.black : Color.clear);
        }
        tex.Apply();
        return tex;
    }
}
