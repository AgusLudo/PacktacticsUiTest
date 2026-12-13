using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class MenuSectionFrame : BaseMeshEffect
{
    const float Corner = 36f;
    const float Border = 2f;
    static readonly Color32 Gold = new Color32(196, 150, 64, 255);
    static readonly Color32 Forest = new Color32(3, 28, 23, 255);

    public static void Apply(RectTransform section)
    {
        section.localScale = Vector3.one;
        section.anchorMin = section.anchorMax = section.pivot = new Vector2(.5f, .5f);
        section.sizeDelta = new Vector2(1100, 720);
        section.anchoredPosition = new Vector2(170, 40);

        // The old background also parents interactive controls on some screens.
        var inner = section.Find("Image (1)");
        if (inner && inner.TryGetComponent<Image>(out var background))
            background.enabled = false;

        var image = section.GetComponent<Image>();
        image.enabled = true;
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        if (!section.GetComponent<MenuSectionFrame>())
            section.gameObject.AddComponent<MenuSectionFrame>();
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive()) return;
        mesh.Clear();
        Rect rect = graphic.rectTransform.rect;
        float cut = Mathf.Min(Corner, Mathf.Min(rect.width, rect.height) * .22f);
        DrawPanel(mesh, rect, cut, Gold);
        rect.xMin += Border;
        rect.xMax -= Border;
        rect.yMin += Border;
        rect.yMax -= Border;
        // Keep the diagonal border as wide as the horizontal edges.
        DrawPanel(mesh, rect, cut - Border * (2f - Mathf.Sqrt(2f)), Forest);
    }

    static void DrawPanel(VertexHelper mesh, Rect rect, float cut, Color32 tint)
    {
        int start = mesh.currentVertCount;
        float left = rect.xMin, right = rect.xMax;
        float top = rect.yMax, bottom = rect.yMin;
        mesh.AddVert(new Vector3(left + cut, top), tint, Vector2.zero);
        mesh.AddVert(new Vector3(right - cut, top), tint, Vector2.zero);
        mesh.AddVert(new Vector3(right, top - cut), tint, Vector2.zero);
        mesh.AddVert(new Vector3(right, bottom + cut), tint, Vector2.zero);
        mesh.AddVert(new Vector3(right - cut, bottom), tint, Vector2.zero);
        mesh.AddVert(new Vector3(left + cut, bottom), tint, Vector2.zero);
        mesh.AddVert(new Vector3(left, bottom + cut), tint, Vector2.zero);
        mesh.AddVert(new Vector3(left, top - cut), tint, Vector2.zero);
        for (int i = 1; i < 7; i++)
            mesh.AddTriangle(start, start + i, start + i + 1);
    }
}
