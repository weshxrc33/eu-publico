// Dll : Assembly-CSharp.dll
// Namespace: GAudio.Tools
public static class AudioDebugHelper // TypeDefIndex: 982
{

	// Fields
	public static Action<AudioLogMessage> ConsoleCallback; // 0x0
	private static Dictionary<GameObject, string> m_DisplayNameMap; // 0x8

	// Properties
	public static bool ShouldLog { get; }

	// Methods

	// RVA: 0x16C73FC Offset: 0x16C73FC VA: 0x16C73FC
	public static bool get_ShouldLog() { }

	// RVA: 0x16C7404 Offset: 0x16C7404 VA: 0x16C7404
	public static void LogAudioClip(AudioAction action, AudioClip clip, string message = "") { }

	// RVA: 0x16C75EC Offset: 0x16C75EC VA: 0x16C75EC
	public static void LogMultiSound(AudioAction action, ResourceID soundID, bool result) { }

	// RVA: 0x16C76C8 Offset: 0x16C76C8 VA: 0x16C76C8
	public static void LogSound(AudioAction action, ResourceID soundID, GameObject emitter, uint playingID = 0, PlaySoundResult result = 0) { }

	// RVA: 0x16C7818 Offset: 0x16C7818 VA: 0x16C7818
	public static void LogMusic(AudioAction action, AudioResource musicRes, string message = "") { }

	// RVA: 0x16C78D4 Offset: 0x16C78D4 VA: 0x16C78D4
	public static void LogVoice(AudioAction action, ResourceID voiceID, GameObject emitter, string message = "") { }

	// RVA: 0x16C79A4 Offset: 0x16C79A4 VA: 0x16C79A4
	public static void LogState(string stateGroupName, string stateName, EAudioEngineType engine) { }

	// RVA: 0x16C7A58 Offset: 0x16C7A58 VA: 0x16C7A58
	public static void LogSwitch(string switchGroupName, string switchName, GameObject target, EAudioEngineType engine) { }

	// RVA: 0x16C7B0C Offset: 0x16C7B0C VA: 0x16C7B0C
	public static void LogParameter(string paramName, float value) { }

	// RVA: 0x16C7BE0 Offset: 0x16C7BE0 VA: 0x16C7BE0
	public static void LogSnapshot(AudioAction action, AudioMixerSnapshot snapshot) { }

	// RVA: 0x16C7528 Offset: 0x16C7528 VA: 0x16C7528
	private static void AddLogEntry(AudioLogVerbosity verbosity, EAudioEngineType engine, AudioObjectType objectType, AudioAction action, string objectName, Object context, string message = "") { }

	// RVA: 0x16C7C60 Offset: 0x16C7C60 VA: 0x16C7C60
	public static void RegisterDisplayedName(GameObject gameObject, string name) { }

	// RVA: 0x16C7D0C Offset: 0x16C7D0C VA: 0x16C7D0C
	public static string GetDisplayedName(GameObject gameObject) { }

	// RVA: 0x16C7DF8 Offset: 0x16C7DF8 VA: 0x16C7DF8
	private static void .cctor() { }
}
