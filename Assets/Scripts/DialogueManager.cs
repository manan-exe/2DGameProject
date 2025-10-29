using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    //root object
    public CanvasGroup canvasGroup;
    //holds image referencing who the dialogue is from or what it is about
    public Image portraitImage;
    //actual lines
    public TMP_Text dialogueText;
    //just tells you to press space to continue dialogue
    public TMP_Text continueHint;        

    //cool little typewriter effect
    [Header("Typing Settings")]
    public float typeSpeed = 0.03f;
    //forgot i had this. could've had a little sound with typing but it is what it is.
    public AudioClip typeSFX;
    public AudioSource audioSource;       

    //dialogue lines
    private string[] _lines;
    //curr line
    private int _currentLineIndex = 0;
    //shows when typing in process
    private bool _isTyping = false;
    //shows when done
    private bool _finished = false;
    //indicates what to do when dialogue over
    private System.Action _onFinished;

    void Awake() {
        //hide dialogue when over
        HideInstant();
    }

    //handles actual diaglogue flow
    public void StartDialogue(string[] lines, Sprite portrait, System.Action onFinished) {
        _lines = lines;
        _currentLineIndex = 0;
        _onFinished = onFinished;
        _finished = false;

        //show indicated image
        if (portraitImage != null && portrait != null)
            portraitImage.sprite = portrait;

        //make dialogue visible
        gameObject.SetActive(true);
        ShowInstant();

        //pause gameplay when showing dialogue
        Time.timeScale = 0f;

        //start dialogue typing
        StartCoroutine(TypeLine(_lines[_currentLineIndex]));
    }

    void Update() {
        //if dialogue disabled then hide input  
        if (!gameObject.activeSelf) return;
        //if dialogue done hide input
        if (_finished) return;

        //get input from spacebar to advance
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_isTyping)
            {
                //show full text instead of continuing typing if they hit space early
                FinishCurrentLineInstant();
            }
            else
            {
                //if finished typing and hit space bar just go to next dialogue or whatever comes after
                NextLineOrEnd();
            }
        }
    }

    IEnumerator TypeLine(string line) {
        //reveal character line by line
        _isTyping = true;
        dialogueText.text = "";

        //append character by character
        foreach (char c in line)
        {
            dialogueText.text += c;

            //could've had typing sound but forgot.
            if (audioSource != null && typeSFX != null)
            {
                //this would play that sound
                audioSource.PlayOneShot(typeSFX, 0.4f);
            }

            //animate typing even though gameplay is paused
            yield return new WaitForSecondsRealtime(typeSpeed);
        }

        //indicte done typing
        _isTyping = false;
    }

    //instantly reveal full text chunk
    void FinishCurrentLineInstant() {
        
        dialogueText.text = _lines[_currentLineIndex];
        //ready for next dialogue
        _isTyping = false;
        
    }

    //move to next dialgoue or continue
    void NextLineOrEnd() {
        _currentLineIndex++;

        //if done with dialogue then end
        if (_currentLineIndex >= _lines.Length)
        {
            EndDialogue();
        }
        //or else start typewriter effect on next dialogue
        else
        {
            StartCoroutine(TypeLine(_lines[_currentLineIndex]));
        }
    }

    //called after all dialogue is shown
    void EndDialogue() {
        _finished = true;

        //hide dialogue objects
        HideInstant();

        //resume game board time
        Time.timeScale = 1f;

        //go back to function that was using dialogue box
        if (_onFinished != null)
        {
            _onFinished.Invoke();
        }

        //disable so it doesn't keep reading spacebar input
        gameObject.SetActive(false);
    }

    //makes dialogue box visible
    void ShowInstant() {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
    }

    //makes dialgoue box invisible and not able to be interacted with
    //so when we are done using it, it does not get in the way.
    void HideInstant() {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }
}
