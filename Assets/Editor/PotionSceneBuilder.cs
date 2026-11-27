using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Monta a cena PuzzlePotion inteira a partir do menu:
// Tools > BACAXI > Montar Cena da Pocao
public static class PotionSceneBuilder
{
    private const string SCENE_PATH = "Assets/Scenes/PuzzlePotion.unity";
    private const string FONT_PATH = "Assets/TextMesh Pro/Resources/Fonts & Materials/computer_pixel-7 SDF.asset";

    private static readonly Color COR_BG = new Color(0.08f, 0.07f, 0.12f);
    private static readonly Color COR_PAINEL = new Color(0.15f, 0.13f, 0.20f);
    private static readonly Color COR_TEXTO = new Color(0.92f, 0.90f, 0.95f);

    [MenuItem("Tools/BACAXI/Montar Cena da Pocao")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

        // Limpa build anterior (idempotente)
        GameObject old = GameObject.Find("PotionUI");
        if (old != null) Object.DestroyImmediate(old);
        GameObject oldMgr = GameObject.Find("PotionManager");
        if (oldMgr != null) Object.DestroyImmediate(oldMgr);
        GameObject oldES = GameObject.Find("EventSystem");
        if (oldES != null) Object.DestroyImmediate(oldES);

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_PATH);

