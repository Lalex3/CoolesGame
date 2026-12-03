using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Yarn;
using Yarn.Unity;
using Lean.Touch;
//using Yarn.Unity.Editor;

public class QuestManager : MonoBehaviour
{
    [System.Serializable]
    public class Quest
    {
        public string questName;       
        public GameObject questObject; 
    }

    public Quest[] quests;

    void Start()
    {
        foreach (Quest quest in quests)
        {
            bool isActive = quest.questName == GameState.activeQuest;
            quest.questObject.SetActive(isActive);
        }


        Debug.Log($"dialog runners: {dialogueRunner.GetComponents<DialogueRunner>().Length}");
    }

    public Canvas mainUi;
    public DialogueRunner dialogueRunner;

    [SerializeField] public GameObject ui;
    [SerializeField] public CanvasGroup linePresenter;
    [SerializeField] CanvasGroup portrait;
    int tapCount = 0;
 

    async public void EuphemiaQuest()
    {
        Debug.Log("Euphemia wants to talk");
        
        if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning && tapCount == 0)
        {   
            ui.SetActive(false);
            linePresenter.blocksRaycasts = true;
            portrait.alpha = 1f;
            tapCount++;

            await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Start");

            portrait.alpha = 0f;
            linePresenter.blocksRaycasts = false;
            ui.SetActive(true);
        }

        else if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning && tapCount > 0)
        {
            ui.SetActive(false);
            linePresenter.blocksRaycasts = true;
            portrait.alpha = 1f;

            await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("quest1");

            portrait.alpha = 0f;
            linePresenter.blocksRaycasts = false;
            ui.SetActive(true);
        }
    }

    
}
