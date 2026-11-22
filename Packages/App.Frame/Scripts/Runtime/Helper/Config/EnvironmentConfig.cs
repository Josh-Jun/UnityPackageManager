/* *
 * ===============================================
 * author      : Josh@win
 * e-mail      : shijun_z@163.com
 * create time : 2026年3月16 14:51
 * function    : 
 * ===============================================
 * */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace  App.Runtime.Helper
{
    [CreateAssetMenu(fileName = "EnvironmentConfig", menuName = "App/EnvironmentConfig")]
    [Serializable]
    public class EnvironmentConfig : ScriptableObject
    {
        [HideInInspector] public DevelopmentEnvironment Test;
        [HideInInspector] public DevelopmentEnvironment Sandbox;
        [HideInInspector] public DevelopmentEnvironment Release;
        [HideInInspector] public DevelopmentEnvironment Local;
        
        [HideInInspector] public string KeyaliasName;
        [HideInInspector] public string KeystorePass;
        [HideInInspector] public string KeyaliasPass;
        
        [HideInInspector] public Vector2 GameResolution;
    }
    
    [Serializable]
    public class DevelopmentEnvironment
    {
        public string HttpServer;
        public string SocketServer;
        public string CdnServer;
        public int SocketPort;
    }
    
    #if UNITY_EDITOR
    [CustomEditor(typeof(EnvironmentConfig))]
    public class EnvironmentConfigEditor : Editor
    {
        private int _selectedTab;
        private readonly string[] _tabNames = { "Test", "Sandbox", "Release", "Local" };
        private EnvironmentConfig targetComponent;
        
        private void OnEnable()
        {
            targetComponent = target as EnvironmentConfig;
        }
        private Texture2D _boxBgTex;
        private GUIStyle _customBoxStyle;
        private GUIStyle _boldLabel;
        private GUIStyle _titleLabel;
        
        private void InitStyle()
        {
            _boldLabel ??= new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = Color.green }
            };
            _titleLabel ??= new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = Color.yellow }
            };

            if (_customBoxStyle != null) return;
            _boxBgTex = new Texture2D(1, 1);
            _boxBgTex.SetPixel(0,0, new Color(Color.gray.r,Color.gray.g,Color.gray.b,0.4f));
            _boxBgTex.Apply();

            _customBoxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = _boxBgTex }
            };
        }

        private bool showPassword = false;
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            InitStyle();
            
            serializedObject.Update();
            EditorGUILayout.LabelField("[Runtime]", _titleLabel);
            EditorGUILayout.BeginVertical(_customBoxStyle);
            EditorGUILayout.LabelField("[Environment]", _boldLabel);
            _selectedTab = GUILayout.Toolbar(_selectedTab, _tabNames);
            var text = _tabNames[_selectedTab];
            switch (_selectedTab)
            {
                case 0:
                    targetComponent.Test.HttpServer = EditorGUILayout.TextField($"{text} => HttpServer", targetComponent.Test.HttpServer);
                    targetComponent.Test.SocketServer = EditorGUILayout.TextField($"{text} => SocketServer", targetComponent.Test.SocketServer);
                    targetComponent.Test.CdnServer = EditorGUILayout.TextField($"{text} => CdnServer", targetComponent.Test.CdnServer);
                    targetComponent.Test.SocketPort = EditorGUILayout.IntField($"{text} => SocketPort", targetComponent.Test.SocketPort);
                    break;
                case 1:
                    
                    targetComponent.Sandbox.HttpServer = EditorGUILayout.TextField($"{text} => HttpServer", targetComponent.Sandbox.HttpServer);
                    targetComponent.Sandbox.SocketServer = EditorGUILayout.TextField($"{text} => SocketServer", targetComponent.Sandbox.SocketServer);
                    targetComponent.Sandbox.CdnServer = EditorGUILayout.TextField($"{text} => CdnServer", targetComponent.Sandbox.CdnServer);
                    targetComponent.Sandbox.SocketPort = EditorGUILayout.IntField($"{text} => SocketPort", targetComponent.Sandbox.SocketPort);
                    break;
                case 2:
                    
                    targetComponent.Release.HttpServer = EditorGUILayout.TextField($"{text} => HttpServer", targetComponent.Release.HttpServer);
                    targetComponent.Release.SocketServer = EditorGUILayout.TextField($"{text} => SocketServer", targetComponent.Release.SocketServer);
                    targetComponent.Release.CdnServer = EditorGUILayout.TextField($"{text} => CdnServer", targetComponent.Release.CdnServer);
                    targetComponent.Release.SocketPort = EditorGUILayout.IntField($"{text} => SocketPort", targetComponent.Release.SocketPort);
                    break;
                case 3:
                    
                    targetComponent.Local.HttpServer = EditorGUILayout.TextField($"{text} => HttpServer", targetComponent.Local.HttpServer);
                    targetComponent.Local.SocketServer = EditorGUILayout.TextField($"{text} => SocketServer", targetComponent.Local.SocketServer);
                    targetComponent.Local.CdnServer = EditorGUILayout.TextField($"{text} => CdnServer", targetComponent.Local.CdnServer);
                    targetComponent.Local.SocketPort = EditorGUILayout.IntField($"{text} => SocketPort", targetComponent.Local.SocketPort);
                    break;
            }
            EditorGUILayout.EndVertical();
            
            EditorGUILayout.LabelField("[Editor]", _titleLabel);
            EditorGUILayout.BeginVertical(_customBoxStyle);
            EditorGUILayout.LabelField("[Keystore]", _boldLabel);
            targetComponent.KeyaliasName = EditorGUILayout.TextField("KeyaliasName", targetComponent.KeyaliasName);

            if (showPassword)
            {
                targetComponent.KeystorePass = EditorGUILayout.TextField("KeystorePass", targetComponent.KeystorePass);
                targetComponent.KeyaliasPass = EditorGUILayout.TextField("KeyaliasPass", targetComponent.KeyaliasPass);
            }
            else
            {
                targetComponent.KeystorePass = EditorGUILayout.PasswordField("KeystorePass", targetComponent.KeystorePass);
                targetComponent.KeyaliasPass = EditorGUILayout.PasswordField("KeyaliasPass", targetComponent.KeyaliasPass);
            }
            
            showPassword = EditorGUILayout.Toggle("Show Password", showPassword);

            EditorGUILayout.EndVertical();
            
            EditorGUILayout.BeginVertical(_customBoxStyle);
            EditorGUILayout.LabelField("[Game View]", _boldLabel);
            
            var oldLabelW = EditorGUIUtility.labelWidth;
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Resolution", GUILayout.Width(oldLabelW));
            EditorGUILayout.LabelField("W", GUILayout.Width(12));
            var x = EditorGUILayout.FloatField(targetComponent.GameResolution.x, GUILayout.MinWidth(80));
            EditorGUILayout.LabelField("H", GUILayout.Width(12));
            var y = EditorGUILayout.FloatField(targetComponent.GameResolution.y, GUILayout.MinWidth(80));
            targetComponent.GameResolution = new Vector2(x, y);
            EditorGUILayout.EndHorizontal();
            
            EditorGUIUtility.labelWidth = oldLabelW;
            
            EditorGUILayout.EndVertical();
            
            serializedObject.ApplyModifiedProperties();
        }
    }
    #endif
}
