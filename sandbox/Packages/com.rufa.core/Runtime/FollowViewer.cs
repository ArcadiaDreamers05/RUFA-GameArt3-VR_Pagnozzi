using UnityEngine;

namespace Rufa
{
    /// <summary>
    /// Keeps the object over whoever watches, at its own height: the snow falls around the viewer, not on the whole roof. The
    /// rig is made in Play, so the camera is looked up then.
    /// </summary>
    public sealed class FollowViewer : MonoBehaviour
    {
        void LateUpdate() => Follow();

        public void Follow()
        {
            if (Camera.main is not Camera viewer) return;
            var p = viewer.transform.position;
            transform.position = new Vector3(p.x, transform.position.y, p.z);
        }
    }
}
