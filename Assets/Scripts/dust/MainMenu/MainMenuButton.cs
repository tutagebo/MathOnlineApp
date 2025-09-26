using UnityEngine;

public class MainMenuButton : MonoBehaviour
{
    public void OnButton(int num){
        switch(num){
            case 0:{//Online
                MainMenuScript.instance.ToOnline();
                NumButtonScrpt.gameMode = 1;
                break;
            }
            case 1:{//ScoreAtk
                MainMenuScript.instance.ToScoreAtk();
                NumButtonScrpt.gameMode = 2;
                break;
            }
            case 2:{//Combo
                MainMenuScript.instance.ToCombo();
                NumButtonScrpt.gameMode = 3;
                break;
            }
            case 3:{
                MainMenuScript.instance.ToRanking();
                break;
            }
        }
    }
}
