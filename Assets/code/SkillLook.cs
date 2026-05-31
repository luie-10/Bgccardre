using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SkillLook : MonoBehaviour
{
    public TextMeshProUGUI[] headSkillNameText; // 스킬 이름을 표시할 UI 텍스트
    public TextMeshProUGUI[] skillNameText; // 스킬 위력을 표시할 UI 텍스트
    public TextMeshProUGUI[] skillApText; // 스킬 AP를 표시할 UI 텍스트
    public TextMeshProUGUI[] skillDesText; // 스킬 설명을 표시할 UI 텍스트

    private CharterData nowCharter; // 현재 선택된 캐릭터 카드 정보
    SkillData[] nowSkill; // 현재 선택된 스킬 정보
    private SkillData[] skilllist; // 스킬 데이터 배열
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public  void CardSkilllook()
    {
        Battlemanger battleManger = GetComponent<Battlemanger>(); // Battlemanger 컴포넌트 가져오기
        nowCharter = battleManger.decklist[battleManger.selectCard];
        for (int i = 0; i < nowCharter.skill.Count; i++)
        {
            skilllist = nowCharter.skill.ToArray();
            headSkillNameText[i].text = skilllist[i].skillName;
            skillNameText[i].text = skilllist[i].power.ToString();
            skillApText[i].text = skilllist[i].useAp.ToString();
            skillDesText[i].text = skilllist[i].cri;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(nowCharter == null)
        {
            return; // 현재 선택된 캐릭터 카드 정보가 없는 경우 업데이트 중단
        }
        for (int i = 0; i < skillNameText.Length; i++)
        {
            if (i < nowCharter.skill.Count)
            {
               
            }
            else
            {
                skillNameText[i].text = ""; // 스킬이 없는 경우 빈 문자열로 설정
            }
        }
            }
}
