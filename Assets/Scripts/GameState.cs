using UnityEngine;



public class GameState : MonoBehaviour
{
    public static string activeQuest = "";

    // runs automatically once at every game start
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetData()
    {
        activeQuest = "";
    }
}
