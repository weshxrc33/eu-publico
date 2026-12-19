// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudVehicleStatsController : UIBaseController // TypeDefIndex: 22263
{

	// Fields
	private UIHudVehicleStatsView m_View; // 0xB0
	private Vehicle m_Vehicle; // 0xB8
	private const int SPEED_SAMPLE_COUNT = 10;
	private const int HORSE_SPEED_SAMPLE_COUNT = 15;
	private const int HORSE_SPEED_DELAY_FRAMES = 3;
	private float m_SpeedSum; // 0xC0
	private Queue<float> m_Speeds; // 0xC8
	private MutableString mLabelBuilder; // 0xD0
	private int mLastSpeed; // 0xD8
	private int m_HorsePendingFrames; // 0xDC
	private float eulerPerKm; // 0xE0
	private float zRotation; // 0xE4
	private Vector3 m_InitPosition; // 0xE8
	private Vector3 m_SpeedModeDriverPosition; // 0xF4
	private uint m_CurrentVehicleChipDataID; // 0x100
	private UIClickMask m_chipDescClickMask; // 0x108
	private HPJELKMOJNF m_VehicleSubType; // 0x110
	private UIClickMask m_LimitTimeClickMask; // 0x118
	private MutableString m_LimitTimeStr; // 0x120
	private Color m_LimitTimeHintColor; // 0x128
	private int m_CurrentLimitTime; // 0x138
	private float m_NextTimeHitVfxTime; // 0x13C
	private bool m_InitShowLockMoveStr; // 0x140

	// Properties
	private bool IsHelicopter { get; }
	private bool IsMountableAnimal { get; }

	// Methods

	// RVA: 0x39E28A4 Offset: 0x39E28A4 VA: 0x39E28A4
	private bool get_IsHelicopter() { }

	// RVA: 0x39E2904 Offset: 0x39E2904 VA: 0x39E2904
	private bool get_IsMountableAnimal() { }

	// RVA: 0x39E2964 Offset: 0x39E2964 VA: 0x39E2964
	public static ResourceID GetResourceID() { }

	// RVA: 0x39E2A08 Offset: 0x39E2A08 VA: 0x39E2A08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39E2CD4 Offset: 0x39E2CD4 VA: 0x39E2CD4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39E3724 Offset: 0x39E3724 VA: 0x39E3724 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39E34A4 Offset: 0x39E34A4 VA: 0x39E34A4
	private void ShowHPNode(bool isDriver) { }

	// RVA: 0x39E3C8C Offset: 0x39E3C8C VA: 0x39E3C8C
	private void OnHPChanged(Vehicle ctx) { }

	// RVA: 0x39E42F8 Offset: 0x39E42F8 VA: 0x39E42F8
	private void RefreshHud(bool isDriver) { }

	// RVA: 0x39E44B0 Offset: 0x39E44B0 VA: 0x39E44B0
	private void OnPlayerGetOn(Player player) { }

	[IteratorStateMachine]
	// RVA: 0x39E45C4 Offset: 0x39E45C4 VA: 0x39E45C4
	private IEnumerator ShowHelicopterVFX() { }

	// RVA: 0x39E4678 Offset: 0x39E4678 VA: 0x39E4678
	public void OnHitIceWall(bool isForward) { }

	[IteratorStateMachine]
	// RVA: 0x39E481C Offset: 0x39E481C VA: 0x39E481C
	private IEnumerator CloseFrontEffect() { }

	[IteratorStateMachine]
	// RVA: 0x39E48D0 Offset: 0x39E48D0 VA: 0x39E48D0
	private IEnumerator CloseBackEffect() { }

	// RVA: 0x39E4984 Offset: 0x39E4984 VA: 0x39E4984
	public void OnGetOn(uint playerId) { }

	[IDTag(1)]
	// RVA: 0x39E4B3C Offset: 0x39E4B3C VA: 0x39E4B3C
	internal void OnObserverGetOn(PlayerGetOnVehicleContext ctx) { }

	[IDTag(0)]
	// RVA: 0x39E4BB8 Offset: 0x39E4BB8 VA: 0x39E4BB8
	internal void OnObserverGetOn(Player player) { }

	// RVA: 0x39E4CB0 Offset: 0x39E4CB0 VA: 0x39E4CB0
	private void OnObserverGetOff(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x39E4E08 Offset: 0x39E4E08 VA: 0x39E4E08
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x39E4FB0 Offset: 0x39E4FB0 VA: 0x39E4FB0
	private void Update() { }

	// RVA: 0x39E50A4 Offset: 0x39E50A4 VA: 0x39E50A4
	private void UpdateSpeed() { }

	// RVA: 0x39E5648 Offset: 0x39E5648 VA: 0x39E5648
	private void UpdateLimitTime() { }

	// RVA: 0x39E5998 Offset: 0x39E5998 VA: 0x39E5998
	private void ApplyDisplayedSpeed(int intSpeed) { }

	// RVA: 0x39E5AC0 Offset: 0x39E5AC0 VA: 0x39E5AC0
	private void UpdateSpeedPointer(int speed) { }

	// RVA: 0x39E3DD0 Offset: 0x39E3DD0 VA: 0x39E3DD0
	private void RefreshHP() { }

	// RVA: 0x39E5B70 Offset: 0x39E5B70 VA: 0x39E5B70
	private void OnLimitTimeBtnClick() { }

	// RVA: 0x39E5E74 Offset: 0x39E5E74 VA: 0x39E5E74
	private void OnClickVehicleStats() { }

	// RVA: 0x39E61A4 Offset: 0x39E61A4 VA: 0x39E61A4
	private void OnVehicleChipStateChange(uint chipDataID) { }

	// RVA: 0x39E6330 Offset: 0x39E6330 VA: 0x39E6330
	private void OnVehicleHealStateChange(int value) { }

	// RVA: 0x39E64BC Offset: 0x39E64BC VA: 0x39E64BC
	internal void OnVehicleHelicopterChange(HelicopterPassengerChangeContext ctx) { }

	// RVA: 0x39E60AC Offset: 0x39E60AC VA: 0x39E60AC
	private void CloseVehicleDesc() { }

	// RVA: 0x39E5D60 Offset: 0x39E5D60 VA: 0x39E5D60
	private void CloseLimitTimeDesc() { }

	// RVA: 0x39E66B0 Offset: 0x39E66B0 VA: 0x39E66B0
	public void .ctor() { }

	// RVA: 0x39E67F8 Offset: 0x39E67F8 VA: 0x39E67F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39E6800 Offset: 0x39E6800 VA: 0x39E6800
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x39E6808 Offset: 0x39E6808 VA: 0x39E6808
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseBackEffect>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22260
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVehicleStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39FC830 Offset: 0x39FC830 VA: 0x39FC830
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39FC85C Offset: 0x39FC85C VA: 0x39FC85C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39FC860 Offset: 0x39FC860 VA: 0x39FC860 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39FC968 Offset: 0x39FC968 VA: 0x39FC968 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39FC970 Offset: 0x39FC970 VA: 0x39FC970 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39FC9B0 Offset: 0x39FC9B0 VA: 0x39FC9B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseFrontEffect>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22261
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVehicleStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39FC9B8 Offset: 0x39FC9B8 VA: 0x39FC9B8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39FC9E4 Offset: 0x39FC9E4 VA: 0x39FC9E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39FC9E8 Offset: 0x39FC9E8 VA: 0x39FC9E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39FCACC Offset: 0x39FCACC VA: 0x39FCACC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39FCAD4 Offset: 0x39FCAD4 VA: 0x39FCAD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39FCB14 Offset: 0x39FCB14 VA: 0x39FCB14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowHelicopterVFX>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22262
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVehicleStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39FCB1C Offset: 0x39FCB1C VA: 0x39FCB1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39FCB48 Offset: 0x39FCB48 VA: 0x39FCB48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39FCB4C Offset: 0x39FCB4C VA: 0x39FCB4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39FCC50 Offset: 0x39FCC50 VA: 0x39FCC50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39FCC58 Offset: 0x39FCC58 VA: 0x39FCC58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39FCC98 Offset: 0x39FCC98 VA: 0x39FCC98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
