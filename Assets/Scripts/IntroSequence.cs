
//unity referernce
using UnityEngine;

public class IntroSequence : MonoBehaviour
{
    //references dialogue manager
    //dialogue manager is a root object that holds all of the components for text/image display
    public DialogueManager dialogueManager;
    //a little portrait addition to show a person talking. intended to be like a military commander.
    public Sprite introPortrait;

    //text that will be displayed one by one
    [TextArea(2, 5)]
    public string[] introLines = new string[]
    {
        "This is it. The tomb of the Ancients.",
        "Four vault keys, one in each sector.",
        "Suit calibration online. Gravity inverter stable.",
        "Get the fragments and get out alive."
    };

    //runs when scene loads
    void Start() {
        dialogueManager.StartDialogue(
            //dialgoue lines
            introLines,
            //speaker image
            introPortrait,
            //starts game when dialogue done
            OnIntroFinished
        );
    }

    void OnIntroFinished() {
        //resume game
    }
}
