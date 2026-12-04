using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public GameObject dialogue;
    public Image characterImage;
    public TMP_Text characterName;
    public TMP_Text characterText;

    public float delayBetweenChars = 0.05f;

    [Space]
    public string name;
    public string text;
    public Sprite sprite;

    [Space]
    public AudioClip audioClip;
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;

    public int modValue = 2;

    private AudioSource audioSource;

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();

        ShowText(text, sprite, name);
    }

    public void ShowText(string _text, Sprite _sprite, string _name)
    {
        dialogue.SetActive(true);

        StartCoroutine(TypeTextRoutine(_text));

        characterName.text = _name;
        characterImage.sprite = _sprite;
    }

    IEnumerator TypeTextRoutine(string fullText)
    {
        characterText.text = fullText;
        characterText.maxVisibleCharacters = 0;

        characterText.ForceMeshUpdate();
        int totalCharacters = characterText.textInfo.characterCount;

        for (int i = 0; i <= totalCharacters; i++)
        {
            if (i % modValue == 0)
            {
                audioSource.pitch = Random.Range(minPitch, maxPitch);
                audioSource.PlayOneShot(audioClip);
            }
            

            characterText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delayBetweenChars);
        }
    }
}
