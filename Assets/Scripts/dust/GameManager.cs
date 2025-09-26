using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using ExitGames.Client.Photon;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI myName,otherName,myHP,otherHP;
    Player localPlayer,otherPlayer;
    private static readonly Hashtable propsToSet = new Hashtable();
    public static GameManager instance;
    public bool gameResult,resUntil=true;
    public int dRate;
    void Awake(){
        if (instance == null)instance = this;
    }
    void Update(){
        myHP.text = localPlayer.CustomProperties["HP"]+"";
        otherHP.text = otherPlayer.CustomProperties["HP"]+"";
        if(GetHp(localPlayer)<1&&resUntil){
            resUntil = false;
            gameResult = false;
            dRate = GetHp(localPlayer)-GetHp(otherPlayer);
            SceneManager.LoadSceneAsync("ResultScene");
        }else if(GetHp(otherPlayer)<1&&resUntil){
            resUntil = false;
            gameResult = true;
            dRate = GetHp(localPlayer)-GetHp(otherPlayer);
            SceneManager.LoadSceneAsync("ResultScene");
        }
    }
    void Start()
    {
        localPlayer = PhotonNetwork.LocalPlayer;
        otherPlayer = PhotonNetwork.PlayerListOthers[0];
        myName.text = localPlayer.NickName;
        otherName.text = otherPlayer.NickName;
    }
    public void AddDamage(int amount){//ダメージを与える方
        photonView.RPC(nameof(AddDamageExecute), RpcTarget.Others, amount);
    }
    [PunRPC]
    void AddDamageExecute(int num){//ダメージを与えられる方の処理
        int currentHP = GetHp(localPlayer)-num;
        if(currentHP<1)currentHP=0;
        propsToSet["HP"] = currentHP;
        localPlayer.SetCustomProperties(propsToSet);
        propsToSet.Clear();
    }
    int GetHp(Player player) {
        return (player.CustomProperties["HP"] is int score) ? score : 1000;
    }
}
