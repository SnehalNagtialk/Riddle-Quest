using UnityEngine;

public class keyboard : MonoBehaviour
{
    public GameObject keyboardText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            keyboardText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            keyboardText.SetActive(false);
        }
    }
}
