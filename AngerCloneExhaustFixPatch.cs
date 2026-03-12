using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AngerCloneExhaustFixMod;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.CreateClone))]
public static class AngerCloneExhaustFixPatch
{
    private static void Postfix(CardModel __instance, ref CardModel __result)
    {
        // If an Anger is flagged to exhaust on this play (e.g. by Havoc),
        // its self-generated clone should be a normal Anger.
        if (__instance is Anger && __instance.ExhaustOnNextPlay && __result is Anger)
        {
            __result.ExhaustOnNextPlay = false;
        }
    }
}
