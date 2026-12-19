// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UITeamModeBaseGameScene : UIInGameScene // TypeDefIndex: 27736
{

	// Fields
	protected UIHudGameShowInfoController m_ShowInfoCtrl; // 0x1160
	protected UIHudTDMLikeShopController m_TDMLikeShopController; // 0x1168
	protected UIHudCSShopEntryController m_TDMShopEntryCtrl; // 0x1170
	protected UIHudTDMLikeShopEntryController m_TDMLikeShopEntryCtrl; // 0x1178

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4F0D2F8 Offset: 0x4F0D2F8 VA: 0x4F0D2F8 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F17C60 Offset: 0x4F17C60 VA: 0x4F17C60 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4F0B73C Offset: 0x4F0B73C VA: 0x4F0B73C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F0BF28 Offset: 0x4F0BF28 VA: 0x4F0BF28 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F180D4 Offset: 0x4F180D4 VA: 0x4F180D4
	public void OnRefreshTDMLikeShop(UiHudRefreshTdmlikeshopContext data) { }

	// RVA: 0x4F185F4 Offset: 0x4F185F4 VA: 0x4F185F4
	public void OnTDMLikeShopVisibilityChange(bool isOpen) { }

	// RVA: 0x4F18824 Offset: 0x4F18824 VA: 0x4F18824
	private void OnShowMatchInfo(UiHudShowEscortInfoContext ctx) { }

	// RVA: 0x4F1898C Offset: 0x4F1898C VA: 0x4F1898C Slot: 89
	protected virtual void ShowTeamScore() { }

	// RVA: 0x4F0D3E8 Offset: 0x4F0D3E8 VA: 0x4F0D3E8 Slot: 90
	protected virtual void OnLocalPlayerRevive() { }

	// RVA: 0x4F0D5FC Offset: 0x4F0D5FC VA: 0x4F0D5FC Slot: 91
	protected virtual bool CanAutoPopShop() { }

	// RVA: 0x4F0D26C Offset: 0x4F0D26C VA: 0x4F0D26C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F189E8 Offset: 0x4F189E8 VA: 0x4F189E8
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4F189F0 Offset: 0x4F189F0 VA: 0x4F189F0
	private void <OnOpenHudInPregame>b__5_0() { }

	// RVA: 0x4F18ACC Offset: 0x4F18ACC VA: 0x4F18ACC
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F18AD4 Offset: 0x4F18AD4 VA: 0x4F18AD4
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F18ADC Offset: 0x4F18ADC VA: 0x4F18ADC
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F18AE4 Offset: 0x4F18AE4 VA: 0x4F18AE4
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27735
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITeamModeBaseGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F180A8 Offset: 0x4F180A8 VA: 0x4F180A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F18AEC Offset: 0x4F18AEC VA: 0x4F18AEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F18AF0 Offset: 0x4F18AF0 VA: 0x4F18AF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F19008 Offset: 0x4F19008 VA: 0x4F19008 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F19010 Offset: 0x4F19010 VA: 0x4F19010 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F19050 Offset: 0x4F19050 VA: 0x4F19050 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
