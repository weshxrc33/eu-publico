// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIChampionshipReviewRewardListController : UIPopupWindowController, IEasyList // TypeDefIndex: 16164
{

	// Fields
	private UIChampionshipReviewRewardListView m_View; // 0xF0
	private ChampionshipOpenInfoDesc m_ChampionshipOpenInfo; // 0xF8
	private ChampionshipSettingDesc m_ChampionshipSettingInfo; // 0x100
	private UIModelChampionship m_ModelChampionship; // 0x108
	private UIClickMask m_Mask; // 0x110

	// Methods

	// RVA: 0x1C67E7C Offset: 0x1C67E7C VA: 0x1C67E7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C67F20 Offset: 0x1C67F20 VA: 0x1C67F20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C681C4 Offset: 0x1C681C4 VA: 0x1C681C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C6823C Offset: 0x1C6823C VA: 0x1C6823C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1C68294 Offset: 0x1C68294 VA: 0x1C68294
	private void OnCloseButtonClick() { }

	// RVA: 0x1C682F0 Offset: 0x1C682F0 VA: 0x1C682F0
	public void SetChampionshipInfo(ChampionshipOpenInfoDesc championshipOpenInfo) { }

	// RVA: 0x1C683A4 Offset: 0x1C683A4 VA: 0x1C683A4
	public void RefreshView() { }

	// RVA: 0x1C684D0 Offset: 0x1C684D0 VA: 0x1C684D0
	private void ReviseScrollView() { }

	[IteratorStateMachine]
	// RVA: 0x1C68428 Offset: 0x1C68428 VA: 0x1C68428
	private IEnumerator DelayRefreshView() { }

	// RVA: 0x1C6871C Offset: 0x1C6871C VA: 0x1C6871C
	private void RefreshChampionReward() { }

	// RVA: 0x1C68B40 Offset: 0x1C68B40 VA: 0x1C68B40 Slot: 80
	protected virtual void RefreshCupIcon() { }

	// RVA: 0x1C68CCC Offset: 0x1C68CCC VA: 0x1C68CCC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1C68DA4 Offset: 0x1C68DA4 VA: 0x1C68DA4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C68E0C Offset: 0x1C68E0C VA: 0x1C68E0C
	public void .ctor() { }

	// RVA: 0x1C68E14 Offset: 0x1C68E14 VA: 0x1C68E14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C68E1C Offset: 0x1C68E1C VA: 0x1C68E1C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C68E24 Offset: 0x1C68E24 VA: 0x1C68E24
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshView>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16163
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChampionshipReviewRewardListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C686F0 Offset: 0x1C686F0 VA: 0x1C686F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C68E2C Offset: 0x1C68E2C VA: 0x1C68E2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C68E30 Offset: 0x1C68E30 VA: 0x1C68E30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C69354 Offset: 0x1C69354 VA: 0x1C69354 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C6935C Offset: 0x1C6935C VA: 0x1C6935C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C6939C Offset: 0x1C6939C VA: 0x1C6939C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
