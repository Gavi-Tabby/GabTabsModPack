using System;
using HarmonyLib;
using MonomiPark.SlimeRancher.DataModel;
using srmodtemplate;

namespace GaviChroma
{
    // Token: 0x02000010 RID: 16
    [HarmonyPatch(typeof(GordoSnare))]
    [HarmonyPatch("GetGordoIdForBait")]
    public class GordoSnarePatch
    {
        // Token: 0x06000025 RID: 37 RVA: 0x000061AC File Offset: 0x000043AC
        [HarmonyPriority(800)]
        public static bool Prefix(GordoSnare __instance, ref Identifiable.Id __result)
        {
            bool flag = Environment.StackTrace.Split(new char[]
            {
                '\n'
            }).Length > 20;
            if (flag)
            {
                throw new Exception("Too much stack");
            }
            bool flag2 = __instance.GetPrivateField<SnareModel>("model").baitTypeId != Ids.TANGERINE_FRUIT || Randoms.SHARED.GetInRange(0, 100) > 70;
            
            bool flag3 = __instance.GetPrivateField<SnareModel>("model").baitTypeId != Ids.MOON_BERRY || Randoms.SHARED.GetInRange(0, 100) > 70;
            bool flag4 = __instance.GetPrivateField<SnareModel>("model").baitTypeId != Ids.BRONZE_PLORT || Randoms.SHARED.GetInRange(0, 100) > 70;
            bool result;
            if (flag2)
            {
                result = true;
            }
            else
            {
                __result = Ids.GAVI_GORDO;
                result = false;
            }

            if (flag3)
            {
                result = true;
            }
            else
            {
                __result = Ids.TAVI_GORDO;
                result = false;
            }

            if (flag4)
            {
                result = true;
            }
            else
            {
                __result = Ids.BRONZE_GORDO;
                result = false;
            }
            return result;
        }
    }
}
