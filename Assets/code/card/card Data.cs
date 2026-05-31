using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// [CreateAssetMenu(...)] : Unity 에디터에서 새 ScriptableObject를 만들 수 있도록 메뉴 추가
// fileName.. -> 새 파일을 만들면 기본 이름이 "Item"
// menuName.. -> Unity에서 "ScriptableObject" 폴더 안에 "ItemData" 항목이 생김
[CreateAssetMenu(fileName = "Chcard", menuName = "BGC/Chcard Data")]

public class CharterData : ScriptableObject
{
    public Sprite cardImage; // 카드 이미지
    public string CardName; // 카드 이름
    public int level; //카드 등급
    public int hp; //체력
    public List<SkillData> skill;
    public effect eff;
    public string cardPassive;
    public string description; //카드 설명
}

public enum effect
{
    Ordinary소상,
    Flame화염,
    Flowing유수,
    Nature자연,
    Elegance풍류,
    Cipher염동,
    Surge전류,
    Toxin용멸,
    Darklight흑광,
    Prism홍성
}

