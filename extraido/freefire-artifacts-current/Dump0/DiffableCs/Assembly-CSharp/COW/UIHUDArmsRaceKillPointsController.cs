// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDArmsRaceKillPointsController : UIBaseController // TypeDefIndex: 15890
{

	// Fields
	private const float m_PointLightUpAnimDuration = 1;
	private const float m_LevelUpTransitionAnimDuration = 1.5;
	private const float m_LevelUpTransitionDelay = 0.5;
	private const string m_LevelUpTransitionAnimName = "UIFX_HUDArmsRaceKillPoints_Switch";
	private UIHUDArmsRaceKillPointsView m_View; // 0xB0
	private int m_KillPoints; // 0xB8
	private int m_CurShowArmLevel; // 0xBC
	private int m_CurShowAnimPoint; // 0xC0
	private Coroutine m_AnimHandle; // 0xC8
	private List<ACOABBANGHF> m_CachArmsList; // 0xD0
	private List<UIHUDArmsRacePointItem> m_PointItems; // 0xD8
	private bool m_IsPlayingPointUpAnim; // 0xE0

	// Methods

	// RVA: 0x1B32514 Offset: 0x1B32514 VA: 0x1B32514
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B325B8 Offset: 0x1B325B8 VA: 0x1B325B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B32A98 Offset: 0x1B32A98 VA: 0x1B32A98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B32CA0 Offset: 0x1B32CA0 VA: 0x1B32CA0
	private void OnGameArmsListCome() { }

	// RVA: 0x1B33020 Offset: 0x1B33020 VA: 0x1B33020
	private bool IsQuickApproachNeeded() { }

	// RVA: 0x1B33098 Offset: 0x1B33098 VA: 0x1B33098
	private int GetPointIndexWithLevel(int point, int level) { }

	// RVA: 0x1B33198 Offset: 0x1B33198 VA: 0x1B33198
	private void QuickApproachKillPoints() { }

	// RVA: 0x1B33424 Offset: 0x1B33424 VA: 0x1B33424
	private void OnArmKillPointsCome(int newPoints) { }

	// RVA: 0x1B33510 Offset: 0x1B33510 VA: 0x1B33510
	private void PlayPointsUpAnim() { }

	[IteratorStateMachine]
	// RVA: 0x1B335E4 Offset: 0x1B335E4 VA: 0x1B335E4
	private IEnumerator IEPointsUpAnim() { }

	// RVA: 0x1B336B8 Offset: 0x1B336B8 VA: 0x1B336B8
	private int GetShowLevelByPoint(int point) { }

	// RVA: 0x1B3327C Offset: 0x1B3327C VA: 0x1B3327C
	private int GetRealLevelByPoint(int point) { }

	// RVA: 0x1B32D4C Offset: 0x1B32D4C VA: 0x1B32D4C
	private void PrepareShowLevelEmptyPoint(int showLevel) { }

	// RVA: 0x1B3337C Offset: 0x1B3337C VA: 0x1B3337C
	private void LightingKillPoint(int index) { }

	// RVA: 0x1B33960 Offset: 0x1B33960 VA: 0x1B33960
	private void OnKillLeader(uint id) { }

	// RVA: 0x1B33B70 Offset: 0x1B33B70 VA: 0x1B33B70
	public void .ctor() { }

	// RVA: 0x1B33C28 Offset: 0x1B33C28 VA: 0x1B33C28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B33C30 Offset: 0x1B33C30 VA: 0x1B33C30
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEPointsUpAnim>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15889
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDArmsRaceKillPointsController <>4__this; // 0x20
	private int <realPointLevel>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B3368C Offset: 0x1B3368C VA: 0x1B3368C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B33C38 Offset: 0x1B33C38 VA: 0x1B33C38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B33C3C Offset: 0x1B33C3C VA: 0x1B33C3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B34038 Offset: 0x1B34038 VA: 0x1B34038 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B34040 Offset: 0x1B34040 VA: 0x1B34040 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B34080 Offset: 0x1B34080 VA: 0x1B34080 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
