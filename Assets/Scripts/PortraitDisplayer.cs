using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
//using Unity.ProjectAuditor.Editor;
using UnityEngine;
//using UnityEngine.TextCore.Text;
using Yarn.Unity;


public class PortraitDisplayer: MonoBehaviour
{
    // to communicate with the yarn Spinner Dialogue
    public DialogueRunner dialogueRunner;

    // Variable were to instanciate the character 
    public RectTransform portaitPosition;


    // all character prefabs as a list in the inspector
    public List<Character> characterPrefabs;


    
    // saves every existing characterPrefab into a list
    // Das Funktioniert nicht !!!
    List<Character> currentPrefabs = new List<Character>();
    

    void Awake()
    {
        // instanciate all prefabs from the file "character" so Yarn can find them
        foreach (Character prefab in characterPrefabs)
        {
            Character characterObject = Instantiate(prefab, portaitPosition);
            // Damit der eingetragene String aus character all name für die yarn dATEIEN zugeordnet wird
            characterObject.name = prefab.characterName;
            currentPrefabs.Add(characterObject);
        }
    }


    void Start()
    {
        HideAll();
    }


    // This function is used in QuestManager for safty reasons so every character is hidden after a dialoge!!
    public void HideAll()
    {
        foreach (Character characterObject in currentPrefabs) characterObject.HidePortrait();
    }


}
