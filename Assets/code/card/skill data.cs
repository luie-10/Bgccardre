using System;
using UnityEngine;

// [CreateAssetMenu(...)] : Unity 에디터에서 새 ScriptableObject를 만들 수 있도록 메뉴 추가
// fileName.. -> 새 파일을 만들면 기본 이름이 "Item"
// menuName.. -> Unity에서 "ScriptableObject" 폴더 안에 "ItemData" 항목이 생김
[CreateAssetMenu(fileName = "Skill", menuName = "BGC/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;
    public int power;
    public bool range; // 0이면 개체 공격, 1이면 범위
    public string cri; //카드를 집었을 때 보여줄 효과 설명 텍스트를 위한 것
    public int useAp;
    public statuse skilltag;
    
}
[Flags]
public enum statuse
{
    // <<는 2진법으로 대입시키는 것으로 0은 0 1은 1 2는 10 이런식으로 바이트로 대입됨
    Burn화상 = 1 <<0,
    Shock감전 = 1<<1,
    Poison중독 = 1 <<2,
    Corrosion부식 = 1<<3,
    Blind시야차단 =1 << 4,
    Silence침묵 =1 << 5,
    Restrain구속 =1 << 6,
    Disarm무장해제 = 1 << 7,
    Bind속박 = 1 << 8,
    Guard방어 = 1 << 9,
    Revive부활 = 1 << 10,
    RecoveryBlock회복금지 = 1 << 11, 
    Catastrophe대재앙 =1 << 12,
    FormChange형태변환 = 1 << 13,
    FieldChange장판 = 1 << 14,
    special특수 = 1 << 15,
    bench벤치 = 1 << 16,
}