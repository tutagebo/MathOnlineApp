using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class Ranking : MonoBehaviour
{
    public TextMeshProUGUI[] rTexts;
    public GameObject load;
    HttpReternObj retObj;
    IEnumerator Start()
    {
        OnPush(0);
        yield return NetWorkScript.GET("op=rn",(cb)=>{
            retObj = cb;
        });
        yield return new WaitForSeconds(1f);
        for(int i=0;i<10;i++){
            rTexts[0].text += (retObj.ranking.rate[i]?.name??"Unknown")+((i<9)?"\n":"");
            rTexts[1].text += (retObj.ranking.rate[i]?.rate??0)+((i<9)?"\n":"");
            rTexts[2].text += (retObj.ranking.score[i]?.name??"Unknown")+((i<9)?"\n":"");
            rTexts[3].text += (retObj.ranking.score[i]?.high_score??0)+((i<9)?"\n":"");
            rTexts[4].text += (retObj.ranking.combo[i]?.name??"Unknown")+((i<9)?"\n":"");
            rTexts[5].text += (retObj.ranking.combo[i]?.high_combo??0)+((i<9)?"\n":"");
        }
        load.SetActive(false);
    }
    public void OnPush(int num){
        int i=0;
        switch(num){
            case 0:{
                while(i<6){
                    if(i==0||i==1){
                        rTexts[i].enabled = true;
                    }else{
                        rTexts[i].enabled = false;
                    }
                    i++;
                }
                break;
            }
            case 1:{
                while(i<6){
                    if(i==2||i==3){
                        rTexts[i].enabled = true;
                    }else{
                        rTexts[i].enabled = false;
                    }
                    i++;
                }
                break;
            }
            case 2:{
                while(i<6){
                    if(i==4||i==5){
                        rTexts[i].enabled = true;
                    }else{
                        rTexts[i].enabled = false;
                    }
                    i++;
                }
                break;
            }
            case 3:{
                SceneManager.LoadSceneAsync("MainMenuScene");
                break;
            }
        }
    }
}
