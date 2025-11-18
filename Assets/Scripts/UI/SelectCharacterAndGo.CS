using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectCharacterAndGo : MonoBehaviour
{
    public CharacterClass selectedClass;

    public void Choose()
    {
        
        GameState.selectedCharacter = selectedClass.className;
        GameState.I.SetSingleCharacter(selectedClass);

        SceneManager.LoadScene("BattleScene");
    }
}
