using KadenZombie8.BIMOS.Rig.Grips;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KadenZombie8.BIMOS.Rig
{
    [CustomEditor(typeof(GripHapticsHandler))]
    public class GripHapticsHandlerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (GUILayout.Button("Find Grips"))
            {
                var grabHapticsHandler = (GripHapticsHandler)target;
                var transform = grabHapticsHandler.transform;

                Undo.RecordObject(grabHapticsHandler, "Find Grips");

                HashSet<Grip> grips = new(transform.GetComponentsInChildren<Grip>());

                var parent = transform.parent;
                if (parent)
                {
                    var parentArticulationBody = parent.GetComponentInParent<ArticulationBody>();
                    if (parentArticulationBody)
                    {
                        foreach (var grip in parentArticulationBody.GetComponentsInChildren<Grip>())
                            grips.Add(grip);
                    }
                }

                grabHapticsHandler.Grips = new Grip[grips.Count];
                grips.CopyTo(grabHapticsHandler.Grips);

                EditorUtility.SetDirty(grabHapticsHandler);
            }
        }
    }
}
