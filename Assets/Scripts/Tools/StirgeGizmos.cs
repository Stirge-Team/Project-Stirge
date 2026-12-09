#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Stirge.Tools
{
    /// <summary>
    /// Please note this is an Editor-only class that exists in the non-Editor Assembly so it can be used to draw Gizmos in MonoBehaviours.
    /// </summary>
    public static class StirgeGizmos
    {
        private static Color s_defaultColor = Color.white;

        #region FancyCapsule
        public static void DrawWireCapsule(CapsuleCollider capsule)
        {
            DrawWireCapsule(capsule, capsule.transform.localToWorldMatrix, s_defaultColor);
        }
        public static void DrawWireCapsule(CapsuleCollider capsule, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            DrawWireCapsule(capsule.center, capsule.height, capsule.radius, capsule.direction, localToWorldMatrix, color, thickness);
        }
        public static void DrawWireCapsule(Vector3 center, float height, float radius, int direction, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            Handles.matrix = localToWorldMatrix;
            Handles.color = color;

            // set directions
            Vector3 right = default;
            Vector3 up = default;
            Vector3 forward = default;
            switch (direction)
            {
                case 0:
                    right = Vector3.up;
                    up = Vector3.forward;
                    forward = Vector3.right;
                    break;
                case 1:
                    right = Vector3.forward;
                    up = Vector3.right;
                    forward = Vector3.up;
                    break;
                case 2:
                    right = Vector3.right;
                    up = Vector3.up;
                    forward = Vector3.forward;
                    break;
            }

            // define offset for points along length/height of capsule
            Vector3 offset = forward * (height / 2f - radius);

            // draw top discs
            Vector3 point1 = center + offset;
            Handles.DrawWireArc(point1, right, up, 180f, radius, thickness);
            Handles.DrawWireArc(point1, up, -right, 180f, radius, thickness);
            Handles.DrawWireDisc(point1, forward, radius, thickness);

            // draw bottom discs
            Vector3 point2 = center - offset;
            Handles.DrawWireArc(point2, right, -up, 180f, radius, thickness);
            Handles.DrawWireArc(point2, up, right, 180f, radius, thickness);
            Handles.DrawWireDisc(point2, -forward, radius, thickness);

            // draw lines
            Vector3 gapRight = right * radius;
            Vector3 gapUp = up * radius;
            Handles.DrawLine(point1 + gapRight, point2 + gapRight, thickness);
            Handles.DrawLine(point1 + -gapRight, point2 + -gapRight, thickness);
            Handles.DrawLine(point1 + gapUp, point2 + gapUp, thickness);
            Handles.DrawLine(point1 + -gapUp, point2 + -gapUp, thickness);
        }
        #endregion

        #region WireSphere
        public static void DrawWireSphere(SphereCollider sphere)
        {
            DrawWireSphere(sphere, sphere.transform.localToWorldMatrix, s_defaultColor);
        }
        public static void DrawWireSphere(SphereCollider sphere, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            DrawWireSphere(sphere.center, sphere.radius, localToWorldMatrix, color, thickness);
        }
        public static void DrawWireSphere(Vector3 center, float radius, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            Handles.matrix = localToWorldMatrix;
            Handles.color = color;

            Handles.DrawWireDisc(center, Vector3.right, radius, thickness);
            Handles.DrawWireDisc(center, Vector3.up, radius, thickness);
            Handles.DrawWireDisc(center, Vector3.forward, radius, thickness);
        }
        #endregion

        #region WireBox
        public static void DrawWireBox(BoxCollider box, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            DrawWireBox(box.center, box.size, localToWorldMatrix, color, thickness);
        }
        public static void DrawWireBox(Vector3 center, Vector3 size, Matrix4x4 localToWorldMatrix, Color color, float thickness = 1f)
        {
            Handles.matrix = localToWorldMatrix;
            Handles.color = color;

            Vector3 h = size / 2f; // halfExtents

            Vector3[] p = new Vector3[8]
            {
                -h + center, // 0
                new Vector3(-h.x, -h.y, h.z) + center, // 1
                new Vector3(-h.x, h.y, h.z) + center, // 2
                new Vector3(-h.x, h.y, -h.z) + center, // 3
                new Vector3(h.x, -h.y, -h.z) + center, // 4
                new Vector3(h.x, -h.y, h.z) + center, // 5
                h + center, // 6
                new Vector3(h.x, h.y, -h.z) + center // 7
            };

            // face one
            _Draw(p[0], p[1]);
            _Draw(p[1], p[2]);
            _Draw(p[2], p[3]);
            _Draw(p[3], p[0]);

            // prism
            _Draw(p[0], p[4]);
            _Draw(p[1], p[5]);
            _Draw(p[2], p[6]);
            _Draw(p[3], p[7]);

            // face two
            _Draw(p[4], p[5]);
            _Draw(p[5], p[6]);
            _Draw(p[6], p[7]);
            _Draw(p[7], p[4]);

            void _Draw(Vector3 p1, Vector3 p2)
            {
                Handles.DrawLine(p1, p2, thickness);
            }
        }
        #endregion
    }
}
#endif
