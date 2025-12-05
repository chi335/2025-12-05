using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float fallSpeed = 5f; // 장애물이 떨어지는 속도

    void Update()
    {
        // 아래로 이동
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // 화면 아래로 완전히 벗어나면 오브젝트 파괴 (메모리 관리)
        if (transform.position.y < -6f) 
        {
            Destroy(gameObject);
            // 여기서 점수를 획득하는 로직을 추가할 수 있습니다.
        }
    }
}