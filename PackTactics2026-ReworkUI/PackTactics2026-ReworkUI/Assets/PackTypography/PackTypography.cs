using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PackTypography
{
    private static Font family;
    private static TMP_FontAsset atlas;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        family = Resources.Load<Font>("LiberationSerif-Regular");
        if (!family) return;
        atlas = TMP_FontAsset.CreateFontAsset(family);
        atlas.name = "Liberation Serif UI";
        SceneManager.sceneLoaded -= ApplyScene;
        SceneManager.sceneLoaded += ApplyScene;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(ApplyChanged);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(ApplyChanged);
    }

    private static void ApplyScene(Scene scene, LoadSceneMode mode)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var label in root.GetComponentsInChildren<TMP_Text>(true)) ApplyChanged(label);
            foreach (var label in root.GetComponentsInChildren<Text>(true)) label.font = family;
        }
    }

    private static void ApplyChanged(Object obj)
    {
        if (obj is TMP_Text label) ApplyFont(label);
    }

    public static void ApplyFont(TMP_Text label)
    {
        if (atlas && label.font != atlas)
            label.font = atlas;
    }
}
