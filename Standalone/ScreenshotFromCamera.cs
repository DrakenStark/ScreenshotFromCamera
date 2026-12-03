using UnityEditor;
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

    #region Unity Editor
#if !COMPILER_UDONSHARP && UNITY_EDITOR

    #region Custom Inspector
    [CustomEditor(typeof(ScreenshotFromCamera)), CanEditMultipleObjects]
    public class ScreenshotFromCameraEditor : Editor
    {
        ScreenshotFromCamera targetScript = null;

        //SerializedProperty _outputFolder;
        SerializedProperty _targetCamera;
        SerializedProperty _resolution;
        SerializedProperty _ignoreSkybox;

        public void OnEnable()
        {
            targetScript = (ScreenshotFromCamera)target;

            //_outputFolder = serializedObject.FindProperty(targetScript.OutputFolderName);
            _targetCamera = serializedObject.FindProperty(targetScript.TargetCameraName);
            _resolution = serializedObject.FindProperty(targetScript.ResolutionName);
            _ignoreSkybox = serializedObject.FindProperty(targetScript.IgnoreSkyboxName);

            bool changeMade = false;
            string scriptPath = AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(targetScript));

            int lastSlash = scriptPath.LastIndexOf('/');
            string scriptFolder = lastSlash >= 0 ? scriptPath.Substring(0, lastSlash) : "Assets";

            //Default Screenshot Folder
            /*if (_outputFolder.objectReferenceValue == null)
            {
                _outputFolder.objectReferenceValue = AssetDatabase.LoadAssetAtPath<DefaultAsset>(scriptFolder);
                changeMade = true;
            }*/

            if (_targetCamera.objectReferenceValue == null)
            {
                _targetCamera.objectReferenceValue = targetScript.gameObject.GetComponent<Camera>();
                changeMade = true;
            }

            //Get a list of all files within the path of this script, hopefully finding the included RenderTexture.
            /*if (_targetRenderTexture.objectReferenceValue == null)
            {
                //There is a RenderTexture within the same folder as the scriptFolder and it is not being found successfully here.
                string[] foundGuids = AssetDatabase.FindAssets("t:RenderTexture", new[] { scriptFolder + "/" });
                for (int i = 0; i < foundGuids.Length; i++)
                {
                    _targetRenderTexture.objectReferenceValue = AssetDatabase.LoadAssetAtPath<RenderTexture>(AssetDatabase.GUIDToAssetPath(foundGuids[i]));
                    if (_targetRenderTexture.objectReferenceValue != null)
                    {
                        changeMade = true;
                        break;
                    }
                }
            }*/

            if (changeMade)
            {
                EditorUtility.SetDirty(targetScript);
                serializedObject.ApplyModifiedProperties();
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Render to PNG"))
            {
                try
                {
                    //Immediately prompt for a save location of the screenshot PNG.
                    string saveLocation = EditorUtility.SaveFilePanel("Save Screenshot from Camera as PNG", "", 
                        targetScript.name + " Screenshot " + System.DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png", "png");

                    //Check if the save was cancelled, if so do not proceed from here.
                    if (string.IsNullOrEmpty(saveLocation)) { return; }

                    //Preserve any prior active RenderTexture to be restored after the screenshot is saved.
                    RenderTexture previousActiveRT = RenderTexture.active;

                    //Create a new RenderTexture internally for ease of use.
                    RenderTextureDescriptor RenderTextureMold = new RenderTextureDescriptor();
                    RenderTextureMold.width = _resolution.vector2IntValue.x > 0 ? _resolution.vector2IntValue.x : 3840;
                    RenderTextureMold.height = _resolution.vector2IntValue.y > 0 ? _resolution.vector2IntValue.y : 2160;
                    RenderTextureMold.depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.D32_SFloat_S8_UInt;
                    RenderTextureMold.colorFormat = RenderTextureFormat.ARGB32;
                    RenderTextureMold.graphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB;
                    RenderTextureMold.volumeDepth = 1;
                    RenderTextureMold.msaaSamples = 8;
                    RenderTextureMold.dimension = UnityEngine.Rendering.TextureDimension.Tex2D;
                    RenderTexture _tempRenderTexture = new RenderTexture(RenderTextureMold);
                    _tempRenderTexture.Create();

                    //Preserve and then set TargetCamera configuration.
                    RenderTexture originalTargetTexture = ((Camera)_targetCamera.objectReferenceValue).targetTexture ? ((Camera)_targetCamera.objectReferenceValue).targetTexture : null;
                    ((Camera)_targetCamera.objectReferenceValue).targetTexture = _tempRenderTexture;
                    CameraClearFlags originalClearFlags = ((Camera)_targetCamera.objectReferenceValue).clearFlags;
                    if (_ignoreSkybox.boolValue) { ((Camera)_targetCamera.objectReferenceValue).clearFlags = CameraClearFlags.Nothing; }

                    //Set the new RenderTexture as active and then begin the render from the TargetCamera.
                    RenderTexture.active = _tempRenderTexture;
                    ((Camera)_targetCamera.objectReferenceValue).Render();

                    //Copy over the current frame of the RenderTexture into a new Texture2D.
                    Texture2D newTexture2D = new Texture2D(_tempRenderTexture.width, _tempRenderTexture.height, TextureFormat.RGBA32, false);
                    newTexture2D.ReadPixels(new Rect(0, 0, _tempRenderTexture.width, _tempRenderTexture.height), 0, 0);
                    newTexture2D.Apply();

                    //Use the Texture2D to create the PNG file.
                    byte[] png = newTexture2D.EncodeToPNG();
                    //string newFilename = AssetDatabase.GetAssetPath((DefaultAsset)_outputFolder.objectReferenceValue) + "/" + targetScript.name + " Screenshot " + System.DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png";
                    System.IO.File.WriteAllBytes(saveLocation, png);

                    //Restore previous values.
                    ((Camera)_targetCamera.objectReferenceValue).targetTexture = originalTargetTexture;
                    ((Camera)_targetCamera.objectReferenceValue).clearFlags = originalClearFlags;
                    RenderTexture.active = previousActiveRT;

                    //Cleanup after the process completes.
                    _tempRenderTexture.Release();
                    DestroyImmediate(_tempRenderTexture);
                    DestroyImmediate(newTexture2D);
                    AssetDatabase.Refresh();

                    //Debug.LogWarning("Saved RenderTexture to: " + saveLocation);
                }
                catch (System.Exception err)
                {
                    Debug.LogError(targetScript.name + ": Error encountered within the PNG creation process.\n" + err.Message, targetScript.gameObject);
                }
            }
        }
    }
    #endregion

    #region Remove On Build
    [InitializeOnLoad]
    public class RenderTextureToPNGBuildDetect : Object, UnityEditor.Build.IProcessSceneWithReport
    {
        //Regardless of multiple copies in the scene, On Build and Mode change, this should in theory only be run once.
        //Go through everything that needs to be done in either in this class without worrying about doubled effort.

        //Detect Build before entering Play Mode
        static RenderTextureToPNGBuildDetect()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            //Changes will persist after exiting Play mode.
            /*if (state == PlayModeStateChange.ExitingEditMode)
            {
                //Debug.LogWarning("Play Build Process Detected!");
            }*/

            //Changes will revert after exiting Play mode.
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                _finalizeForBuild();
            }
        }

        //Detect Build when not entering Play Mode
        public int callbackOrder => 0; //Lets Unity know that, during a build, this script will care where it falls in the order of scripts to run.
        //public int callbackOrder { get; } //Lets Unity know that, during a build, this script will not care where it falls in the order of scripts to run.
        public void OnProcessScene(UnityEngine.SceneManagement.Scene scene, UnityEditor.Build.Reporting.BuildReport report)
        {
            if (!Application.isPlaying)
            {
                //Debug.LogWarning("Non-Play Build Process Detected!");
                _finalizeForBuild();
            }
        }

        //Code to run in either Build case
        public static void _finalizeForBuild()
        {
            //Debug.LogWarning("Build Prep Started!");

            //Create screenshot with a camera viewing the ReviewLocation.
            ScreenshotFromCamera[] allRenderTextureToPNGs = FindObjectsOfType<ScreenshotFromCamera>();
            for (int script = 0; script < allRenderTextureToPNGs.Length; script++)
            {
                try
                {
                    //Destroy the Entry Collider MeshRenderer
                    DestroyImmediate(allRenderTextureToPNGs[script]);

                    if (!Application.isPlaying)
                    {
                        EditorUtility.SetDirty(allRenderTextureToPNGs[script]);
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogException(ex, allRenderTextureToPNGs[script].gameObject);
                }
            }

            //Update the AssetDatabase so the new screenshot file(s) can be recognized.
            //Resources.UnloadUnusedAssets();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            //Debug.LogWarning("Build Prep Finished!");
        }
    }
    #endregion

#endif
    #endregion
}
