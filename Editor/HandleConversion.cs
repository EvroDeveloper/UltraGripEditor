using SLZ.Marrow;
using SLZ.Marrow.Input;
using SLZ.Marrow.Interaction;
using SLZ.Marrow.Utilities;
using UnityEngine;

namespace UltraGripEditor
{
    public class HandleConversion
    {
        public enum MirrorType
        {
            X,
            Y,
            Z,
        }
        public class HandleConfiguration
        {
            public SimpleTransform handle;
            public SimpleTransform invHandle;
            public SimpleTransform artHandle;
        }

        public static HandleConfiguration WorldToGripHandle(TargetGrip grip, SimpleTransform artHandInWorld, GripVisualizer.SelectedHand selectedHand, Vector3 primaryAxis, Vector3 secondaryAxis)
        {
            SimpleTransform gripTargetWorld = SimpleTransform.Create(GetGripTarget(grip));

            Quaternion handToArtRot = selectedHand == GripVisualizer.SelectedHand.Left ? Quaternion.Euler(-90, 90, 0) : Quaternion.Euler(90, -90, 0);
            SimpleTransform handInWorld = artHandInWorld.Transform(Vector3.zero, Quaternion.Inverse(handToArtRot));
            
            var axisRotation = Quaternion.LookRotation(primaryAxis, secondaryAxis);

            SimpleTransform handToGrip = handInWorld.InverseTransform(gripTargetWorld);
            handToGrip = handToGrip.Transform(Vector3.zero, axisRotation);
            SimpleTransform artHandToGrip = artHandInWorld.InverseTransform(gripTargetWorld);
            artHandToGrip = artHandToGrip.Transform(Vector3.zero, axisRotation);
            return new HandleConfiguration()
            {
                handle = handToGrip,
                invHandle = handToGrip.inverse,
                artHandle = artHandToGrip
            };
        }

        public static HandleConfiguration FlipHandle(HandleConfiguration handleConfiguration)
        {
            HandleConfiguration output = new()
            {
                handle = SimpleTransform.Create(handleConfiguration.handle),
                artHandle = SimpleTransform.Create(handleConfiguration.artHandle)
            };
            output.handle.position = Vector3.Scale(output.handle.position, new Vector3(-1, 1, 1));
            output.handle.rotation = Quaternion.Euler(Vector3.Scale(output.handle.rotation.eulerAngles, new Vector3(1, -1, -1)));
            output.invHandle = output.handle.inverse;

            output.artHandle.position = Vector3.Scale(output.artHandle.position, new Vector3(-1, 1, 1));
            output.artHandle.rotation = Quaternion.Euler(Vector3.Scale(output.artHandle.rotation.eulerAngles, new Vector3(1, -1, -1)));

            return output;
        }

        private static Transform GetGripTarget(TargetGrip grip)
        {
            if(grip == null) return null;
            if(grip.targetTransform == null) return grip.transform;
            return grip.targetTransform;
        }
    }
}