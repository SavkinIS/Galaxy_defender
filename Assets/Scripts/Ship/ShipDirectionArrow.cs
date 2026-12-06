using UnityEngine;

public class ShipDirectionArrow : MonoBehaviour
{
    public void Show()
    {
        if (gameObject == null || gameObject.activeSelf)
            return;

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (gameObject == null || !gameObject.activeSelf)
            return;

        gameObject.SetActive(false);
    }
}
