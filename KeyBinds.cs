using UnityEngine;
using DebugMod;
using ItemChanger;
using ItemChanger.Internal;

namespace BrokeLocUtil {
    public static class KeyBinds {
        [BindableMethod(name = "Grant From Clipboard", category = "Broken Rando Locations")]
        public static void grantBrokeLoc() {
            string location = GUIUtility.systemCopyBuffer;
            if(Ref.Settings.Placements.TryGetValue(location, out AbstractPlacement placement)) {
                placement.GiveAll(new GiveInfo() {
                    Container = Container.Unknown,
                    FlingType = FlingType.DirectDeposit,
                    MessageType = MessageType.Corner,
                    Transform = null
                });
                Console.AddLine("Granted item(s) at " + location);
            }
            else {
                Console.AddLine("No such location!");
            }
        }
    }
}
