using UnityEngine;

public class Flying : MonoBehaviour
{
    public float speed = 5f;              // 이동 속도
    public float rotationSpeed = 360f;    // 회전 속도 (도/초)
    public Vector2 direction = Vector2.right; // 날아갈 방향
    public float shrinkSpeed = 1f;        // 작아지는 속도 (1 = 1초 후 0배 크기)

    void Update()
    {
        // 이동
        transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);

        // 회전
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);

        // 크기 감소
        float shrinkAmount = shrinkSpeed * Time.deltaTime;
        transform.localScale -= new Vector3(shrinkAmount, shrinkAmount, 0f);

        // 너무 작아지면 파괴 (optional)
        if (transform.localScale.x <= 0.05f)
        {
            Destroy(gameObject);
        }
    }
}
