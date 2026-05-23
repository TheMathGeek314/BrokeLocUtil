using Modding;

namespace BrokeLocUtil {
    public class BrokeLocUtil: Mod {
        new public string GetName() => "BrokeLocUtil";
        public override string GetVersion() => "1.0.0.0";

        public override void Initialize() {
            DebugMod.DebugMod.AddToKeyBindList(typeof(KeyBinds));
        }
    }
}