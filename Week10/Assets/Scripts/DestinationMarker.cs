using UnityEngine;

public class DestinationMarker : MonoBehaviour
{
    [SerializeField] private float markerOffset = 0.02f;

    // 목적지에 마커 표시
    public void Show(Vector3 position)
    {
        transform.position = position + Vector3.up * markerOffset;

        gameObject.SetActive(true);
    }

    // 마커 숨기기
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}