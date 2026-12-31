using BulwarkStudios.Stanford.Citizens;
using BulwarkStudios.Stanford.Common.Data;
using HarmonyLib;

namespace UncappedPopulation;

public static class Patches
{
    [HarmonyPatch(typeof(ECSCitizenManager), nameof(ECSCitizenManager.Initialize))]
    public static class InitPatch
    {
        public static void Prefix()
        {
            PopCap.setCap(Plugin.setting.getValue());
        }
    }
    
    [HarmonyPatch(typeof(CitizenList), nameof(CitizenList.CreateNewCitizenIdentity), [])]
    public static class CreateIdentityPatch
    {
        public static void Prefix(CitizenList __instance)
        {
            refillCitizenList(__instance);
        }
    }
    
    [HarmonyPatch(typeof(CitizenList), nameof(CitizenList.CreateNewCitizenIdentity), typeof(CitizenState.CITIZEN_GENDER))]
    public static class CreateIdentityGenderedPatch
    {
        public static void Prefix(CitizenList __instance)
        {
            refillCitizenList(__instance);
        }
    }

    private static void refillCitizenList(CitizenList list)
    {
        if (list.freeCitizenInfos.Count >= 10) return;
        list.freeCitizenInfos = list.torusCitizenData.GetCopyOfCitizensList();
        Plugin.Log.LogInfo("Refilled citizens list. Expect duplicates!");
    }
}