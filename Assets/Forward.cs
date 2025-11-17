using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Forward : MonoBehaviour {
    public void StartGame() {
        SceneManager.LoadScene("BattleScene");
    }
}

