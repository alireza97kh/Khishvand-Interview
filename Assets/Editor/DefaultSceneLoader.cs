using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuildPipelineTools
{
[InitializeOnLoad]
public class DefaultSceneLoader
{
	private const string OriginalScenePathKey = "BuildPipelineTools_DefaultSceneLoader_OriginalScenePath";
	private const string EnabledKey           = "BuildPipelineTools_DefaultSceneLoader_Enabled";
	private const string DefaultSceneKey      = "BuildPipelineTools_DefaultSceneLoader_ScenePath";

	private static string LoginScenePath =>
		EditorPrefs.GetString(DefaultSceneKey, "");

	static DefaultSceneLoader()
	{
		if (IsEnabled())
			EditorApplication.playModeStateChanged += HandlePlayModeChanged;
	}

	private static void HandlePlayModeChanged(PlayModeStateChange state)
	{
		if (!IsEnabled()) return;

		switch (state)
		{
			case PlayModeStateChange.ExitingEditMode:
				string currentScenePath = SceneManager.GetActiveScene().path;
				SessionState.SetString(OriginalScenePathKey, currentScenePath);

				string loginScene = LoginScenePath;
				if (!string.IsNullOrEmpty(loginScene) && currentScenePath != loginScene)
				{
					if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
						EditorSceneManager.OpenScene(loginScene);
					else
						EditorApplication.isPlaying = false;
				}
				break;

			case PlayModeStateChange.EnteredEditMode:
				string originalScenePath = SessionState.GetString(OriginalScenePathKey, string.Empty);
				string login = LoginScenePath;

				if (!string.IsNullOrEmpty(originalScenePath) && originalScenePath != login)
				{
					EditorSceneManager.OpenScene(originalScenePath);
					SessionState.EraseString(OriginalScenePathKey);
				}
				break;
		}
	}

	public static bool IsEnabled()
		=> EditorPrefs.GetBool(EnabledKey, true);

	public static void SetEnabled(bool enabled)
	{
		EditorPrefs.SetBool(EnabledKey, enabled);
		EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
		if (enabled)
			EditorApplication.playModeStateChanged += HandlePlayModeChanged;
	}

	public static string GetDefaultScene() => EditorPrefs.GetString(DefaultSceneKey, "");
	public static void SetDefaultScene(string path) => EditorPrefs.SetString(DefaultSceneKey, path);
}

public class DefaultSceneLoaderSettings : EditorWindow
{
	[MenuItem("Tools/Build Pipeline/Default Scene Loader Settings")]
	public static void ShowWindow()
		=> GetWindow<DefaultSceneLoaderSettings>("Default Scene Loader");

	private void OnGUI()
	{
		GUILayout.Label("Default Scene Loader", EditorStyles.boldLabel);

		bool isEnabled    = DefaultSceneLoader.IsEnabled();
		bool newIsEnabled = EditorGUILayout.Toggle("Enable Default Scene Loader", isEnabled);
		if (newIsEnabled != isEnabled)
			DefaultSceneLoader.SetEnabled(newIsEnabled);

		EditorGUILayout.Space();
		GUILayout.Label("Default Play Mode Scene", EditorStyles.boldLabel);

		string current = DefaultSceneLoader.GetDefaultScene();
		EditorGUILayout.BeginHorizontal();
		string edited = EditorGUILayout.TextField(current);
		if (GUILayout.Button("Browse", GUILayout.Width(60)))
		{
			string picked = EditorUtility.OpenFilePanel("Select Scene", "Assets", "unity");
			if (!string.IsNullOrEmpty(picked))
			{
				// Convert absolute path to project-relative
				if (picked.StartsWith(Application.dataPath))
					picked = "Assets" + picked.Substring(Application.dataPath.Length);
				edited = picked;
			}
		}
		EditorGUILayout.EndHorizontal();

		if (edited != current)
			DefaultSceneLoader.SetDefaultScene(edited);

		if (string.IsNullOrEmpty(DefaultSceneLoader.GetDefaultScene()))
		{
			EditorGUILayout.HelpBox(
				"No default scene set. Enter a scene path or use Browse.",
				MessageType.Warning);
		}
		else
		{
			EditorGUILayout.HelpBox(
				"On Play, Unity will switch to this scene, then restore the original on exit.",
				MessageType.Info);
		}
	}
}
}
