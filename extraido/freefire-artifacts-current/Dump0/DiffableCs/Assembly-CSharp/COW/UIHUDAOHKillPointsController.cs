// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAOHKillPointsController : UIBaseController // TypeDefIndex: 21106
{

	// Fields
	private UIHUDAOHKillPointsView m_View; // 0xB0
	private int m_KillPoints; // 0xB8
	private int m_Level; // 0xBC
	private int m_CurShowLevel; // 0xC0
	private int m_CurShowPoint; // 0xC4
	private Coroutine m_AnimHandle; // 0xC8
	private bool m_IsPlayingPointUpAnim; // 0xD0
	protected BigHeadDataConfig m_BigHeadDataConfig; // 0xD8
	private List<UIHUDArmsRacePointItem> m_PointItems; // 0xE0

	// Methods

	// RVA: 0x33EBE5C Offset: 0x33EBE5C VA: 0x33EBE5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33EBF08 Offset: 0x33EBF08 VA: 0x33EBF08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33EC620 Offset: 0x33EC620 VA: 0x33EC620 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33EC740 Offset: 0x33EC740 VA: 0x33EC740
	private void OnPlayerLevelChange(ushort value) { }

	// RVA: 0x33EC824 Offset: 0x33EC824 VA: 0x33EC824
	private void PlayPointsUpAnim() { }

	[IteratorStateMachine]
	// RVA: 0x33EC8A8 Offset: 0x33EC8A8 VA: 0x33EC8A8
	private IEnumerator IEPointsUpAnim() { }

	// RVA: 0x33EC984 Offset: 0x33EC984 VA: 0x33EC984
	private void LightingKillPoint(int index) { }

	// RVA: 0x33EC25C Offset: 0x33EC25C VA: 0x33EC25C
	private void PrepareShowLevelEmptyPoint(int showLevel) { }

	// RVA: 0x33ECA60 Offset: 0x33ECA60 VA: 0x33ECA60
	public void .ctor() { }

	// RVA: 0x33ECB18 Offset: 0x33ECB18 VA: 0x33ECB18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33ECB20 Offset: 0x33ECB20 VA: 0x33ECB20
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEPointsUpAnim>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21105
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDAOHKillPointsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x33EC958 Offset: 0x33EC958 VA: 0x33EC958
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33ECB28 Offset: 0x33ECB28 VA: 0x33ECB28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33ECB2C Offset: 0x33ECB2C VA: 0x33ECB2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x33ECD60 Offset: 0x33ECD60 VA: 0x33ECD60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x33ECD68 Offset: 0x33ECD68 VA: 0x33ECD68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x33ECDA8 Offset: 0x33ECDA8 VA: 0x33ECDA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
