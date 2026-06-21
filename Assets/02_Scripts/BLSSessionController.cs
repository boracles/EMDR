using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class BLSSessionController : MonoBehaviour
{
    [Header("세션 설정")]
    public float setDuration = 24f;
    public int totalSets = 5;

    [Header("연결")]
    public GameObject blsBall;
    public Sprite pauseSprite;
    public Sprite resumeSprite;
    public Image btnImage;

    [Header("배경")]
    public Material skyboxActive;
    public Material skyboxPaused;

    [Header("HUD 재생 중 (play)")]
    public Sprite[] hudPlaySprites = new Sprite[5];

    [Header("HUD 일시정지 (pause)")]
    public Sprite[] hudPauseSprites = new Sprite[5];

    public Image hudImage;
    private Coroutine hudAnim;

    private float timer = 0f;
    private int currentSet = 1;
    private bool isRunning = true;

    void Start()
    {
        if (skyboxActive != null)
            RenderSettings.skybox = skyboxActive;

        UpdateHUD();
    }

    void Update()
    {
        if (!isRunning) return;

        timer += Time.deltaTime;

        if (timer >= setDuration)
        {
            timer = 0f;
            currentSet++;

            if (currentSet >= totalSets)
            {
                currentSet = totalSets;
                isRunning = false;
                blsBall.SetActive(false);
                UpdateHUD();
                return;
            }

            UpdateHUD();
        }
    }

    void UpdateHUD()
    {
        if (hudImage == null) return;

        Sprite[] sprites = isRunning ? hudPlaySprites : hudPauseSprites;
        int index = currentSet - 1;

        if (index >= 0 && index < sprites.Length && sprites[index] != null)
        {
            if (hudAnim != null) StopCoroutine(hudAnim);
            hudAnim = StartCoroutine(AnimateHUDSwitch(sprites[index]));
        }
    }

    private IEnumerator AnimateHUDSwitch(Sprite target)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        RectTransform rect = hudImage.rectTransform;

        Vector2 startSize = rect.sizeDelta;
        Vector2 targetSize = new Vector2(target.rect.width * 1f, target.rect.height * 1f);


        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t * t * (3f - 2f * t);
            rect.sizeDelta = Vector2.Lerp(startSize, targetSize, t);
            yield return null;
        }

        rect.sizeDelta = targetSize;
        hudImage.sprite = target;
    }

    public void TogglePause()
    {
        isRunning = !isRunning;

        BLSBallController ballController = blsBall.GetComponent<BLSBallController>();
        if (ballController != null)
            ballController.isPlaying = isRunning;

        if (isRunning)
        {
            if (btnImage != null && pauseSprite != null)
                btnImage.sprite = pauseSprite;
            RenderSettings.skybox = skyboxActive;
        }
        else
        {
            if (btnImage != null && resumeSprite != null)
                btnImage.sprite = resumeSprite;
            RenderSettings.skybox = skyboxPaused;
        }

        UpdateHUD();
    }
}