using System;
using HarmonyLib;
using MonomiPark.SlimeRancher.DataModel;

namespace ModGuideMod
{
	// Token: 0x02000006 RID: 6
	[HarmonyPatch(typeof(GordoSnare))]
	[HarmonyPatch("GetGordoIdForBait")]
	public class GordoSnarePatch
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00003330 File Offset: 0x00001530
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
			bool flag2 = (__instance.GetPrivateField("model").baitTypeId != Identifiable.Id.WILD_HONEY_CRAFT || Randoms.SHARED.GetInRange(0, 100) > 75;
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
			return result;
		}
	}
}
