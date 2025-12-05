using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // GameManager 인스턴스를 저장할 변수
    private GameManager gameManager; 
    
    public float speed = 5f; // 플레이어 이동 속도

    void Start()
    {
        // 게임 시작 시 Hierarchy에서 GameManager를 찾아 변수에 저장합니다.
        // 기존 FindObjectOfType() 대신 권장되는 FindAnyObjectByType()을 사용하여 경고를 제거합니다.
        gameManager = FindAnyObjectByType<GameManager>(); 
    }

    void Update()
    {
        // 1. 입력 감지 (좌우 화살표 키)
        float horizontalInput = Input.GetAxis("Horizontal"); // -1 (왼쪽) ~ 1 (오른쪽) 사이의 값

        // 2. 이동 벡터 계산
        // Time.deltaTime을 곱해 프레임 속도에 관계없이 일정한 속도로 이동
        Vector3 movement = new Vector3(horizontalInput, 0, 0) * speed * Time.deltaTime;

        // 3. 위치 업데이트
        transform.position += movement;

        // 4. 화면 경계 제한 (선택 사항) - 필요하다면 주석을 해제하고 사용
        // float xBoundary = 8.5f; // 화면 중앙에서 좌우로 8.5f 떨어진 지점
        // transform.position = new Vector3(Mathf.Clamp(transform.position.x, -xBoundary, xBoundary), transform.position.y, 0);
    }
    
    // =========================================================
    // 충돌 감지 및 게임 오버 로직
    // =========================================================
    
    // 다른 Collider 2D와 충돌했을 때 호출되는 함수
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 오브젝트의 태그가 "Enemy"인지 확인
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Game Over!");
            
            // GameManager의 GameOver 함수를 호출하여 
            // 시간 기록 및 엔딩 화면 표시를 요청합니다.
            if (gameManager != null) 
            {
                gameManager.GameOver();
            }
        }
    }
}