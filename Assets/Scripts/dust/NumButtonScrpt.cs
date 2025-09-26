using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class NumButtonScrpt : MonoBehaviour
{
    void Start(){
        PrimeManager.instance.GenerateNamber(++level);
    }
    public static int gameMode = 0;//00=default,1=pvp,2=score,3=combo
    int level = 2;
    public TextMeshProUGUI ans;
    public void OnPush(int num){
        ans.text += num;
    }
    public void PushOp(int index){
        switch(index){
            case 1:
                Delete();
                break;
            case 2:
                Enter();
                break;
            case 3:
                Kakeru();
                break;
            case 4:
                Ruijou();
                break;
            case 5:
                StartCoroutine(Pass());
                break;
        }
    }
    void Delete(){
        if(ans.text!="")ans.text = ans.text[..^1];
    }
    void Enter(){
        int j = PrimeManager.instance.AnswerJudge();
        if(j==-1&&gameMode==3)ComboScript.instance.Miss();
        if(!(j==-1)){
            switch(gameMode){
                case 1:{
                    GameManager.instance.AddDamage(j);
                    PrimeManager.instance.GenerateNamber(++level);
                    break;
                }
                case 2:{
                    ScoreAtkScript.instance.AddScore(j);
                    PrimeManager.instance.GenerateNamber(++level);
                    break;
                }
                case 3:{
                    ComboScript.instance.AddCombo();
                    PrimeManager.instance.GenerateNamber(++level);
                    break;
                }
            }
        }
        PrimeManager.instance.ResetAnswer();
    }
    void Kakeru(){
        if(ans.text.EndsWith("×")||ans.text.EndsWith("^")||ans.text=="")return;
        ans.text += "×";
    }
    void Ruijou(){
        if(ans.text.EndsWith("×")||ans.text.EndsWith("^")||ans.text=="")return;
        ans.text += "^";
    }
    public Button passButton;
    public TextMeshProUGUI coolText;
    IEnumerator Pass(){
        PrimeManager.instance.GenerateNamber(++level);
        passButton.interactable = false;
        for(int i=5;i>0;i--){
            coolText.text = i+"";
            yield return new WaitForSeconds(1f);
        }
        coolText.text = "";
        passButton.interactable = true;
    }
    public void BackMenu(){
        SceneManager.LoadSceneAsync("MainMenuScene");
    }
}
