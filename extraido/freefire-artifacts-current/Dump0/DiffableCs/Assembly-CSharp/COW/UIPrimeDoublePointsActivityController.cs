// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPrimeDoublePointsActivityController : UIBaseController // TypeDefIndex: 23026
{

	// Fields
	private UIPrimeDoublePointsActivityView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private object m_Desc; // 0xC0
	private UICountDownController m_CountDownCtrl; // 0xC8
	private Vector3 m_OriContainerPosition; // 0xD0
	private GameObject m_TrailEffect; // 0xE0
	private const float EffectTime = 0.5;
	private const float ContainerGrowthTime = 0.5;
	private const float HoldTime = 0.2;
	private int m_LastCachedPoints; // 0xE8
	private Vector3 deltaContainerPosition; // 0xEC
	private Vector3 m_TargetPosition; // 0xF8
	private float m_ContainerStartProgress; // 0x104
	private float m_ContainerEndProgress; // 0x108
	private Coroutine m_Coroutine; // 0x110
	private int m_LastCurrentProcessDigits; // 0x118

	// Methods

	// RVA: 0x3D82118 Offset: 0x3D82118 VA: 0x3D82118
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D821CC Offset: 0x3D821CC VA: 0x3D821CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D82AE0 Offset: 0x3D82AE0 VA: 0x3D82AE0
	private void InitActivityCountDown() { }

	// RVA: 0x3D82C90 Offset: 0x3D82C90 VA: 0x3D82C90
	private void InitDoublePointsActivityCND() { }

	// RVA: 0x3D82ED8 Offset: 0x3D82ED8 VA: 0x3D82ED8
	private void RefreshDoublePointsActivity() { }

	// RVA: 0x3D83178 Offset: 0x3D83178 VA: 0x3D83178
	private void RefreshContainerState() { }

	// RVA: 0x3D83638 Offset: 0x3D83638 VA: 0x3D83638
	private void InitContainerEffectStartState() { }

	// RVA: 0x3D83AE8 Offset: 0x3D83AE8 VA: 0x3D83AE8
	private void RefreshContainerFinalState() { }

	// RVA: 0x3D82FB0 Offset: 0x3D82FB0 VA: 0x3D82FB0
	private void CheckPrimeEventGemsChanged() { }

	// RVA: 0x3D83D54 Offset: 0x3D83D54 VA: 0x3D83D54
	private void StartTrailEffectPosition() { }

	[IteratorStateMachine]
	// RVA: 0x3D840D0 Offset: 0x3D840D0 VA: 0x3D840D0
	private IEnumerator DelayStartTrailEffectPosition() { }

	// RVA: 0x3D84000 Offset: 0x3D84000 VA: 0x3D84000
	private Vector3 CalculateTargetPosition(float progress) { }

	[IteratorStateMachine]
	// RVA: 0x3D841AC Offset: 0x3D841AC VA: 0x3D841AC
	private IEnumerator TrailEffectMoveCoroutine() { }

	// RVA: 0x3D82928 Offset: 0x3D82928 VA: 0x3D82928
	public void SetContainerProgress(float progress) { }

	// RVA: 0x3D82A1C Offset: 0x3D82A1C VA: 0x3D82A1C
	public void SetMaskState(bool isActive) { }

	// RVA: 0x3D84288 Offset: 0x3D84288 VA: 0x3D84288 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D842F4 Offset: 0x3D842F4 VA: 0x3D842F4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D84374 Offset: 0x3D84374 VA: 0x3D84374 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D843D8 Offset: 0x3D843D8 VA: 0x3D843D8
	private void OnSyncSettingTipClick() { }

	// RVA: 0x3D84598 Offset: 0x3D84598 VA: 0x3D84598
	private void OnJumpToChargeClick() { }

	// RVA: 0x3D846E4 Offset: 0x3D846E4 VA: 0x3D846E4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D847EC Offset: 0x3D847EC VA: 0x3D847EC
	public void .ctor() { }

	// RVA: 0x3D84878 Offset: 0x3D84878 VA: 0x3D84878
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D84880 Offset: 0x3D84880 VA: 0x3D84880
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D84888 Offset: 0x3D84888 VA: 0x3D84888
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D84890 Offset: 0x3D84890 VA: 0x3D84890
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D84898 Offset: 0x3D84898 VA: 0x3D84898
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayStartTrailEffectPosition>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23024
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimeDoublePointsActivityController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D84180 Offset: 0x3D84180 VA: 0x3D84180
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D848A0 Offset: 0x3D848A0 VA: 0x3D848A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D848A4 Offset: 0x3D848A4 VA: 0x3D848A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D84944 Offset: 0x3D84944 VA: 0x3D84944 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D8494C Offset: 0x3D8494C VA: 0x3D8494C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D8498C Offset: 0x3D8498C VA: 0x3D8498C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TrailEffectMoveCoroutine>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23025
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimeDoublePointsActivityController <>4__this; // 0x20
	private float <startTime>5__2; // 0x28
	private Vector3 <startPosition>5__3; // 0x2C
	private float <containerGrowthStartTime>5__4; // 0x38
	private float <containerGrowthEndTime>5__5; // 0x3C
	private int <cachedPoints>5__6; // 0x40
	private int <currentEarnedPoints>5__7; // 0x44
	private int <maxEarnedPoints>5__8; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D8425C Offset: 0x3D8425C VA: 0x3D8425C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D84994 Offset: 0x3D84994 VA: 0x3D84994 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D84998 Offset: 0x3D84998 VA: 0x3D84998 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D84E68 Offset: 0x3D84E68 VA: 0x3D84E68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D84E70 Offset: 0x3D84E70 VA: 0x3D84E70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D84EB0 Offset: 0x3D84EB0 VA: 0x3D84EB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
