// using UnityEngine;
// using UnityEditor;

// namespace FastMesh_Example
// {
//     [ExecuteInEditMode]
//     public class SceneViewText : MonoBehaviour
//     {
//         public bool isShow = true;
//         string text2 = "These 3D models, all created with \"Fast Mesh - 3D Asset Creation Tool\" (click)"; 
//         Color backgroundColor = Color.white;
//         Color textColor = Color.black; 
    
//         private void OnEnable()
//         {
//             SceneView.duringSceneGui += OnSceneGUI;
//         }
    
//         private void OnDisable()
//         {
//             SceneView.duringSceneGui -= OnSceneGUI;
//         }
    
//         private void OnSceneGUI(SceneView sceneView)
//         {
//             if (isShow == false) return;
            
//             Handles.BeginGUI();
//             GUIStyle style = new GUIStyle(GUI.skin.label);
//             style.alignment = TextAnchor.MiddleCenter;
//             style.fontSize = 20;
//             style.normal.textColor = textColor;
//             style.wordWrap = true;
    
//             float width = 420f;
//             float height = 50f;
//             float x = (sceneView.position.width - width) / 2f;
//             // float y = (sceneView.position.height - height) / 2f;
//             float y = 10f;
    
//             GUI.color = backgroundColor;
//             GUI.DrawTexture(new Rect(x - 10, y - 10, width + 20, height + 20), Texture2D.whiteTexture);
//             GUI.color = Color.white;
            
//             if (GUI.Button(new Rect(x, y, width, height), text2, style))
//             {
//                 Application.OpenURL("https://assetstore.unity.com/packages/slug/288711");
//             }
    
//             // GUILayout.BeginArea(new Rect(x, y, width, height));
//             // GUILayout.Label(text, style);
//             // GUILayout.EndArea();
//             Handles.EndGUI();
//         }
//     }
// }




using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FastMesh_Example
{
    // ExecuteAlways so it works in edit mode too
    [ExecuteAlways]
    public class SceneViewText : MonoBehaviour
    {
        [Tooltip("Show text in SceneView (Editor) and Game view (Play mode).")]
        public bool isShow = true;

        [TextArea(1,3)]
        public string text2 = "These 3D models, all created with \"Fast Mesh - 3D Asset Creation Tool\" (click)";

        public Color backgroundColor = Color.white;
        public Color textColor = Color.black;

#if UNITY_EDITOR
        private void OnEnable()
        {
            // subscribe to SceneView callback (editor only)
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (!isShow) return;

            Handles.BeginGUI();

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 20;
            style.normal.textColor = textColor;
            style.wordWrap = true;

            float width = 420f;
            float height = 50f;
            float x = (sceneView.position.width - width) / 2f;
            float y = 10f;

            // background
            Color prevGuiColor = GUI.color;
            GUI.color = backgroundColor;
            GUI.DrawTexture(new Rect(x - 10, y - 10, width + 20, height + 20), Texture2D.whiteTexture);
            GUI.color = prevGuiColor;

            // clickable label (behaves like a button)
            if (GUI.Button(new Rect(x, y, width, height), text2, style))
            {
                Application.OpenURL("https://assetstore.unity.com/packages/slug/288711");
            }

            Handles.EndGUI();
        }
#endif

        // Runtime / Play-mode fallback (Game view)
        private void OnGUI()
        {
            // only draw in Play mode (so edit-mode SceneView remains Editor-only)
            if (!Application.isPlaying) return;
            if (!isShow) return;

            GUIStyle style = new GUIStyle(GUI.skin.button);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 20;
            style.normal.textColor = textColor;
            style.wordWrap = true;

            float width = 420f;
            float height = 50f;
            float x = (Screen.width - width) / 2f;
            float y = 10f;

            // draw background using GUI.backgroundColor so button looks consistent
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = backgroundColor;
            if (GUI.Button(new Rect(x, y, width, height), text2, style))
            {
                Application.OpenURL("https://assetstore.unity.com/packages/slug/288711");
            }
            GUI.backgroundColor = prevBg;
        }
    }
}


