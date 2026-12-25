using UnityEngine;
using UnityEngine.InputSystem;

public class RobotMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Animator animator;

    // 목적지 마커 스크립트 참조
    [SerializeField] private DestinationMarker destinationMarker;

    private Vector3 targetPosition;
    private bool isMoving;

    void Start()
    {
        destinationMarker?.Hide();
    }

    void Update()
    {
        CheckClick();
        Move();
    }

    void CheckClick()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                targetPosition = hit.point;
                targetPosition.y = transform.position.y;

                isMoving = true;

                animator.SetBool("Roll_Anim", false);
                animator.SetBool("Walk_Anim", true);

                // 마커 표시 요청
                destinationMarker?.Show(hit.point);
            }
        }
    }

    void Move()
    {
        if (!isMoving)
            return;

        Vector3 direction = targetPosition - transform.position;

        if (direction.magnitude < 0.05f)
        {
            isMoving = false;

            animator.SetBool("Walk_Anim", false);

            // 마커 숨김 요청
            destinationMarker?.Hide();

            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}