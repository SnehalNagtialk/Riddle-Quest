using UnityEngine;
using UnityEngine.UI;

public class Letter : MonoBehaviour
{
    public GameObject LetterText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            LetterText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            LetterText.SetActive(false);
        }
    }
}
