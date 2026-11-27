using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PotionPuzzleController : MonoBehaviour
{
    [Header("UI")]
    public Image recipeColorImage;
    public TMP_Text recipeNameText;
    public TMP_Text timerText;
    public Image mixImage;
    public GameObject resultPanel;
    public TMP_Text resultTimeText;

    [Header("Recompensa")]
    public string puzzleId = "PuzzlePotion";
    public int rewardItemID = 2; // PotionItem

    // ---- Modelo de mistura RYB (tinta) ----
    // Base: Vermelho, Amarelo, Azul
    // R+Y = Laranja | R+B = Roxo | Y+B = Verde | R+Y+B = Marrom
    private static readonly Color COR_VAZIO = new Color(0.25f, 0.23f, 0.3f);
    private static readonly Color COR_VERMELHO = new Color(0.86f, 0.22f, 0.24f);
    private static readonly Color COR_AMARELO = new Color(0.95f, 0.80f, 0.20f);
    private static readonly Color COR_AZUL = new Color(0.25f, 0.45f, 0.90f);
    private static readonly Color COR_LARANJA = new Color(0.95f, 0.55f, 0.15f);
    private static readonly Color COR_ROXO = new Color(0.60f, 0.30f, 0.75f);
    private static readonly Color COR_VERDE = new Color(0.30f, 0.75f, 0.35f);
    private static readonly Color COR_MARROM = new Color(0.45f, 0.30f, 0.20f);

    private class Recipe
    {
        public string nome;
        public Color cor;
        public int r, y, b;

        public Recipe(string nome, Color cor, int r, int y, int b)
        {
            this.nome = nome; this.cor = cor; this.r = r; this.y = y; this.b = b;
        }
    }

    private List<Recipe> receitas;
    private int receitaAtual = 0;
    private int mixR = 0, mixY = 0, mixB = 0;
    private float elapsed = 0f;
    private bool rodando = false;
    private bool resultadoRegistrado = false;

    void Start()
    {
        receitas = new List<Recipe>
        {
            new Recipe("Tônico Vital",    COR_VERDE,   0, 1, 1),
            new Recipe("Essência Arcana", COR_ROXO,    1, 0, 1),
            new Recipe("Sopro de Âmbar",  COR_LARANJA, 1, 1, 0),
            new Recipe("Elixir Profundo", COR_MARROM,  1, 1, 1),
        };

        resultPanel.SetActive(false);
        CarregarReceita(0);
        rodando = true;
    }

    void Update()
    {
        if (rodando)
        {
            elapsed += Time.deltaTime;
            timerText.text = FormatTime(elapsed);
        }
    }

    // ---- Ações dos botões (ligadas pelo scene builder) ----

    public void PourRed()    { Pour(1, 0, 0); }
    public void PourYellow() { Pour(0, 1, 0); }
    public void PourBlue()   { Pour(0, 0, 1); }

    private void Pour(int r, int y, int b)
    {
        if (!rodando) return;
        mixR += r; mixY += y; mixB += b;
        AtualizarMistura();
    }

    public void ClearMix()
    {
        mixR = mixY = mixB = 0;
        AtualizarMistura();
    }

    public void Serve()
    {
        if (!rodando) return;

        Recipe alvo = receitas[receitaAtual];
        if (mixR == alvo.r && mixY == alvo.y && mixB == alvo.b)
        {
            ProximaReceita();
        }
        else
        {
            // Erro não falha o puzzle — só custa tempo (a métrica do GDD)
            StartCoroutine(FlashErro());
            ClearMix();
        }
    }

    public void BackMainScene()
    {
        string cenaDestino = "MainScene";
        if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.nomeCenaAnterior))
        {
            cenaDestino = GameManager.Instance.nomeCenaAnterior;
        }
        SceneManager.LoadScene(cenaDestino);
    }

    // ---- Internos ----

    private void CarregarReceita(int index)
    {
        receitaAtual = index;
        Recipe r = receitas[index];
        recipeNameText.text = $"Receita {index + 1}/{receitas.Count}: {r.nome}";
        recipeColorImage.color = r.cor;
        ClearMix();
    }

    private void ProximaReceita()
    {
        if (receitaAtual + 1 < receitas.Count)
        {
            CarregarReceita(receitaAtual + 1);
        }
        else
        {
            Finalizar();
        }
    }

    private void Finalizar()
    {
        rodando = false;

        if (!resultadoRegistrado && GameManager.Instance != null)
        {
            // Sempre registra (mesmo rejogando) — o PuzzleRewardManager decide
            // se dá item novo ou só atualiza métricas no sistema de qualidade.
            GameManager.Instance.resultadoPendente = new PuzzleResult
            {
                puzzleId = puzzleId,
                rewardItemID = rewardItemID,
                tempoSegundos = elapsed
            };
            resultadoRegistrado = true;
        }

        resultTimeText.text = $"Tempo: {FormatTime(elapsed)}";
        resultPanel.SetActive(true);
    }

    private void AtualizarMistura()
    {
        mixImage.color = CorDaMistura(mixR, mixY, mixB);
    }

    private static Color CorDaMistura(int r, int y, int b)
    {
        bool temR = r > 0, temY = y > 0, temB = b > 0;

        if (!temR && !temY && !temB) return COR_VAZIO;
        if (temR && temY && temB) return COR_MARROM;
        if (temR && temY) return COR_LARANJA;
        if (temR && temB) return COR_ROXO;
        if (temY && temB) return COR_VERDE;
        if (temR) return COR_VERMELHO;
        if (temY) return COR_AMARELO;
        return COR_AZUL;
    }

    private IEnumerator FlashErro()
    {
        Color original = mixImage.color;
        for (int i = 0; i < 2; i++)
        {
            mixImage.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            mixImage.color = original;
            yield return new WaitForSeconds(0.08f);
        }
    }

    private static string FormatTime(float t)
    {
        int min = Mathf.FloorToInt(t / 60f);
        int seg = Mathf.FloorToInt(t % 60f);
        return $"{min:00}:{seg:00}";
    }
}
