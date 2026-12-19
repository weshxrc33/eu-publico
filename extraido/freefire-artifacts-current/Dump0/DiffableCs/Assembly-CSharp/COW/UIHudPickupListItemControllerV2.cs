// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupListItemControllerV2 : UIEasyListItemController // TypeDefIndex: 21772
{

	// Fields
	private const string ITEM_STATE_BAN = "icon_ban";
	private const string ITEM_STATE_MAX = "UI_icon_Max";
	private const string ITEM_STATE_INC = "UI_icon_up_arrow";
	private const string ITEM_STATE_DEC = "UI_icon_down_arrow";
	private const string ITEM_STATE_REP = "icon_replace";
	private static Color ItemDisable; // 0x0
	private static Color ItemNameDisable; // 0x10
	private UIHudPickupListItemView m_View; // 0xC8
	private BJIJPAFGAEG m_CurrentItem; // 0xD0
	private uint m_CurrentContainerID; // 0xD8
	private bool m_pressState; // 0xDC
	private float m_pressTime; // 0xE0
	private bool m_longPressed; // 0xE4
	private Coroutine m_PressCheckCoroutine; // 0xE8
	private bool m_InLocalPool; // 0xF0
	private bool m_BtnClickCanUse; // 0xF1
	private float m_currentCD; // 0xF4
	private float m_MarkCD; // 0xF8
	private uint m_ShowItemDataID; // 0xFC
	private NNLAPDJDGKN CurrentPickupLevel; // 0x100
	public BountyPickupStatus BountyStatus; // 0x104
	private bool m_ShowAwakeIcon; // 0x108
	private bool m_ShowTermIcon; // 0x109
	private bool m_ShowSpecialWeponIcon; // 0x10A
	private UITweener[] tweenrs; // 0x110

	// Properties
	protected virtual bool SupportsPinMark { get; }
	protected UIHudPickupListItemView PickupItemView { get; }
	public CHJDJHMPOJG CurrentItemData { get; }

	// Methods

	// RVA: 0x3798C1C Offset: 0x3798C1C VA: 0x3798C1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3798CC8 Offset: 0x3798CC8 VA: 0x3798CC8 Slot: 64
	protected virtual bool get_SupportsPinMark() { }

	// RVA: 0x3798D28 Offset: 0x3798D28 VA: 0x3798D28
	protected UIHudPickupListItemView get_PickupItemView() { }

	// RVA: 0x3798D80 Offset: 0x3798D80 VA: 0x3798D80
	protected void SetProbePickedState(bool showMask, bool showLabel) { }

	// RVA: 0x3798E88 Offset: 0x3798E88 VA: 0x3798E88 Slot: 3
	public override string ToString() { }

	// RVA: 0x3799004 Offset: 0x3799004 VA: 0x3799004 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3799064 Offset: 0x3799064 VA: 0x3799064
	public static bool DontDestroy() { }

	// RVA: 0x37990B0 Offset: 0x37990B0 VA: 0x37990B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x379922C Offset: 0x379922C VA: 0x379922C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3799AE8 Offset: 0x3799AE8 VA: 0x3799AE8
	private string OnBotAgentGetRunTimeData() { }

	// RVA: 0x3799BC8 Offset: 0x3799BC8 VA: 0x3799BC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x379A078 Offset: 0x379A078 VA: 0x379A078
	private void OnPressHud(GameObject go, bool state) { }

	// RVA: 0x379A184 Offset: 0x379A184 VA: 0x379A184
	private void ChangePressState(bool state) { }

	[IteratorStateMachine]
	// RVA: 0x379A4A0 Offset: 0x379A4A0 VA: 0x379A4A0
	private IEnumerator PressCheckCoroutine() { }

	// RVA: 0x379A30C Offset: 0x379A30C VA: 0x379A30C
	private void RefreshMarkCooldown() { }

	// RVA: 0x379A57C Offset: 0x379A57C VA: 0x379A57C
	private void Update() { }

	// RVA: 0x379A6EC Offset: 0x379A6EC VA: 0x379A6EC
	private void OnEnterMarkItemCDTime(UiItemmarkEnterCdContext ctx) { }

	// RVA: 0x379A780 Offset: 0x379A780 VA: 0x379A780
	public CHJDJHMPOJG get_CurrentItemData() { }

	// RVA: 0x379A844 Offset: 0x379A844 VA: 0x379A844
	public void RefreshPickLevel(AutoPickUpHelper helper) { }

	// RVA: 0x379AD40 Offset: 0x379AD40 VA: 0x379AD40
	public bool ShowFullTutorial() { }

	// RVA: 0x379AF80 Offset: 0x379AF80 VA: 0x379AF80
	public UIButton GetTutorialBtn() { }

	// RVA: 0x379B048 Offset: 0x379B048 VA: 0x379B048
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x379B110 Offset: 0x379B110 VA: 0x379B110
	private void ShowLightMask() { }

	// RVA: 0x379B3A8 Offset: 0x379B3A8 VA: 0x379B3A8
	private void HideLightMask() { }

	// RVA: 0x379B414 Offset: 0x379B414 VA: 0x379B414 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x379C7C4 Offset: 0x379C7C4 VA: 0x379C7C4
	public void OnRecycleToItemPool() { }

	// RVA: 0x379C9F4 Offset: 0x379C9F4 VA: 0x379C9F4
	public void OnReuseFromItemPool() { }

	// RVA: 0x379CA54 Offset: 0x379CA54 VA: 0x379CA54
	private void SetLevelEffect() { }

	// RVA: 0x379CCA8 Offset: 0x379CCA8 VA: 0x379CCA8
	private void SetTermIcon() { }

	// RVA: 0x379B53C Offset: 0x379B53C VA: 0x379B53C
	public void SetUIData(BJIJPAFGAEG item, bool showTween = true) { }

	// RVA: 0x379D46C Offset: 0x379D46C VA: 0x379D46C
	private void UpdateTreasureHuntBG(CHJDJHMPOJG itemData) { }

	// RVA: 0x379D1C4 Offset: 0x379D1C4 VA: 0x379D1C4
	private void UpdateWLIconBG(BJIJPAFGAEG item) { }

	// RVA: 0x379D6F0 Offset: 0x379D6F0 VA: 0x379D6F0
	private void UpdateCarni25BG(CHJDJHMPOJG itemData) { }

	// RVA: 0x379E8A8 Offset: 0x379E8A8 VA: 0x379E8A8
	public bool IsEqualPickUp(BJIJPAFGAEG pu) { }

	// RVA: 0x379EB04 Offset: 0x379EB04 VA: 0x379EB04
	public void OnBtnItemActionClick() { }

	// RVA: 0x379ECA0 Offset: 0x379ECA0 VA: 0x379ECA0 Slot: 65
	public virtual void OnPickUpItemAction(bool isAutoPickUp, bool isToSafeBox = false, bool equipImmediately = true) { }

	// RVA: 0x379EEF8 Offset: 0x379EEF8 VA: 0x379EEF8
	private void OnPickToBagClick() { }

	// RVA: 0x379EF7C Offset: 0x379EF7C VA: 0x379EF7C
	private void OnPickUpCountAdd(uint pickupUID, uint itemCount) { }

	// RVA: 0x379E760 Offset: 0x379E760 VA: 0x379E760
	private void OnPickUpSelectStateChange(uint paramUniqueID) { }

	// RVA: 0x379F050 Offset: 0x379F050 VA: 0x379F050
	private void ShowPickupItemEffect(uint count) { }

	// RVA: 0x379DBB8 Offset: 0x379DBB8 VA: 0x379DBB8
	public void SetBuffData(uint buffId) { }

	// RVA: 0x379E09C Offset: 0x379E09C VA: 0x379E09C
	public void SetHotTag(uint itemID) { }

	// RVA: 0x379DD80 Offset: 0x379DD80 VA: 0x379DD80
	public void SetNewTag(uint itemID) { }

	// RVA: 0x379F2F0 Offset: 0x379F2F0 VA: 0x379F2F0
	private void OnPinMark() { }

	// RVA: 0x379E2C4 Offset: 0x379E2C4 VA: 0x379E2C4
	private void RefreshActivityIconTips() { }

	// RVA: 0x379D9D8 Offset: 0x379D9D8 VA: 0x379D9D8
	private void RefreshItemName(string nameStr, bool isAllowScroll = false) { }

	// RVA: 0x379F574 Offset: 0x379F574 VA: 0x379F574
	public void .ctor() { }

	// RVA: 0x379F58C Offset: 0x379F58C VA: 0x379F58C
	private static void .cctor() { }

	// RVA: 0x379F60C Offset: 0x379F60C VA: 0x379F60C
	public string <>iFixBaseProxy_ToString() { }

	// RVA: 0x379F614 Offset: 0x379F614 VA: 0x379F614
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x379F61C Offset: 0x379F61C VA: 0x379F61C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x379F624 Offset: 0x379F624 VA: 0x379F624
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x379F62C Offset: 0x379F62C VA: 0x379F62C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PressCheckCoroutine>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21771
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPickupListItemControllerV2 <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x379A550 Offset: 0x379A550 VA: 0x379A550
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x379F634 Offset: 0x379F634 VA: 0x379F634 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x379F638 Offset: 0x379F638 VA: 0x379F638 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x379F754 Offset: 0x379F754 VA: 0x379F754 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x379F75C Offset: 0x379F75C VA: 0x379F75C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x379F79C Offset: 0x379F79C VA: 0x379F79C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
