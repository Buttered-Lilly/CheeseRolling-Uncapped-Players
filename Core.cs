using MelonLoader;
using HarmonyLib;

[assembly: MelonInfo(typeof(CheeseRolling_Uncapped_Players.Core), "CheeseRolling Uncapped Players", "1.0.0", "Lilly's PC", null)]
[assembly: MelonGame("The Interviewed", "CheeseRolling")]

namespace CheeseRolling_Uncapped_Players
{
    public class Core : MelonMod
    {

        [HarmonyPatch(typeof(LobbyManager), "AttemptCreateLobby")]
        public static class changeplayercount
        {
            private static void Prefix(ref int maxPlayers)
            {
                try
                {
                    maxPlayers = 200;
                }
                catch (Exception obj)
                {
                    MelonLogger.Msg(obj.Message);
                }

            }
        }
    }
}