// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBossHalloweenHpController : UIBaseController // TypeDefIndex: 21168
{

	// Fields
	private UIHudBossHalloweenHpView m_view; // 0xB0
	private Coroutine m_AutoHideCo; // 0xB8
	private Coroutine m_VfxHideCo; // 0xC0
	private NetworkAIPawn m_Boss; // 0xC8
	private Player m_Player; // 0xD0
	private float m_BossHalloweenHPShowTime; // 0xD8
	private float m_BossHalloweenHPShowDistance; // 0xDC
	private float m_ShowHpBarDragonDistance; // 0xE0
	private float m_lastUpdateBossHpShowTime; // 0xE4
	private UIHudBossHalloweenHpController.EBuffTipsType m_lastBuffTipsType; // 0xE8
	private uint m_CurHp; // 0xEC
	private uint m_CurMaxHp; // 0xF0
	private NetworkAIDragonBoss m_DragonBoss; // 0xF8
	private Dictionary<int, float> BuffTipsTypeLastTimeDict; // 0x100
	private uint BuffTipsDelayCall; // 0x108
	private Action BuffTipsDelayCallAction; // 0x110
	private FIDHDOHBNGM m_ShowDragonDamageType; // 0x118

	// Methods

	// RVA: 0x343BD0C Offset: 0x343BD0C VA: 0x343BD0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x343BDB8 Offset: 0x343BDB8 VA: 0x343BDB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x343C22C Offset: 0x343C22C VA: 0x343C22C
	private void InitBuffTip() { }

	// RVA: 0x343C554 Offset: 0x343C554 VA: 0x343C554
	private void OnDamageBuffUpdate(bool data) { }

	// RVA: 0x343C908 Offset: 0x343C908 VA: 0x343C908
	public void ChangeDragonIcon() { }

	// RVA: 0x343C9E8 Offset: 0x343C9E8 VA: 0x343C9E8
	public void OnShowBoss(HMGPJFPFGNN bossPlayerID, bool isHit) { }

	// RVA: 0x343C5C0 Offset: 0x343C5C0 VA: 0x343C5C0
	private void UpdateBuff(bool showInBossSpawn) { }

	// RVA: 0x343D09C Offset: 0x343D09C VA: 0x343D09C
	private void CloseOldBuffTip(UIHudBossHalloweenHpController.EBuffTipsType mLastBuffTipsType, UIHudBossHalloweenHpController.EBuffTipsType type) { }

	// RVA: 0x343D4B0 Offset: 0x343D4B0 VA: 0x343D4B0
	private void OnBossHPChange(UiPveBossHpChangedContext ctx) { }

	// RVA: 0x343D1D8 Offset: 0x343D1D8 VA: 0x343D1D8
	private void UpdateBuffTipShow(UIHudBossHalloweenHpController.EBuffTipsType type) { }

	[IteratorStateMachine]
	// RVA: 0x343CCA8 Offset: 0x343CCA8 VA: 0x343CCA8
	private IEnumerator AutoHide() { }

	[IteratorStateMachine]
	// RVA: 0x343CD50 Offset: 0x343CD50 VA: 0x343CD50
	private IEnumerator AutoHideVfx() { }

	// RVA: 0x343D898 Offset: 0x343D898 VA: 0x343D898
	private void Update() { }

	// RVA: 0x343CDF8 Offset: 0x343CDF8 VA: 0x343CDF8
	private void HideIfAutoOutRange(bool force = false) { }

	// RVA: 0x343D930 Offset: 0x343D930 VA: 0x343D930
	private void RefreshHpBar() { }

	// RVA: 0x343DB1C Offset: 0x343DB1C VA: 0x343DB1C
	private void OnBossDead(ulong id) { }

	// RVA: 0x343DCD8 Offset: 0x343DCD8 VA: 0x343DCD8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x343DDA4 Offset: 0x343DDA4 VA: 0x343DDA4
	private void <OnUIInit>b__19_0(GameObject go, bool state) { }

	[CompilerGenerated]
	// RVA: 0x343DFB4 Offset: 0x343DFB4 VA: 0x343DFB4
	private void <OnUIInit>b__19_1() { }

	// RVA: 0x343E004 Offset: 0x343E004 VA: 0x343E004
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EBuffTipsType // TypeDefIndex: 21165
{

	// Fields
	public int value__; // 0x0
	public const UIHudBossHalloweenHpController.EBuffTipsType None = 0;
	public const UIHudBossHalloweenHpController.EBuffTipsType NotHaveBuffOnBossSpawn = 1;
	public const UIHudBossHalloweenHpController.EBuffTipsType GetBuff = 2;
	public const UIHudBossHalloweenHpController.EBuffTipsType LoseBuff = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoHide>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21166
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBossHalloweenHpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x343D840 Offset: 0x343D840 VA: 0x343D840
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x343E00C Offset: 0x343E00C VA: 0x343E00C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x343E010 Offset: 0x343E010 VA: 0x343E010 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x343E0F4 Offset: 0x343E0F4 VA: 0x343E0F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x343E0FC Offset: 0x343E0FC VA: 0x343E0FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x343E13C Offset: 0x343E13C VA: 0x343E13C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoHideVfx>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21167
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBossHalloweenHpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x343D86C Offset: 0x343D86C VA: 0x343D86C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x343E144 Offset: 0x343E144 VA: 0x343E144 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x343E148 Offset: 0x343E148 VA: 0x343E148 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x343E22C Offset: 0x343E22C VA: 0x343E22C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x343E234 Offset: 0x343E234 VA: 0x343E234 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x343E274 Offset: 0x343E274 VA: 0x343E274 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
