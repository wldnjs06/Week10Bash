using UnityEngine;
using UnityEngine.InputSystem;

public class VectorRotation : MonoBehaviour
{
    [Header("회전 설정")]
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private LayerMask groundLayer;

    [Header("벡터 연산 결과")]
    [SerializeField] private Vector3 forwardDir;
    [SerializeField] private Vector3 targetDir;
    [SerializeField] private float dotProduct;
    [SerializeField] private Vector3 crossProduct;
    [SerializeField] private float angle;

    private Vector3 targetPosition;
    private bool hasTarget = false;

    void Update()
    {
        // 마우스 왼쪽 클릭 감지
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetTarget();
        }

        if (hasTarget)
        {
            RotateToTarget();
        }
    }

    private void SetTarget()
    {
        // 마우스 위치에서 Ray 생성
        Ray ray = Camera.main.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        // Ground Layer에 해당하는 바닥만 감지
        if (Physics.Raycast(ray, out RaycastHit hit,
                            100f, groundLayer))
        {
            targetPosition = hit.point;
            hasTarget = true;
        }
    }

    private void RotateToTarget()
    {
        // 현재 바라보는 방향
        forwardDir = transform.forward;

        // 목표 방향 벡터 계산
        targetDir = targetPosition - transform.position;

        // 수평 방향으로만 회전
        targetDir.y = 0f;

        if (targetDir.sqrMagnitude < 0.0001f)
            return;

        // 방향 벡터 정규화
        targetDir = targetDir.normalized;

        // 내적 계산
        dotProduct = Vector3.Dot(forwardDir, targetDir);

        // 내적을 이용하여 회전 각도 계산
        angle = Mathf.Acos(
            Mathf.Clamp(dotProduct, -1f, 1f)
        ) * Mathf.Rad2Deg;

        // 외적 계산
        crossProduct = Vector3.Cross(forwardDir, targetDir);

        // 벡터 시각화
        Debug.DrawRay(transform.position,
                      forwardDir * 3f, Color.blue);

        Debug.DrawRay(transform.position,
                      targetDir * 3f, Color.yellow);

        Debug.DrawRay(transform.position,
                      crossProduct * 3f, Color.red);

        // 목표 방향에 도달하면 회전 중지
        if (angle < 0.01f)
            return;

        // 외적을 이용하여 회전 방향 결정
        float direction = crossProduct.y >= 0 ? 1f : -1f;

        // 한 프레임에 회전할 각도
        float rotationAmount = Mathf.Min(
            rotationSpeed * Time.deltaTime,
            angle
        );

        // Y축을 기준으로 회전
        transform.Rotate(
            Vector3.up,
            direction * rotationAmount,
            Space.World
        );
    }
}