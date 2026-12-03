using UnityEngine;

namespace DrakenStark
{
    #region Component
    public class ScreenshotFromCamera : MonoBehaviour
    {
        //[SerializeField] private DefaultAsset _outputFolder = null;
        [Header("Screenshot Config")]
        [Tooltip("If placed on a GameObject with a Camera, this will automatically be set to it for ease of use.\nAny camera can be used for this if what it already sees is what you want a screenshot of. \nAll original camera settings should be preserved after taking a screenshot.")]
        [SerializeField] private Camera _camera = null;

        [Tooltip("This will be the size of the screenshot, the width and height respectfully.")]
        [SerializeField] private Vector2Int _resolution = new Vector2Int(3840, 2160);

        [Header("Optional")]
        [Tooltip("Use this for taking screenshots with transparancy wherever the Skybox would have been seen.\nIdeal for making stickers with posed avatars.")]
        [SerializeField] private bool _ignoreSkybox = false;


        #region EditorOnlyVariableManagement
#if !COMPILER_UDONSHARP && UNITY_EDITOR

        //public string OutputFolderName => nameof(_outputFolder);
        //public DefaultAsset OutputFolder { set { _outputFolder = value; } get => _outputFolder; }
        public string TargetCameraName => nameof(_camera);
        public Camera TargetCamera { set { _camera = value; } get => _camera; }
        public string ResolutionName => nameof(_resolution);
        public Vector2Int Resolution { set { _resolution = value; } get => _resolution; }
        public string IgnoreSkyboxName => nameof(_ignoreSkybox);
        public bool IgnoreSkybox { set { _ignoreSkybox = value; } get => _ignoreSkybox; }

#endif
        #endregion
    }
    #endregion
}
