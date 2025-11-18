using UnityEngine;

[CreateAssetMenu(menuName = "Arlin/Character Class")]
public class CharacterClass : ScriptableObject {
    public string className;
    public Sprite portrait;                 
    [Range(0,10)] public int hp, attack, magic, speed; 
    [TextArea] public string blurb;
    public Color portraitTint = Color.white; 
}
