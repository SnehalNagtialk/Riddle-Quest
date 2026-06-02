using UnityEngine;

public class cointext : MonoBehaviour
{

    public GameObject coinText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            coinText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            coinText.SetActive(false);
        }
    }
}
