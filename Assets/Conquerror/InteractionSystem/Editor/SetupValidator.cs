using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Conquerror.Interaction.UI;

namespace Conquerror.Interaction.EditorTools
{
    public static class SetupValidator
    {
        [MenuItem("Conquerror/Interaction/Validate Setup")]
        public static void Validate()
        {
            StringBuilder report = new StringBuilder();
            int problems = 0;

            report.AppendLine("Interaction System - setup check");
            report.AppendLine("Unity " + Application.unityVersion);

            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            report.AppendLine("Render pipeline: " + (pipeline != null ? pipeline.GetType().Name : "Built-in"));

            bool newInput = false;
            bool legacyInput = false;
#if ENABLE_INPUT_SYSTEM
            newInput = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            legacyInput = true;
#endif
            Check(report, ref problems, newInput || legacyInput, "Input backend", "Input System: " + newInput + ", Legacy: " + legacyInput);

            if (newInput)
            {
                bool adapter = System.Type.GetType("Conquerror.Interaction.InputSystemInteractionInput, Conquerror.Interaction.InputSystem") != null;
                Check(report, ref problems, adapter, "Input System adapter compiled", adapter ? "yes" : "no - check the Input System package is installed and the Console for errors");
            }

            bool tmp = AssetDatabase.FindAssets("t:TMP_Settings").Length > 0;
            Check(report, ref problems, tmp, "TextMeshPro essentials", tmp ? "imported" : "missing - Window > TextMeshPro > Import TMP Essential Resources");

            Interactor[] interactors = Object.FindObjectsByType<Interactor>(FindObjectsSortMode.None);
            Check(report, ref problems, interactors.Length == 1, "Interactor in open scene", interactors.Length + " found (expected 1)");

            InteractionPromptUI[] prompts = Object.FindObjectsByType<InteractionPromptUI>(FindObjectsSortMode.None);
            Check(report, ref problems, prompts.Length >= 1, "InteractionPromptUI in open scene", prompts.Length + " found");

            Interactable[] interactables = Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None);
            int withoutCollider = 0;
            foreach (Interactable interactable in interactables)
            {
                if (interactable.GetComponentInChildren<Collider>(true) == null) withoutCollider++;
            }
            Check(report, ref problems, withoutCollider == 0, "Interactables have colliders", interactables.Length + " interactables, " + withoutCollider + " without a collider");

            report.AppendLine();
            report.AppendLine(problems == 0 ? "All checks passed." : problems + " problem(s) found.");

            Debug.Log(report.ToString());
            EditorUtility.DisplayDialog("Interaction System", report.ToString(), "OK");
        }

        static void Check(StringBuilder report, ref int problems, bool ok, string label, string detail)
        {
            if (!ok) problems++;
            report.AppendLine((ok ? "[OK] " : "[!!] ") + label + ": " + detail);
        }
    }
}
