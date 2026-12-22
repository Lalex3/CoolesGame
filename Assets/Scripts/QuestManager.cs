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

        // brauch ich diese variable??
        //public string foundItem;
        public GameObject questObject;
    }

    public Quest[] quests;
    //public Quest[] quests = new Quest[4];
    public PortraitDisplayer portraitDisplayer;

    async void Start()
    {
        /*
        quests[0] = new Quest
        {
            questName = "EuphemiaQuest",
            questObject = gameObject
        };

        quests[1] = new Quest
        {
            questName = "JosefDoQuest",
            questObject = gameObject
        };

        quests[2] = new Quest
        {
            questName = "JakobFuQuest",
            questObject = gameObject
        };

        quests[3] = new Quest
        {
            questName = "JosefIgQuest",
            questObject = gameObject
        };
       */
        if (GameState.introScene == false)
        {
            GameState.introScene = true;
            ui.SetActive(false);
            linePresenter.blocksRaycasts = true;


            await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Puppenspieler_Start");

            linePresenter.blocksRaycasts = false;
            ui.SetActive(true);
        }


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
       if ( GameState.foundItem.Contains("itemEu")) 
       {
            dialogueRunner.VariableStorage.SetValue("$EuphemiaScanned", true);
            
       }

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
        

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Euphemia_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        //portraitDisplayer.HideAll();
    }

    async public void JosefDossenbergerQuest()
    {
        Debug.Log("Dossenberger wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
        

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Architekt_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        //portraitDisplayer.HideAll();
    }
    async public void JakobFuggerQuest()
    {
        Debug.Log("Fugger wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
       

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Fugger_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        //portraitDisplayer.HideAll();
    }
    async public void JosefIgelQuest()
    {
        Debug.Log("Igel wants to talk");

        ui.SetActive(false);
        linePresenter.blocksRaycasts = true;
      

        await dialogueRunner.GetComponent<DialogueRunner>().RunDialogue("Igel_Start");

        linePresenter.blocksRaycasts = false;
        ui.SetActive(true);
        //portraitDisplayer.HideAll();
    }



}