#include <stdio.h>
#include <stdlib.h>  // system("cls")
#include <conio.h>   // _getch(), _kbhit()
#include <windows.h> // Sleep()

// 게임 환경 설정
#define WIDTH 50
// 게임 실행 상태 플래그. 1이면 실행, 0이면 종료
int game_running = 1; 
int player_x = WIDTH / 2;

// --- 함수 선언 ---
void draw_game();
void process_input();
void check_boundaries();

// ----------------------------------------------------
// 1. 화면에 게임 상태를 그리는 함수
// ----------------------------------------------------
void draw_game() {
    // 콘솔 화면을 지웁니다. (Windows 환경)
    system("cls"); 
    
    // 플레이어 출력 (1차원 평면)
    for (int i = 0; i < WIDTH; i++) {
        if (i == player_x) {
            printf("P");
        } else {
            printf(" ");
        }
    }
    printf("\n");
    printf("--------------------------------------------------\n");
    printf("이동: A (왼쪽), D (오른쪽) | 종료: Q\n");
}

// ----------------------------------------------------
// 2. 플레이어의 이동 경계를 확인하는 함수
// ----------------------------------------------------
void check_boundaries() {
    // 왼쪽 경계 제한
    if (player_x < 0) {
        player_x = 0;
    }
    // 오른쪽 경계 제한
    if (player_x >= WIDTH) {
        player_x = WIDTH - 1;
    }
}

// ----------------------------------------------------
// 3. 키보드 입력을 처리하는 함수
// ----------------------------------------------------
void process_input() {
    // 키 입력이 있을 때만 동작
    if (_kbhit()) {
        char key = _getch();
        
        if (key == 'a' || key == 'A') {
            player_x--; // 왼쪽 이동
        } else if (key == 'd' || key == 'D') {
            player_x++; // 오른쪽 이동
        } else if (key == 'q' || key == 'Q') {
            // 'q' 또는 'Q' 입력 시 게임 종료 플래그를 0으로 설정
            game_running = 0;
        }
    }
    check_boundaries();
}

// ----------------------------------------------------
// 4. 메인 게임 루프
// ----------------------------------------------------
int main() {
    // 무한 루프 대신 game_running 플래그가 1인 동안 실행
    while (game_running) {
        process_input();
        draw_game();
        
        // 딜레이를 100ms에서 50ms로 줄여 반응성을 높임
        Sleep(50); 
    }
    
    // 게임 종료 시 메시지 출력
    system("cls");
    printf("게임을 종료합니다. 최종 위치: %d\n", player_x);

    // 콘솔 창이 즉시 닫히는 것을 방지
    printf("창을 닫으려면 아무 키나 누르세요...\n");
    _getch(); 

    return 0;
}