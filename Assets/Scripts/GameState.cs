using System;
using System.Collections.Generic;
using UnityEngine;


// This scene is saving all relevant Variables and communicates them between the scenes 
public class GameState : MonoBehaviour
{
   // public static SaveData saved;
    

    public static HashSet<string> activeQuest = new HashSet<string>();

    public static string foundItem = "";



    public static GameState instance;






    // runs automatically once at every game start 
    // Soragt dafür das beim neustarten der App die  Variablen zurück gesetzt werden
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetData()
    {
        activeQuest.Clear();
        foundItem = "";
    }

    /*
    void AddQuest(string questName)
    {
        if (activeQ = questName)
        {
            return;
        }

        activeQ.Add(questName);
    }
    */

}
