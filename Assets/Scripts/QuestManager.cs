using UnityEngine;
using Yarn.Unity;
//using static QuestManager;
//using Lean.Touch;
//using Yarn.Unity.Editor;


// This script is saving all function string and triggering the dialoge if pressed on a icon!
public class QuestManager : MonoBehaviour
{
    [System.Serializable]
    public class Quest
    {
        public string questName;

        public string foundItem;
        public GameObject questObject;
    }

    public Quest[] quests;
    //public Quest[] quests = new Quest[4];
    public PortraitDisplayer portraitDisplayer;

    void Start()
    {
        /*
        quests[0] = new Quest
        {
            questName = "Euphemia",
            questObject = gameObject
        };

        quests[1] = new Quest
        {
            questName = "Architekt",
            questObject = gameObject
        };

        quests[2] = new Quest
        {
            questName = "Quest3",
            questObject = gameObject
        };

        quests[3] = new Quest
        {
            questName = "Quest4",
            questObject = gameObject
        };
        */


        // gets the activeQuest from Game State and make it the same as questName here 
        foreach (Quest quest in quests)
        {
            bool isActive = GameState.activeQuest.Contains(quest.questName);
            
            quest.questObject.SetActive(isActive);
        }


        Debug.Log($"dialog runners: {dialogueRunner.GetComponents<DialogueRunner>().Length}");
    }

    public Canvas mainUi;
    public DialogueRunner dialogueRunner;

    [SerializeField] public GameObject ui;
    [SerializeField] public CanvasGroup linePresenter;
    //[SerializeField] CanvasGroup portrait;
    


    async public void EuphemiaQuest()
    {
        Debug.Log("Euphemia wants to talk");

        //if (!dialogueRunner.GetComponent<DialogueRunner>().IsDialogueRunning && tapCount == 0)
       if ("itemEu" == GameState.foundItem) 
       {
            dialogueRunner.VariableStorage.SetValue("$EuphemiaScanned", true);
            
            //return;
       }

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
        

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Euphemia_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        //portraitDisplayer.HideAll();
    }

    async public void ArchitektQuest()
    {
        Debug.Log("Architekt wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
        

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Architekt_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        portraitDisplayer.HideAll();
    }
    async public void JakobFuggerQuest()
    {
        Debug.Log("Fugger wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
       

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Fugger_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        portraitDisplayer.HideAll();
    }
    async public void JosefIgelQuest()
    {
        Debug.Log("Igel wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
      

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Igel_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        portraitDisplayer.HideAll();
    }



}