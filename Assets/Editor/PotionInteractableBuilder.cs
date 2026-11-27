using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Adiciona o ponto de interação do puzzle da poção na MainScene e
// registra a cena PuzzlePotion no Build Settings.
// Menu: Tools > BACAXI > Adicionar Interagivel da Pocao (MainScene)
public static class PotionInteractableBuilder
{
    private const string MAIN_SCENE_PATH = "Assets/Scenes/MainScene.unity";
    private const string POTION_SCENE_PATH = "Assets/Scenes/PuzzlePotion.unity";
    private const string POTION_ITEM_PREFAB = "Assets/Itens/Prefabs/PotionItem.prefab";

    [MenuItem("Tools/BACAXI/Adicionar Interagivel da Pocao (MainScene)")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.OpenScene(MAIN_SCENE_PATH, OpenSceneMode.Single);

        // Idempotente
        GameObject old = GameObject.Find("InteractPotion");
        if (old != null) Object.DestroyImmediate(old);

        // Posição: ao lado do Computador (ou origem, se não achar)
        Vector3 posicao = Vector3.zero;
        GameObject computador = GameObject.Find("Computador");
        if (computador != null)
        {
            posicao = computador.transform.position + new Vector3(1.2f, 0f, 0f);
        }
        else
        {
            Debug.LogWarning("Objeto 'Computador' não encontrado — interagível criado na origem. Mova-o no Inspector.");
        }

        // Sprite placeholder: reusa o sprite do PotionItem
        Sprite sprite = null;
        GameObject potionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(POTION_ITEM_PREFAB);
        if (potionPrefab != null)
        {
            Image img = potionPrefab.GetComponent<Image>();
            if (img != null) sprite = img.sprite;
        }

        GameObject interact = new GameObject("InteractPotion");
        interact.transform.position = posicao;

        SpriteRenderer sr = interact.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(1f, 1f, 1f, sprite != null ? 1f : 0.5f);

        BoxCollider2D col = interact.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.5f, 1.5f);

        InteractObject io = interact.AddComponent<InteractObject>();
        io.nomeCenaMinigame = "PuzzlePotion";

        // Garante a cena no Build Settings
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == POTION_SCENE_PATH))
        {
            scenes.Add(new EditorBuildSettingsScene(POTION_SCENE_PATH, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("PuzzlePotion adicionada ao Build Settings.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("Interagível da poção criado na MainScene. Ajuste a posição no Inspector se preciso.");
        Selection.activeGameObject = interact;
    }
}
