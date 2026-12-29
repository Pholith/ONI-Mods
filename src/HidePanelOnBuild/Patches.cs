using HarmonyLib;

namespace HidePanelOnBuild
{
    public class Patches
    {
        [HarmonyPatch(typeof(BuildToolHoverTextCard))]
        [HarmonyPatch("UpdateHoverElements")]
        public class HoverText_ConfigureTitlePatch
        {
            public static bool Prefix()
            {
                // Clear widgets left by the previous tool without drawing the build panel.
                HoverTextScreen.Instance.BeginDrawing().EndDrawing();
                return false;
            }
        }

    }
}
