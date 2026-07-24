using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private RectTransform ePrompt;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.5f, 0f);

    public void Show(Transform target)
    {
        ePrompt.gameObject.SetActive(true);

        Vector3 screenPosition =
            playerCamera.WorldToScreenPoint(target.position + worldOffset);

        ePrompt.position = screenPosition;
    }

    public void Hide()
    {
        ePrompt.gameObject.SetActive(false);
    }
}