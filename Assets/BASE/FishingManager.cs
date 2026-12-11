using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public enum FishState
{
    Idle,
    Casting,
    Waiting,
    Biting,
    Minigame
}

public class FishingManager : MonoBehaviour
{
    public FishState State = FishState.Idle;

    private float biteTimer;
    private Game2048 minigame;

    [Header("UI элементы")]
    public TMP_Text statusText;
    public Button castButton;
    public TMP_Text castButtonText;

    [Header("Экраны")]
    public GameObject fishingScreen;
    public GameObject minigameScreen;

    [Header("Удочка")]
    public RectTransform rod;

    void Start()
    {
        minigame = GetComponent<Game2048>();

        if (minigame == null)
        {
            Debug.LogError(
                "На GameManager нет компонента Game2048! " +
                "Добавь его на тот же объект, что и FishingManager."
            );

            enabled = false;
            return;
        }

        if (fishingScreen == null || minigameScreen == null)
        {
            Debug.LogError(
                "Не назначены Fishing Screen или Minigame Screen " +
                "в компоненте FishingManager!"
            );

            enabled = false;
            return;
        }

        if (castButton == null)
        {
            Debug.LogError(
                "Не назначена кнопка Cast Button в FishingManager!"
            );

            enabled = false;
            return;
        }

        minigame.OnGameFinished += HandleMinigameFinished;
        castButton.onClick.AddListener(OnCastButtonClicked);

        State = FishState.Idle;

        // В начале видим озеро, экран 2048 скрыт.
        ShowMinigame(false);

        castButton.gameObject.SetActive(true);
        UpdateUI("Нажми CAST, чтобы закинуть удочку!", "CAST", true);
    }

    void OnDestroy()
    {
        if (minigame != null)
            minigame.OnGameFinished -= HandleMinigameFinished;

        if (castButton != null)
            castButton.onClick.RemoveListener(OnCastButtonClicked);
    }

    void Update()
    {
        // Пробел для теста на ПК.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnCastButtonClicked();
        }

        if (State == FishState.Waiting)
        {
            biteTimer -= Time.deltaTime;

            if (biteTimer <= 0f)
                StartBite();
        }
    }

    // Вызывается кнопкой CAST или пробелом.
    public void OnCastButtonClicked()
    {
        if (State == FishState.Idle)
        {
            StartCoroutine(CastAnimation());
        }
        else if (State == FishState.Biting)
        {
            StartMinigame();
        }
    }

    IEnumerator CastAnimation()
    {
        State = FishState.Casting;
        UpdateUI("Закидываем удочку...", "CAST", false);

        if (rod != null)
        {
            Quaternion startRotation = rod.localRotation;

            Quaternion backRotation =
                startRotation * Quaternion.Euler(0f, 0f, 15f);

            Quaternion forwardRotation =
                startRotation * Quaternion.Euler(0f, 0f, -20f);

            // Немного назад.
            yield return RotateRod(startRotation, backRotation, 0.25f);

            // Вперёд.
            yield return RotateRod(backRotation, forwardRotation, 0.15f);

            // Возвращаем на исходное место.
            yield return RotateRod(forwardRotation, startRotation, 0.25f);
        }
        else
        {
            // Если удочка не назначена, рыбалка всё равно продолжится.
            Debug.LogWarning(
                "Удочка не назначена в поле Rod — заброс без анимации."
            );
        }

        // После анимации начинается ожидание поклёвки.
        State = FishState.Waiting;
        biteTimer = Random.Range(2f, 4f);

        UpdateUI("Ждём поклёвки...", "WAIT...", false);
    }

    IEnumerator RotateRod(Quaternion from, Quaternion to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            rod.localRotation = Quaternion.Slerp(from, to, t);
            yield return null;
        }

        rod.localRotation = to;
    }

    void StartBite()
    {
        State = FishState.Biting;
        UpdateUI(">>> КЛЮНУЛО! Жми HOOK! <<<", "HOOK!", true);
    }

    void StartMinigame()
    {
        State = FishState.Minigame;

        int[] options = { 16, 32, 64 };
        int target = options[Random.Range(0, options.Length)];

        UpdateUI(
            $"ЦЕЛЬ: Собери блок [{target}]!\n(Стрелки или WASD)",
            "...",
            false
        );

        // Кнопка во время мини-игры не нужна.
        castButton.gameObject.SetActive(false);

        // Скрываем озеро и показываем экран 2048.
        ShowMinigame(true);

        // Запускаем существующую мини-игру.
        minigame.StartGame(target);
    }

    void HandleMinigameFinished(bool won)
    {
        State = FishState.Idle;

        // Возвращаем экран рыбалки.
        ShowMinigame(false);
        castButton.gameObject.SetActive(true);

        if (won)
            UpdateUI("Рыба поймана! Закидывай снова!", "CAST", true);
        else
            UpdateUI("Сорвалась... Попробуй ещё раз!", "CAST", true);
    }

    void ShowMinigame(bool show)
    {
        fishingScreen.SetActive(!show);
        minigameScreen.SetActive(show);
    }

    void UpdateUI(string status, string btnText, bool btnInteractable)
    {
        if (statusText != null)
            statusText.text = status;

        if (castButtonText != null)
            castButtonText.text = btnText;

        if (castButton != null)
            castButton.interactable = btnInteractable;
    }
}