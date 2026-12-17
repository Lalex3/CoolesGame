using UnityEngine;
//using UnityEngine.UI;
using Yarn.Unity;


// this script is for definining the animation key words that will be used in yarn files
public class Character : MonoBehaviour
{
    // Needs to match the characterName from YarnSpinner so auto portait works!!
    public string characterName;
    Animator animator;
    CanvasGroup canvasGroup;
    void Awake()
    {
        animator = GetComponent<Animator>();
        canvasGroup = GetComponent<CanvasGroup>(); 
    }

    // play the animation for the called name
    [YarnCommand("animation")]
    public void PlayAnimation(string animationName)
    {
        ShowPortrait();
        animator.Play(animationName);
        
    }

    public void ShowPortrait()
    {
        canvasGroup.alpha = 1f;
    
    }

    [YarnCommand("hide")]
    public void HidePortrait()
    {
        canvasGroup.alpha = 0f;
 
    }

}
