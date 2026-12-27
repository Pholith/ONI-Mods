using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace CustomizableSpeed
{
    public static class SPEED_STRINGS
    {
        public static LocString SLOW = "Slow speed";
        public static LocString NORMAL = "Normal speed";
        public static LocString SUPER = "Super speed";
    }

    [JsonObject(MemberSerialization.OptIn)]
    [ModInfo("https://github.com/Pholith/ONI-Mods")]
    public class SpeedOptions
    {

        [Option("CustomizableSpeed.SPEED_STRINGS.SLOW", "")]
        [Limit(0, 10)]
        [JsonProperty]
        public float slowSpeed { get; set; }

        [Option("CustomizableSpeed.SPEED_STRINGS.NORMAL", "")]
        [Limit(0, 20)]
        [JsonProperty]
        public float normalSpeed { get; set; }

        [Option("CustomizableSpeed.SPEED_STRINGS.SUPER", "")]
        [Limit(0, 30)]
        [JsonProperty]
        public float superSpeed { get; set; }


        public SpeedOptions()
        {
            slowSpeed = 1;
            normalSpeed = 2;
            superSpeed = 3;
        }
    }
}
