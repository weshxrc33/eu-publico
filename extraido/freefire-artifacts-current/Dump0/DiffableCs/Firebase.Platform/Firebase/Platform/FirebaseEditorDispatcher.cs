// Dll : Firebase.Platform.dll
// Namespace: Firebase.Platform
internal sealed class FirebaseEditorDispatcher // TypeDefIndex: 44353
{

	// Properties
	private static Type EditorApplicationType { get; }
	public static bool EditorIsPlaying { get; }
	public static bool EditorIsPlayingOrWillChangePlaymode { get; }

	// Methods

	// RVA: 0x7844084 Offset: 0x7844084 VA: 0x7844084
	private static Type get_EditorApplicationType() { }

	// RVA: 0x7841B20 Offset: 0x7841B20 VA: 0x7841B20
	public static bool get_EditorIsPlaying() { }

	// RVA: 0x7844124 Offset: 0x7844124 VA: 0x7844124
	public static bool get_EditorIsPlayingOrWillChangePlaymode() { }

	// RVA: 0x7842238 Offset: 0x7842238 VA: 0x7842238
	public static void StartEditorUpdate() { }

	// RVA: 0x78444F0 Offset: 0x78444F0 VA: 0x78444F0
	public static void StopEditorUpdate() { }

	// RVA: 0x7844688 Offset: 0x7844688 VA: 0x7844688
	public static void Update() { }

	// RVA: 0x7841CE4 Offset: 0x7841CE4 VA: 0x7841CE4
	public static void ListenToPlayState(bool start = true) { }

	// RVA: 0x784474C Offset: 0x784474C VA: 0x784474C
	private static void PlayModeStateChanged() { }

	// RVA: -1 Offset: -1
	private static void PlayModeStateChangedWithArg<T>(T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794D974 Offset: 0x794D974 VA: 0x794D974
	|-FirebaseEditorDispatcher.PlayModeStateChangedWithArg<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x78442E8 Offset: 0x78442E8 VA: 0x78442E8
	private static void AddRemoveCallbackToField(FieldInfo eventField, Action callback, object target, bool add = true, string errorMessage) { }
}
