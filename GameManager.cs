using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // <-- 1. 씬 관리 라이브러리 추가

public class GameManager : MonoBehaviour
{
    // Inspector에서 Enemy 프리팹을 할당하기 위한 변수
    public GameObject enemyPrefab; 
    
    // 장애물 생성 간격
    public float spawnInterval = 1f; 

    // =========================================================
    // 새로 추가된 UI 변수: Inspector에서 UI 오브젝트를 연결해야 합니다.
    // =========================================================
    public GameObject introPanel;       // 인트로 화면 전체 패널
    public GameObject gameOverPanel;    // 게임 오버 화면 전체 패널
    public TextMeshProUGUI timerText;   // 실시간 타이머 텍스트 (우측 상단)
    public TextMeshProUGUI finalTimeText;// 엔딩 최종 시간 텍스트

    // =========================================================
    // 게임 상태 변수
    // =========================================================
    private bool isGameActive = false;
    private float survivalTime = 0f;

    void Start()
    {
        // 게임 시작 시 초기 상태 설정: 인트로 화면만 활성화
        isGameActive = false;
        
        // UI 패널 상태 설정
        introPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        
        // 타이머는 0으로 초기화
        survivalTime = 0f;
        timerText.text = "Time: 0.00s";
        
        // 게임 시작 대기 상태이므로 시간을 멈춥니다.
        Time.timeScale = 0;
    }

    void Update()
    {
        // 1. 게임 시작 처리: 인트로 상태에서 스페이스바를 누르면 StartGame() 호출
        if (!isGameActive && Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }

        // 2. 실시간 타이머 측정 및 출력
        if (isGameActive)
        {
            survivalTime += Time.unscaledDeltaTime; // 멈췄던 시간을 사용할 수 있도록 unscaledDeltaTime 사용
            timerText.text = "Time: " + survivalTime.ToString("F2") + "s";
        }
    }

    // =========================================================
    // 게임 상태 관리 함수
    // =========================================================

    public void StartGame()
    {
        // 게임 상태를 '플레이 중'으로 전환
        isGameActive = true;
        
        // UI 변경: 인트로 끄고 타이머 활성화
        introPanel.SetActive(false);
        gameOverPanel.SetActive(false); 
        
        // 게임 시간을 다시 정상 속도로 돌립니다.
        Time.timeScale = 1; 
        
        // 장애물 생성을 시작합니다.
        InvokeRepeating("SpawnEnemy", 0f, spawnInterval);
    }
    
    // PlayerMovement 스크립트에서 충돌 발생 시 이 함수를 호출합니다.
    public void GameOver()
    {
        // 게임 상태를 '게임 오버'로 전환
        isGameActive = false;
        
        // 장애물 생성을 멈춥니다.
        CancelInvoke("SpawnEnemy"); 
        
        // 게임을 멈춥니다.
        Time.timeScale = 0;          
        
        // 엔딩 화면을 표시하고 최종 시간을 출력합니다.
        gameOverPanel.SetActive(true);
        finalTimeText.text = "Game Over!\nFinal Time: " + survivalTime.ToString("F2") + "s";
    }

    // =========================================================
    // 새로 추가된 함수: 게임 재시작 로직
    // =========================================================
    
    // 게임 오버 패널의 버튼이 이 함수를 호출하도록 연결합니다.
    public void RestartGame() // <-- 2. RestartGame 함수 추가
    {
        // 1. 시간을 정상화합니다. (다음 씬이 멈춰서 시작하는 것을 방지)
        Time.timeScale = 1;

        // 2. 현재 씬을 다시 로드합니다.
        // GetActiveScene().buildIndex 대신 .name을 사용해도 됩니다.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    // 기존 SpawnEnemy 함수 (수정 없음)
    void SpawnEnemy()
    {
        // 화면 좌우 경계 내에서 무작위 X 좌표 계산
        float randomX = Random.Range(-8f, 8f);
        
        // 화면 상단 (Y=6f)에 생성 위치 설정
        Vector3 spawnPosition = new Vector3(randomX, 6f, 0); 

        // 프리팹을 지정된 위치와 회전으로 생성
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}