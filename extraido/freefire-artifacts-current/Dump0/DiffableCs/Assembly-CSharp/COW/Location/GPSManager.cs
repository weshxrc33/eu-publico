// Dll : Assembly-CSharp.dll
// Namespace: COW.Location
public class GPSManager : MonoBehaviour // TypeDefIndex: 32497
{

	// Fields
	private static GPSManager _instance; // 0x0
	private static readonly int[] _GPSPermissions; // 0x8
	private bool m_IsLocating; // 0x20
	private List<Action<GPSLocationData>> m_SuccessCallbacks; // 0x28
	private List<Action<string>> m_ErrorCallbacks; // 0x30
	private Coroutine m_LocationCoroutine; // 0x38
	private GPSManager.LocationPermissionSnapshot m_LastPermissionSnapshot; // 0x40
	private bool m_HasPermissionSnapshot; // 0x50
	private const float TOTAL_LOCATION_TIMEOUT = 30;

	// Properties
	public static GPSManager Instance { get; }

	// Methods

	// RVA: 0x5624140 Offset: 0x5624140 VA: 0x5624140
	public static GPSManager get_Instance() { }

	// RVA: 0x5624334 Offset: 0x5624334 VA: 0x5624334
	private void Awake() { }

	// RVA: 0x5624514 Offset: 0x5624514 VA: 0x5624514
	public bool HasGPSPermission() { }

	// RVA: 0x5624720 Offset: 0x5624720 VA: 0x5624720
	public bool IsDeviceLocationServiceEnabled() { }

	// RVA: 0x56247F8 Offset: 0x56247F8 VA: 0x56247F8
	public bool HasLocationAccess() { }

	// RVA: 0x5624868 Offset: 0x5624868 VA: 0x5624868
	public GPSManager.LocationPermissionSnapshot GetLocationPermissionSnapshot() { }

	// RVA: 0x5624930 Offset: 0x5624930 VA: 0x5624930
	public bool ReportLocationPermission(bool force) { }

	// RVA: 0x5624A98 Offset: 0x5624A98 VA: 0x5624A98
	public void RequestLocationAccess(Action<GPSManager.LocationServiceStatus> callback) { }

	// RVA: 0x5624C60 Offset: 0x5624C60 VA: 0x5624C60
	private void ShowDeviceLocationServicesPrompt() { }

	// RVA: 0x56255FC Offset: 0x56255FC VA: 0x56255FC
	private void ShowAppLocationPermissionSettingsPrompt() { }

	// RVA: 0x562589C Offset: 0x562589C VA: 0x562589C
	public void UpdateGPSPermissions(Action<bool> callback) { }

	// RVA: 0x5624F88 Offset: 0x5624F88 VA: 0x5624F88
	private void RequestAppLocationPermission(Action<bool> callback) { }

	// RVA: 0x5625A48 Offset: 0x5625A48 VA: 0x5625A48
	public void RequestSingleLocation(Action<GPSLocationData> onSuccess, Action<string> onError) { }

	// RVA: 0x5625FD0 Offset: 0x5625FD0 VA: 0x5625FD0
	public void StopLocation() { }

	[IteratorStateMachine]
	// RVA: 0x5625F28 Offset: 0x5625F28 VA: 0x5625F28
	private IEnumerator StartLocationCoroutine() { }

	// RVA: 0x56261B8 Offset: 0x56261B8 VA: 0x56261B8
	private void NotifyAllCallbacks(GPSLocationData data, string error) { }

	// RVA: 0x5626A34 Offset: 0x5626A34 VA: 0x5626A34
	private void OnDestroy() { }

	// RVA: 0x5626B78 Offset: 0x5626B78 VA: 0x5626B78
	public void .ctor() { }

	// RVA: 0x5626C58 Offset: 0x5626C58 VA: 0x5626C58
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LocationServiceStatus // TypeDefIndex: 32489
{

	// Fields
	public int value__; // 0x0
	public const GPSManager.LocationServiceStatus Granted = 0;
	public const GPSManager.LocationServiceStatus Denied = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct LocationPermissionSnapshot // TypeDefIndex: 32490
{

	// Fields
	public string platform; // 0x0
	public int system_result; // 0x8
	public int app_result; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 32491
{

	// Fields
	public GPSManager <>4__this; // 0x10
	public Action<GPSManager.LocationServiceStatus> callback; // 0x18

	// Methods

	// RVA: 0x5624C58 Offset: 0x5624C58 VA: 0x5624C58
	public void .ctor() { }

	// RVA: 0x5626D88 Offset: 0x5626D88 VA: 0x5626D88
	internal void <RequestLocationAccess>b__0(bool granted) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 32492
{

	// Fields
	public bool canGotoDeviceLocationSettings; // 0x10
	public UICommonCountDownBoxController ctrl; // 0x18

	// Methods

	// RVA: 0x56255F4 Offset: 0x56255F4 VA: 0x56255F4
	public void .ctor() { }

	// RVA: 0x5626E4C Offset: 0x5626E4C VA: 0x5626E4C
	internal void <ShowDeviceLocationServicesPrompt>b__0() { }

	// RVA: 0x5626F1C Offset: 0x5626F1C VA: 0x5626F1C
	internal void <ShowDeviceLocationServicesPrompt>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 32493
{

	// Fields
	public UICommonCountDownBoxController ctrl; // 0x10

	// Methods

	// RVA: 0x5625894 Offset: 0x5625894 VA: 0x5625894
	public void .ctor() { }

	// RVA: 0x5626F38 Offset: 0x5626F38 VA: 0x5626F38
	internal void <ShowAppLocationPermissionSettingsPrompt>b__0() { }

	// RVA: 0x5626FC8 Offset: 0x5626FC8 VA: 0x5626FC8
	internal void <ShowAppLocationPermissionSettingsPrompt>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 32494
{

	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x56259F8 Offset: 0x56259F8 VA: 0x56259F8
	public void .ctor() { }

	// RVA: 0x5626FE4 Offset: 0x5626FE4 VA: 0x5626FE4
	internal void <UpdateGPSPermissions>b__0(bool hasPermission) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 32495
{

	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x5625A00 Offset: 0x5625A00 VA: 0x5625A00
	public void .ctor() { }

	// RVA: 0x5627128 Offset: 0x5627128 VA: 0x5627128
	internal void <RequestAppLocationPermission>b__0(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLocationCoroutine>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32496
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GPSManager <>4__this; // 0x20
	private float <startTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x562618C Offset: 0x562618C VA: 0x562618C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5627528 Offset: 0x5627528 VA: 0x5627528 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x562752C Offset: 0x562752C VA: 0x562752C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x56278E0 Offset: 0x56278E0 VA: 0x56278E0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x56278E8 Offset: 0x56278E8 VA: 0x56278E8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5627928 Offset: 0x5627928 VA: 0x5627928 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
