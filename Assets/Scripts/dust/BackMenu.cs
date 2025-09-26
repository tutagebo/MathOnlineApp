using UnityEngine;
using UnityEngine.SceneManagement;

public class BackMenu : MonoBehaviour
{
    public void OnButtonClick(int mode){//2=scoreatk
        switch(mode){
            case 2:{
                SceneManager.LoadSceneAsync("MainMenuScene");
                break;
            }
        }
    }
}
