using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    //TExt
    public TextMeshProUGUI buttonText;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.black;
    // Image 
    public Image buttonImage;
    [Range(0f, 1f)] public float normalImageAlpha = 1f;
    [Range(0f, 1f)] public float hoverImageAlpha = 0.5f;

    // Sound
    private AudioSource audioSource;

    public AudioClip clickSound;

    public AudioClip hoverSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        buttonText.color = normalColor;

        if (buttonImage != null)
        {
            Color imgColor = buttonImage.color;
            imgColor.a = normalImageAlpha;
            buttonImage.color = imgColor;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = hoverColor;

        if (buttonImage != null)
        {
            Color imgColor = buttonImage.color;
            imgColor.a = hoverImageAlpha;
            buttonImage.color = imgColor;
        }

        if (hoverSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.color = normalColor;

        if (buttonImage != null)
        {
            Color imgColor = buttonImage.color;
            imgColor.a = normalImageAlpha;
            buttonImage.color = imgColor;
        }
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

}
