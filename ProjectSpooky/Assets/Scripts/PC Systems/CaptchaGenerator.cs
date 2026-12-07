using UnityEngine;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine.UI;
using System.CodeDom.Compiler;
public class CaptchaGenerator:MonoBehaviour
{
    [Header("Source")]
    [SerializeField] TextAsset wordList;
    [SerializeField] TMP_Text stageText;
    [SerializeField] Camera captchaCamera;

    [Header("Output")]
    [SerializeField] RawImage display;
    [SerializeField] Vector2Int resolution = new Vector2Int(512, 192);

    [Header("Per Character Jitter")]
    [SerializeField] float maxRotation = 18f;
    [SerializeField] float maxVOffset = 0.15f;
    [SerializeField] Vector2 sizeRangePercent = new Vector2(85, 120);
    [SerializeField] Gradient charColours;

    string[] words;
    RenderTexture rawRT, finalRT;
    Material distortMat;

    public string CurrentAnswer { get; private set; }

    private void Awake()
    {
        words = wordList.text
            .Split('\n')
            .Select(w => w.Trim())
            .Where(w => w.Length > 0)
            .ToArray();

        rawRT = new RenderTexture(resolution.x, resolution.y, 0);
        finalRT = new RenderTexture(resolution.x, resolution.y, 0);
        captchaCamera.targetTexture = rawRT;
        captchaCamera.enabled = false;

        distortMat = new Material(Shader.Find("Hidden/CaptchaDistort"));
        display.texture = finalRT;
    }

    private void Start()
    {
        Generate();
    }

    [ContextMenu("Generate")]
    public void Generate()
    {
        CurrentAnswer = words[Random.Range(0, words.Length)];

        stageText.text = BuildRichText(CurrentAnswer);
        stageText.ForceMeshUpdate();
        captchaCamera.Render();

        distortMat.SetFloat("_Seed", Random.Range(0f, 100f));
        distortMat.SetFloat("_WarpStrength", Random.Range(0.015f, 0.035f));
        distortMat.SetFloat("_WaveFreq", Random.Range(8f, 16f));
        distortMat.SetInt("_LineCount", Random.Range(2, 5));

        Graphics.Blit(rawRT, finalRT, distortMat);
    }

    string BuildRichText(string word)
    {
        StringBuilder sb = new StringBuilder();
        foreach(char c in word)
        {
            float rot = Random.Range(-maxRotation, maxRotation);
            float vo = Random.Range(-maxVOffset, maxVOffset);
            float size = Random.Range(sizeRangePercent.x, sizeRangePercent.y);
            string hex = ColorUtility.ToHtmlStringRGB(charColours.Evaluate(Random.value));

            sb.Append($"<rotate={rot:F1}><voffset={vo:F2}em><size={size:F0}%>" +
                      $"<color=#{hex}>{c}</color></size></voffset></rotate>");
        }

        return sb.ToString();
    }

    public bool Validate(string input) => string.Equals(input.Trim(), CurrentAnswer, System.StringComparison.OrdinalIgnoreCase);

    private void OnDestroy()
    {
        if (rawRT) rawRT.Release();
        if (finalRT) finalRT.Release();
        if (distortMat) Destroy(distortMat);
    }
}
