// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18072
{

	// Fields
	private UIMysteryShopView m_View; // 0x150
	private UIModelMysteryShop m_Model; // 0x158
	private UICountDownController m_CountDownCtrl; // 0x160
	private UIMysteryShopMainController m_MainCtrl; // 0x168
	private UIMysteryShopLuckyDrawController m_LuckyDrawCtrl; // 0x170
	private GameObject m_ModelChangeVFX; // 0x178
	private ResourceID m_ModelChangeVFXResId; // 0x180
	private bool m_PendingShowRulePopup; // 0x184

	// Methods

	// RVA: 0x2611F3C Offset: 0x2611F3C VA: 0x2611F3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2611FF0 Offset: 0x2611FF0 VA: 0x2611FF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26122D8 Offset: 0x26122D8 VA: 0x26122D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2612404 Offset: 0x2612404 VA: 0x2612404 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x26130CC Offset: 0x26130CC VA: 0x26130CC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x261312C Offset: 0x261312C VA: 0x261312C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2612F34 Offset: 0x2612F34 VA: 0x2612F34
	private void RefreshContent() { }

	// RVA: 0x26139B4 Offset: 0x26139B4 VA: 0x26139B4
	private void OpenLuckyDrawContent() { }

	// RVA: 0x2613BEC Offset: 0x2613BEC VA: 0x2613BEC
	public void ShowMainContent() { }

	// RVA: 0x2613D38 Offset: 0x2613D38 VA: 0x2613D38
	public void ShowMainContentAndRedraw() { }

	// RVA: 0x2613828 Offset: 0x2613828 VA: 0x2613828
	private void OpenMainContent() { }

	// RVA: 0x2613DA8 Offset: 0x2613DA8 VA: 0x2613DA8 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x26124E0 Offset: 0x26124E0 VA: 0x26124E0
	private void RefreshTopBar() { }

	// RVA: 0x26126D8 Offset: 0x26126D8 VA: 0x26126D8
	private void RefreshBG() { }

	// RVA: 0x26128A4 Offset: 0x26128A4 VA: 0x26128A4
	private void RefreshTitle() { }

	// RVA: 0x2614428 Offset: 0x2614428 VA: 0x2614428
	private void RefreshTitleVFX(bool useCDN) { }

	// RVA: 0x2614554 Offset: 0x2614554 VA: 0x2614554
	public void HideTitleVFX() { }

	// RVA: 0x2612A78 Offset: 0x2612A78 VA: 0x2612A78
	private void RefreshRightBg() { }

	// RVA: 0x261359C Offset: 0x261359C VA: 0x261359C
	private void RefreshPrizeCdn() { }

	// RVA: 0x2612C0C Offset: 0x2612C0C VA: 0x2612C0C
	private void RefreshTime() { }

	// RVA: 0x26145E4 Offset: 0x26145E4 VA: 0x26145E4
	private void OnCountDownFinished() { }

	// RVA: 0x2614704 Offset: 0x2614704 VA: 0x2614704
	private void OnHelpBtnClick() { }

	// RVA: 0x2614778 Offset: 0x2614778 VA: 0x2614778
	private void ShowRulePopup() { }

	[IteratorStateMachine]
	// RVA: 0x2612354 Offset: 0x2612354 VA: 0x2612354
	private IEnumerator DelayRefreshPreviewBorder() { }

	[IDTag(1)]
	// RVA: 0x26149C4 Offset: 0x26149C4 VA: 0x26149C4
	public void ShowPreviewItem(MysteryPoolStoreItemNew item) { }

	[IDTag(0)]
	// RVA: 0x2614B14 Offset: 0x2614B14 VA: 0x2614B14
	public void ShowPreviewItem(uint itemID) { }

	// RVA: 0x2614D40 Offset: 0x2614D40 VA: 0x2614D40
	public void PlayLuckyDrawModelChangeVFX() { }

	// RVA: 0x2614EE8 Offset: 0x2614EE8 VA: 0x2614EE8
	public void StopLuckyDrawModelChangeVFX() { }

	// RVA: 0x2613194 Offset: 0x2613194 VA: 0x2613194
	private void RefreshModelChangeVFX(bool showForLuckyDraw) { }

	// RVA: 0x2614CBC Offset: 0x2614CBC VA: 0x2614CBC
	private void OnLuckyDrawPreviewItemShown() { }

	// RVA: 0x2614F98 Offset: 0x2614F98 VA: 0x2614F98
	private void EnablePreviewModelInteraction() { }

	// RVA: 0x26150EC Offset: 0x26150EC VA: 0x26150EC
	public bool IsPointInsideLuckyDrawPreview(Vector2 screenPosition) { }

	// RVA: 0x2615408 Offset: 0x2615408 VA: 0x2615408 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2615494 Offset: 0x2615494 VA: 0x2615494 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26155A4 Offset: 0x26155A4 VA: 0x26155A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2615618 Offset: 0x2615618 VA: 0x2615618
	private void <RefreshTitle>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x26156C8 Offset: 0x26156C8 VA: 0x26156C8
	private void <RefreshRightBg>b__25_0() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x2615768 Offset: 0x2615768 VA: 0x2615768
	private void <>n__0(UIWidget previewBorder) { }

	// RVA: 0x2615770 Offset: 0x2615770 VA: 0x2615770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2615778 Offset: 0x2615778 VA: 0x2615778
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2615780 Offset: 0x2615780 VA: 0x2615780
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2615788 Offset: 0x2615788 VA: 0x2615788
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18069
{

	// Fields
	public static readonly UIMysteryShopController.<>c <>9; // 0x0
	public static Action <>9__19_1; // 0x8
	public static EventDelegate.Callback <>9__20_0; // 0x10

	// Methods

	// RVA: 0x2615790 Offset: 0x2615790 VA: 0x2615790
	private static void .cctor() { }

	// RVA: 0x26157F4 Offset: 0x26157F4 VA: 0x26157F4
	public void .ctor() { }

	// RVA: 0x26157FC Offset: 0x26157FC VA: 0x26157FC
	internal void <OverwriteBackButtonLogic>b__19_1() { }

	// RVA: 0x2615890 Offset: 0x2615890 VA: 0x2615890
	internal void <RefreshTopBar>b__20_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 18070
{

	// Fields
	public UIMysteryShopController <>4__this; // 0x10
	public UISecondConfirmContoller popup; // 0x18

	// Methods

	// RVA: 0x261438C Offset: 0x261438C VA: 0x261438C
	public void .ctor() { }

	// RVA: 0x26158F4 Offset: 0x26158F4 VA: 0x26158F4
	internal void <OverwriteBackButtonLogic>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshPreviewBorder>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18071
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMysteryShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2614998 Offset: 0x2614998 VA: 0x2614998
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x261592C Offset: 0x261592C VA: 0x261592C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2615930 Offset: 0x2615930 VA: 0x2615930 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26159C8 Offset: 0x26159C8 VA: 0x26159C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26159D0 Offset: 0x26159D0 VA: 0x26159D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2615A10 Offset: 0x2615A10 VA: 0x2615A10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
