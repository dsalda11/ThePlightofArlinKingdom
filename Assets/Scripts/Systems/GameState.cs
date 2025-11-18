using System.Collections.Generic;
using UnityEngine;

public class GameState : MonoBehaviour {
    public static GameState I;
    public List<CharacterClass> SelectedParty = new List<CharacterClass>();
    public static string selectedCharacter = "";


    void Awake(){
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject);
    }

    public void SetSingleCharacter(CharacterClass c){
        SelectedParty.Clear();
        SelectedParty.Add(c);
    }
}