        // Câmera: fundo escuro de laboratório
        Camera cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = COR_BG;
        }

        // EventSystem compatível com o Input System
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        inputModule.actionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");

        // Canvas
        GameObject canvasGO = new GameObject("PotionUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 540);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // Controller
        GameObject mgr = new GameObject("PotionManager");
        PotionPuzzleController ctrl = mgr.AddComponent<PotionPuzzleController>();

        // ---- Header: receita + timer ----
        RectTransform header = CriarPainel("Header", canvasGO.transform, COR_PAINEL,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(0, 70), new Vector2(0, -10));

        ctrl.recipeNameText = CriarTexto("RecipeName", header, "Receita 1/4:", font, 22,
            new Vector2(20, 0), new Vector2(400, 50), TextAlignmentOptions.Left);

        ctrl.recipeColorImage = CriarImagem("RecipeColor", header, COR_VAZIO_ESTATICO(),
            new Vector2(430, 0), new Vector2(40, 40));

        ctrl.timerText = CriarTexto("Timer", header, "00:00", font, 26,
            new Vector2(850, 0), new Vector2(90, 50), TextAlignmentOptions.Right);

        // ---- Instrução ----
        CriarTexto("Instruction", canvasGO.transform, "Clique nos frascos para misturar. Sirva quando a cor estiver igual a da receita.",
            font, 16, new Vector2(0, 205), new Vector2(700, 30), TextAlignmentOptions.Center);

        // ---- Recipiente de mistura (centro) ----
        ctrl.mixImage = CriarImagem("MixVessel", canvasGO.transform, COR_VAZIO_ESTATICO(),
            new Vector2(0, 20), new Vector2(200, 200));

        // ---- Frascos base (embaixo) ----
        RectTransform flasks = CriarPainel("Flasks", canvasGO.transform, new Color(0, 0, 0, 0),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(460, 110), new Vector2(0, 120));

        Button btnRed = CriarBotao("FlaskRed", flasks, "Vermelho", new Color(0.86f, 0.22f, 0.24f), font, new Vector2(-150, 0));
        Button btnYellow = CriarBotao("FlaskYellow", flasks, "Amarelo", new Color(0.95f, 0.80f, 0.20f), font, new Vector2(0, 0));
        Button btnBlue = CriarBotao("FlaskBlue", flasks, "Azul", new Color(0.25f, 0.45f, 0.90f), font, new Vector2(150, 0));

        // ---- Ações ----
        RectTransform actions = CriarPainel("Actions", canvasGO.transform, new Color(0, 0, 0, 0),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(340, 60), new Vector2(0, 30));

        Button btnClear = CriarBotao("ClearBtn", actions, "Limpar", new Color(0.45f, 0.42f, 0.50f), font, new Vector2(-85, 0), new Vector2(150, 45));
        Button btnServe = CriarBotao("ServeBtn", actions, "Servir poção", new Color(0.35f, 0.60f, 0.35f), font, new Vector2(85, 0), new Vector2(150, 45));

        // ---- Painel de resultado (escondido) ----
        RectTransform result = CriarPainel("ResultPanel", canvasGO.transform, COR_PAINEL,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(420, 260), Vector2.zero);
        ctrl.resultPanel = result.gameObject;

        CriarTexto("ResultTitle", result, "Poção criada!", font, 30,
            new Vector2(0, 70), new Vector2(380, 45), TextAlignmentOptions.Center);

        ctrl.resultTimeText = CriarTexto("ResultTime", result, "Tempo: 00:00", font, 22,
            new Vector2(0, 15), new Vector2(380, 35), TextAlignmentOptions.Center);

        Button btnCollect = CriarBotao("CollectBtn", result, "Coletar e voltar", new Color(0.35f, 0.60f, 0.35f), font,
            new Vector2(0, -70), new Vector2(220, 50));

        ctrl.resultPanel.SetActive(false);

        // ---- Liga botões ao controller ----
        UnityEventTools.AddVoidPersistentListener(btnRed.onClick, new UnityAction(ctrl.PourRed));
        UnityEventTools.AddVoidPersistentListener(btnYellow.onClick, new UnityAction(ctrl.PourYellow));
        UnityEventTools.AddVoidPersistentListener(btnBlue.onClick, new UnityAction(ctrl.PourBlue));
        UnityEventTools.AddVoidPersistentListener(btnClear.onClick, new UnityAction(ctrl.ClearMix));
        UnityEventTools.AddVoidPersistentListener(btnServe.onClick, new UnityAction(ctrl.Serve));
        UnityEventTools.AddVoidPersistentListener(btnCollect.onClick, new UnityAction(ctrl.BackMainScene));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("Cena da Poção montada com sucesso! Ajuste as cores/layouts no Inspector quando a arte chegar.");
        Selection.activeGameObject = canvasGO;
    }

    // ---- Helpers ----

    private static Color COR_VAZIO_ESTATICO() => new Color(0.25f, 0.23f, 0.30f);

    private static RectTransform CriarPainel(string nome, Transform pai, Color cor,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 tamanho, Vector2 pos)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(pai, false);
        Image img = go.GetComponent<Image>();
        img.color = cor;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.sizeDelta = tamanho;
        rt.anchoredPosition = pos;
        return rt;
    }

    private static Image CriarImagem(string nome, Transform pai, Color cor, Vector2 pos, Vector2 tamanho)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(pai, false);
        Image img = go.GetComponent<Image>();
        img.color = cor;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = tamanho;
        rt.anchoredPosition = pos;
        return img;
    }

    private static TMP_Text CriarTexto(string nome, Transform pai, string texto, TMP_FontAsset font,
        int tamanho, Vector2 pos, Vector2 dim, TextAlignmentOptions alinhamento)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(pai, false);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        if (font != null) tmp.font = font;
        tmp.fontSize = tamanho;
        tmp.color = COR_TEXTO;
        tmp.alignment = alinhamento;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = dim;
        rt.anchoredPosition = pos;
        return tmp;
    }

    private static Button CriarBotao(string nome, Transform pai, string label, Color cor, TMP_FontAsset font,
        Vector2 pos, Vector2? tamanhoCustom = null)
    {
        Vector2 tamanho = tamanhoCustom ?? new Vector2(130, 100);

        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(pai, false);
        Image img = go.GetComponent<Image>();
        img.color = cor;
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = tamanho;
        rt.anchoredPosition = pos;

        TMP_Text txt = CriarTexto("Label", go.transform, label, font, 16, Vector2.zero, tamanho, TextAlignmentOptions.Center);
        txt.raycastTarget = false;

        return btn;
    }
}
