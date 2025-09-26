using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginScript : MonoBehaviour
{
    private const string playerIdKey = "_player_id_";
    private const string passwordKey = "_password_";
    public List<TMP_InputField> iFields;
    TextMeshProUGUI errorMessage;
    public GameObject loginUI,registUI,loadUI;
    HttpReternObj retObj;
    IEnumerator Start(){
        string playerId = PlayerPrefs.GetString(playerIdKey, "");
        string password = PlayerPrefs.GetString(passwordKey, "");
        if(playerId!=""){
            retObj = new();
            string query = "op=l&id="+playerId+"&password="+password;
            yield return NetWorkScript.GET(query,(cb)=>{
                retObj=cb;
            });
            if(retObj.result){
                ChangeRegistToMenu();
                yield break;
            }
        }
        loadUI.SetActive(false);
    }
    void ChangeRegistToMenu(){
        SceneManager.sceneLoaded += MainMenuLoaded;
        SceneManager.LoadSceneAsync("MainMenuScene");
    }
    void MainMenuLoaded(Scene next, LoadSceneMode mode){
        MainMenuScript manager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<MainMenuScript>();
        manager.playerData = retObj;
        SceneManager.sceneLoaded -= MainMenuLoaded;
    }
    public void OnLoginButton(){
        if(iFields[0]&&iFields[1]){
            StartCoroutine(ExcuteLogin());
        }else{
            errorMessage.text = "IDとパスワードを入力してください";
        }
    }
    private IEnumerator ExcuteLogin(){
        string query = "op=l&id="+iFields[0].text+"&password="+iFields[1].text;
        retObj = new();
        yield return NetWorkScript.GET(query,(cb)=>{
            retObj=cb;
        });
        if(retObj.result)ChangeRegistToMenu();
    }
    public void OnRegistButton(){
        if(iFields[2]&&iFields[3]){
            StartCoroutine(ExcuteRegist());
        }else{
            errorMessage.text = "名前とパスワードを入力してください";
        }
    }
    private IEnumerator ExcuteRegist(){
        string guid = Guid.NewGuid().ToString();
        HttpReqestObj reqObj = new HttpReqestObj{
            op = "r",
            table = "playerdata",
            data = new Dictionary<string, string>{
                {"name",iFields[2].text},
                {"password",iFields[3].text},
                {"player_id",guid}
            }
        };
        int rNum=0;
        yield return NetWorkScript.instance.POST(reqObj,(cb)=>{
            rNum=cb;
        });
        if(rNum==200){
            PlayerPrefs.SetString(playerIdKey,guid);
            PlayerPrefs.SetString(passwordKey,iFields[3].text);
            retObj = new();
            string query = "op=l&id="+guid+"&password="+iFields[3].text;
            yield return NetWorkScript.GET(query,(cb)=>{
                retObj=cb;
            });
            if(retObj.result)ChangeRegistToMenu();
        }
        Debug.Log((rNum==200)?"success":"error");
    }
    public void RegistToLogin(){
        loginUI.SetActive(true);
        registUI.SetActive(false);
    }
    public void LoginToRegist(){
        loginUI.SetActive(false);
        registUI.SetActive(true);
    }
}
