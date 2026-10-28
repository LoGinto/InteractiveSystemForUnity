using UnityEngine;

namespace Conquerror.Interaction.Demo
{
    public class DemoNpc : MonoBehaviour
    {
        public DemoToast toast;
        [TextArea] public string line = "NPC: Hello! A dialogue system would start here.";

        // Dialogue system plugs in here: add your dialogue asset's start method
        // to the Interactable's On Interact event instead of (or next to) Talk.
        public void Talk()
        {
            if (toast != null) toast.Show(line);
        }
    }
}
