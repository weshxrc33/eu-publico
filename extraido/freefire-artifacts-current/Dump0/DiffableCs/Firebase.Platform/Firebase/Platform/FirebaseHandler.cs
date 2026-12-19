// Dll : Firebase.Platform.dll
// Namespace: Firebase.Platform
internal sealed class FirebaseHandler // TypeDefIndex: 44348
{

	// Fields
	private static FirebaseMonoBehaviour firebaseMonoBehaviour; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static IFirebaseAppUtils <AppUtils>k__BackingField; // 0x8
	private static int tickCount; // 0x10
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Dispatcher <ThreadDispatcher>k__BackingField; // 0x18
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <IsPlayMode>k__BackingField; // 0x10
	private static FirebaseHandler firebaseHandler; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private EventHandler<EventArgs> Updated; // 0x18
	internal Action UpdatedEventWrapper; // 0x20
	[DebuggerBrowsable]
	[CompilerGenerated]
	private EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs> ApplicationFocusChanged; // 0x28

	// Properties
	public static IFirebaseAppUtils AppUtils { get; set; }
	public static int TickCount { get; }
	private static Dispatcher ThreadDispatcher { get; set; }
	public bool IsPlayMode { get; set; }
	internal static FirebaseHandler DefaultInstance { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x78416B0 Offset: 0x78416B0 VA: 0x78416B0
	public static IFirebaseAppUtils get_AppUtils() { }

	[CompilerGenerated]
	// RVA: 0x784172C Offset: 0x784172C VA: 0x784172C
	private static void set_AppUtils(IFirebaseAppUtils value) { }

	// RVA: 0x7841798 Offset: 0x7841798 VA: 0x7841798
	public static int get_TickCount() { }

	[CompilerGenerated]
	// RVA: 0x7841814 Offset: 0x7841814 VA: 0x7841814
	private static Dispatcher get_ThreadDispatcher() { }

	[CompilerGenerated]
	// RVA: 0x7841890 Offset: 0x7841890 VA: 0x7841890
	private static void set_ThreadDispatcher(Dispatcher value) { }

	[CompilerGenerated]
	// RVA: 0x78418FC Offset: 0x78418FC VA: 0x78418FC
	public bool get_IsPlayMode() { }

	[CompilerGenerated]
	// RVA: 0x7841904 Offset: 0x7841904 VA: 0x7841904
	public void set_IsPlayMode(bool value) { }

	// RVA: 0x784190C Offset: 0x784190C VA: 0x784190C
	private static void .cctor() { }

	// RVA: 0x7841A5C Offset: 0x7841A5C VA: 0x7841A5C
	private void .ctor() { }

	// RVA: 0x7842094 Offset: 0x7842094 VA: 0x7842094
	internal void StartMonoBehaviour() { }

	// RVA: 0x78423E4 Offset: 0x78423E4 VA: 0x78423E4
	internal void StopMonoBehaviour() { }

	// RVA: -1 Offset: -1
	public static TResult RunOnMainThread<TResult>(Func<TResult> f) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794D97C Offset: 0x794D97C VA: 0x794D97C
	|-FirebaseHandler.RunOnMainThread<bool>
	|
	|-RVA: 0x794DB1C Offset: 0x794DB1C VA: 0x794DB1C
	|-FirebaseHandler.RunOnMainThread<object>
	|
	|-RVA: 0x794DCBC Offset: 0x794DCBC VA: 0x794DCBC
	|-FirebaseHandler.RunOnMainThread<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> RunOnMainThreadAsync<TResult>(Func<TResult> f) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794DF60 Offset: 0x794DF60 VA: 0x794DF60
	|-FirebaseHandler.RunOnMainThreadAsync<bool>
	|
	|-RVA: 0x794E0F4 Offset: 0x794E0F4 VA: 0x794E0F4
	|-FirebaseHandler.RunOnMainThreadAsync<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x78425D4 Offset: 0x78425D4 VA: 0x78425D4
	internal static FirebaseHandler get_DefaultInstance() { }

	// RVA: 0x7842650 Offset: 0x7842650 VA: 0x7842650
	internal static void CreatePartialOnMainThread(IFirebaseAppUtils appUtils) { }

	// RVA: 0x78427A0 Offset: 0x78427A0 VA: 0x78427A0
	internal static void Create(IFirebaseAppUtils appUtils) { }

	// RVA: 0x7842828 Offset: 0x7842828 VA: 0x7842828
	internal void Update() { }

	// RVA: 0x7842AAC Offset: 0x7842AAC VA: 0x7842AAC
	internal void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x7842C34 Offset: 0x7842C34 VA: 0x7842C34
	internal static void OnMonoBehaviourDestroyed(FirebaseMonoBehaviour behaviour) { }

	[CompilerGenerated]
	// RVA: 0x7842D40 Offset: 0x7842D40 VA: 0x7842D40
	private void <Update>b__36_0() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
internal class ApplicationFocusChangedEventArgs : EventArgs // TypeDefIndex: 44345
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <HasFocus>k__BackingField; // 0x10

	// Properties
	public bool HasFocus { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7842D6C Offset: 0x7842D6C VA: 0x7842D6C
	public void set_HasFocus(bool value) { }

	// RVA: 0x7842BAC Offset: 0x7842BAC VA: 0x7842BAC
	public void .ctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44346
{

	// Fields
	public static readonly FirebaseHandler.<>c <>9; // 0x0
	public static Func<bool> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x7842D74 Offset: 0x7842D74 VA: 0x7842D74
	private static void .cctor() { }

	// RVA: 0x7842DD8 Offset: 0x7842DD8 VA: 0x7842DD8
	public void .ctor() { }

	// RVA: 0x7842DE0 Offset: 0x7842DE0 VA: 0x7842DE0
	internal bool <StopMonoBehaviour>b__19_0() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 44347
{

	// Fields
	public IFirebaseAppUtils appUtils; // 0x10

	// Methods

	// RVA: 0x7842798 Offset: 0x7842798 VA: 0x7842798
	public void .ctor() { }

	// RVA: 0x7842FA4 Offset: 0x7842FA4 VA: 0x7842FA4
	internal void <CreatePartialOnMainThread>b__0() { }
}
