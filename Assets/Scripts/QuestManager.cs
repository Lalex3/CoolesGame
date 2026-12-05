using UnityEngine;
using Yarn.Unity;
//using Lean.Touch;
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
    public PortraitDisplayer portraitDisplayer;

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
    //[SerializeField] CanvasGroup portrait;
    int tapCount = 0;
 

    async public void EuphemiaQuest()
    {
        Debug.Log("Euphemia wants to talk");
        
        if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning && tapCount == 0)
        {   
            ui.SetActive(false);
            linePresenter.blocksRaycasts = true;
            tapCount++;

            await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Start");

            linePresenter.blocksRaycasts = false;
            ui.SetActive(true);
        }

        else if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning && tapCount > 0)
        {
            ui.SetActive(false);
            linePresenter.blocksRaycasts = true;
;

            await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("quest1");
            portraitDisplayer.HideAll();  
            linePresenter.blocksRaycasts = false;
            ui.SetActive(true);
        }
    }

    
}
