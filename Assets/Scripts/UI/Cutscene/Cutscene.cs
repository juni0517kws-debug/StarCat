using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Cutscene : MonoBehaviour
{
    public Image cutsceneImage;
    public Sprite[] cutsceneSprites;

    [Header("자동으로 넘어갈 시간")]
    public float nTime = 5f;

    [Header("BGM")]
    public AudioSource audioSource;
    public AudioClip firstBGM;

    [Header("두 번째 BGM 사용")]
    public bool useSecondBGM = false;
    public AudioClip secondBGM;

    [Header("두 번째 BGM 시작 이미지 번호")]
    public int secondBGMStartIndex = 6;

    private int currentIndex = 0;
    private float timer = 0f;
    private bool secondBGMPlayed = false;

    private void Start()
    {
        PlayFirstBGM();
        ShowCurrentImage();
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            EndEnd();
            return;
        }

        timer += Time.deltaTime;

        if (Keyboard.current.spaceKey.wasPressedThisFrame || timer >= nTime)
        {
            NextImage();
        }
    }

    private void ShowCurrentImage()
    {
        if (cutsceneSprites == null || cutsceneSprites.Length == 0)
        {
            Debug.LogWarning("컷신 이미지가 없습니다.");
            return;
        }

        cutsceneImage.sprite = cutsceneSprites[currentIndex];
        cutsceneImage.SetNativeSize();
        timer = 0f;

        if (useSecondBGM &&
            !secondBGMPlayed &&
            currentIndex >= secondBGMStartIndex)
        {
            PlaySecondBGM();
        }
    }

    private void NextImage()
    {
        currentIndex++;

        if (currentIndex >= cutsceneSprites.Length)
        {
            EndEnd();
            return;
        }

        ShowCurrentImage();
    }

    private void PlayFirstBGM()
    {
        if (audioSource == null || firstBGM == null)
            return;

        audioSource.Stop();
        audioSource.clip = firstBGM;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void PlaySecondBGM()
    {
        if (audioSource == null || secondBGM == null)
            return;

        secondBGMPlayed = true;

        audioSource.Stop();
        audioSource.clip = secondBGM;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void EndEnd()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        gameObject.SetActive(false);
    }
}