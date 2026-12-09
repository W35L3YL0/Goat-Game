using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
public static class GameStructure {
 public static readonly string[] Parts={"Forest","Waterfall","Cavern","Mansion","Tundra / Sakura Forest"};
 public static readonly string[] Abilities={"Shutter","Record & Replay","Record & Replay+","Photoflash","Filter"};
 public static readonly int[] ExistingRooms={1,2,3,5,6,8};
 public static string Next(string scene){if(scene=="Main_Room04")return "Main_Room05";if(scene=="Main_Room07")return "Main_Room08";return scene;}
 public static void OpenRoom(int slot){if(slot<0||slot>=ExistingRooms.Length)return;MainGameProgress.BeginDebug();if(slot>=4)MainGameProgress.GrantReplay();Time.timeScale=1;SceneManager.LoadScene("Main_Room"+ExistingRooms[slot].ToString("00"));}
 public static void OpenAbility(int tier){if(tier==4||tier<1||tier>5)return;MainGameProgress.BeginDebug();Time.timeScale=1;SceneManager.LoadScene("Debug_Ability"+tier);}
 public static void OpenAssets(){MainGameProgress.BeginDebug();Time.timeScale=1;SceneManager.LoadScene("Debug_AssetSpace");}
}
}
