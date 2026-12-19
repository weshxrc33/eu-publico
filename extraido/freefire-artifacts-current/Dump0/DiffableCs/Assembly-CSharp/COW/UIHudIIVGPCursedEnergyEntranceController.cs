// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVGPCursedEnergyEntranceController : UIBaseController // TypeDefIndex: 17149
{

	// Fields
	private Coroutine m_ChangeAnimCor; // 0xB0
	private Coroutine m_NoticeAnimCor; // 0xB8
	private float m_LastPlayUnlockSkillTipsTime; // 0xC0
	private HashSet<uint> m_UnlockSkillLevelTips; // 0xC8
	private VisualInstanceHolder m_UnlockHolder; // 0xD0
	private UIHudIIVGPCursedEnergyEntranceView m_View; // 0xD8
	private readonly Dictionary<int, string> m_ReasonKeyDict; // 0xE0
	private int m_Reason; // 0xE8
	private int m_ChangeNum; // 0xEC

	// Methods

	// RVA: 0x20E7FA0 Offset: 0x20E7FA0 VA: 0x20E7FA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x20E804C Offset: 0x20E804C VA: 0x20E804C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20E81C8 Offset: 0x20E81C8 VA: 0x20E81C8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x20E87BC Offset: 0x20E87BC VA: 0x20E87BC
	private void OnCurSelectSkillChange(uint skill) { }

	// RVA: 0x20E890C Offset: 0x20E890C VA: 0x20E890C
	private void OnEquipChange(GEvent data) { }

	// RVA: 0x20E8C20 Offset: 0x20E8C20 VA: 0x20E8C20
	private void PlayNotice(string str) { }

	[IteratorStateMachine]
	// RVA: 0x20E8E90 Offset: 0x20E8E90 VA: 0x20E8E90
	private IEnumerator PlayNoticeAnim() { }

	// RVA: 0x20E8F6C Offset: 0x20E8F6C VA: 0x20E8F6C
	private void ShowReason(int reason, int changeNum) { }

	// RVA: 0x20E8D40 Offset: 0x20E8D40 VA: 0x20E8D40
	private void PlayBurnEffect() { }

	[IteratorStateMachine]
	// RVA: 0x20E9200 Offset: 0x20E9200 VA: 0x20E9200
	private IEnumerator PlayChangeAnim() { }

	// RVA: 0x20E92DC Offset: 0x20E92DC VA: 0x20E92DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20E9364 Offset: 0x20E9364 VA: 0x20E9364
	private void ShowGuide() { }

	// RVA: 0x20E9498 Offset: 0x20E9498 VA: 0x20E9498
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x20E8588 Offset: 0x20E8588 VA: 0x20E8588
	private void RefreshCursedEnergyNum(uint oldValue, uint newValue) { }

	// RVA: 0x20E9508 Offset: 0x20E9508 VA: 0x20E9508
	private void RefreshUnlockSkillLevelTips() { }

	// RVA: 0x20E9A80 Offset: 0x20E9A80 VA: 0x20E9A80 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x20E9BBC Offset: 0x20E9BBC VA: 0x20E9BBC
	private void OnBtnEntranceClick() { }

	// RVA: 0x20E9D34 Offset: 0x20E9D34 VA: 0x20E9D34
	public void .ctor() { }

	// RVA: 0x20E9F9C Offset: 0x20E9F9C VA: 0x20E9F9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20E9FA4 Offset: 0x20E9FA4 VA: 0x20E9FA4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x20E9FAC Offset: 0x20E9FAC VA: 0x20E9FAC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20E9FB4 Offset: 0x20E9FB4 VA: 0x20E9FB4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayChangeAnim>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17147
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIIVGPCursedEnergyEntranceController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x20E92B0 Offset: 0x20E92B0 VA: 0x20E92B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20E9FBC Offset: 0x20E9FBC VA: 0x20E9FBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20E9FC0 Offset: 0x20E9FC0 VA: 0x20E9FC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x20EA0F0 Offset: 0x20EA0F0 VA: 0x20EA0F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x20EA0F8 Offset: 0x20EA0F8 VA: 0x20EA0F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20EA138 Offset: 0x20EA138 VA: 0x20EA138 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayNoticeAnim>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17148
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIIVGPCursedEnergyEntranceController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x20E8F40 Offset: 0x20E8F40 VA: 0x20E8F40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20EA140 Offset: 0x20EA140 VA: 0x20EA140 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20EA144 Offset: 0x20EA144 VA: 0x20EA144 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x20EA250 Offset: 0x20EA250 VA: 0x20EA250 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x20EA258 Offset: 0x20EA258 VA: 0x20EA258 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20EA298 Offset: 0x20EA298 VA: 0x20EA298 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
