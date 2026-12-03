using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Yarn;
using Yarn.Unity;

public class ShowEuphemia : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    [SerializeField] CanvasGroup portrait;
    // Update is called once per frame
    void awake()
    {
        if (dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning)
        {
            portrait.alpha = 1f;
        }
        if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning)
        {
            portrait.alpha = 0f;
        }

    }
}
