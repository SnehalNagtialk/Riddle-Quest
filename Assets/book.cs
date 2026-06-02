using UnityEngine;

public class book : MonoBehaviour
{
    public GameObject bookText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            bookText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Character"))
        {
            bookText.SetActive(false);
        }
    }
}
