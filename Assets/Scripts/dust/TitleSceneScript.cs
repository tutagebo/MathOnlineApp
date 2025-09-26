using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneScript : MonoBehaviour
{
    public TextMeshProUGUI TTS;
    void Update(){
        TTS.alpha = Mathf.Abs(Mathf.Sin(Time.time*2));
        if(Input.GetMouseButtonDown(0)){
            SceneManager.LoadSceneAsync("RegistScene");
        }
    }
}
