using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Battlemanger : Deck
{
    // 플레이어가 카드를 선택하는 로직
    public void SlectCard(int a)
    {
        // TODO: 선택된 카드 처리 구현
        selectCard = a;

    }

    public List<Transform> PlayerBattlCoordinate; // 플레이어 카드 위치 좌표
    public List<Transform> EnemyBattleCoordinate; // 적 카드 위치 좌표
    public int turn; // 턴 구분을 위한 변수 (Player, Enemy)
    public List<GameObject> PlayerScreen; //처음에 플레이어가 고를 카드를 보여줄 거
    public List<GameObject> EnemyScreen;
    private int selectCard; // 플레이어가 선택한 카드 번호
    private int selectEnemyCard; // 적이 선택한 카드 번호
    public Sprite playercharterSprite; // 카드의 스프라이트 이미지
    public Sprite EnemyCharterSprite; // 카드의 스프라이트 이미지

    public void delet()
    {
        
    }
}

