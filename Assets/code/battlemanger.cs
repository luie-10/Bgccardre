using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Battlemanger : Deck
{

    // 기존 코드에서 SkillLook.CardSkilllook(); 부분을 SkillLook 인스턴스를 사용하여 호출하도록 수정
    public void SlectCard(int a)
    {
        // TODO: 선택된 카드 처리 구현
        selectCard = a;
        PlayerScreen.SetActive(false); // 플레이어 화면 비활성화
        SkillLook skillLook = GetComponent<SkillLook>(); // SkillLook 컴포넌트 가져오기
        skillLook.CardSkilllook(); // 인스턴스를 통해 메서드 호출로 수정
    }

    public List<Transform> PlayerBattlCoordinate; // 플레이어 카드 위치 좌표
    public List<Transform> EnemyBattleCoordinate; // 적 카드 위치 좌표
    public int turn; // 턴 구분을 위한 변수 (Player, Enemy)
    public GameObject PlayerScreen; //처음에 플레이어가 고를 카드를 보여줄 거
    public GameObject EnemyScreen;
    public int selectCard; // 플레이어가 선택한 카드 번호
    public int selectEnemyCard; // 적이 선택한 카드 번호
    List<Sprite> playerCharterSprite; // 카드의 스프라이트 이미지
    List<Sprite> EnemyCharterSprite; // 카드의 스프라이트 이미지
    public List<Image> PlayerCardImage; // 플레이어 카드 이미지 UI 요소
    public List<Image> EnemyCardImage; // 적 카드 이미지 UI 요소

    
    void Start()
    {
        
        if (decklist.Count == 3)
        {
            for (int i = 0; i < decklist.Count; i++)
            {
                playerCharterSprite[i] = decklist[i].cardImage; // 카드 데이터에서 스프라이트 이미지 가져오기
            }
        }
        else
        {
            return; // 카드 데이터가 3개가 아닌 경우 초기화 중단
        }

            PlayerScreen.SetActive(true); // 플레이어 화면 활성화
        // 초기화 작업
        turn = 0; // 플레이어 턴으로 시작
        for(int i= 0; i< PlayerCardImage.Count; i++){
        PlayerCardImage[i].sprite = playerCharterSprite[i];
        }
    }
    public void delet()
    {
        
    }
}

