// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupListItemController : UIBaseController // TypeDefIndex: 21770
{

	// Fields
	private const string ITEM_STATE_BAN = "icon_ban";
	private const string ITEM_STATE_MAX = "UI_icon_Max";
	private const string ITEM_STATE_INC = "UI_icon_up_arrow";
	private const string ITEM_STATE_DEC = "UI_icon_down_arrow";
	private const string ITEM_STATE_REP = "icon_replace";
	private static Color ItemDisable; // 0x0
	private static Color ItemNameDisable; // 0x10
	private UIHudPickupListItemView m_View; // 0xB0
	protected BJIJPAFGAEG m_CurrentItem; // 0xB8
	protected uint m_CurrentContainerID; // 0xC0
	protected int m_Index; // 0xC4
	private bool m_pressState; // 0xC8
	private float m_pressTime; // 0xCC
	protected bool m_longPressed; // 0xD0
	private Coroutine m_PressCheckCoroutine; // 0xD8
	private bool m_BtnClickCanUse; // 0xE0
	private float m_currentCD; // 0xE4
	private float m_MarkCD; // 0xE8
	protected uint m_ShowItemDataID; // 0xEC
	private NNLAPDJDGKN CurrentPickupLevel; // 0xF0
	public BountyPickupStatus BountyStatus; // 0xF4
	private bool m_ShowAwakeIcon; // 0xF8
	private bool m_ShowTermIcon; // 0xF9
	private bool m_ShowSpecialWeponIcon; // 0xFA
	private UITweener[] tweenrs; // 0x100

	// Properties
	public CHJDJHMPOJG CurrentItemData { get; }

	// Methods

	// RVA: 0x3792404 Offset: 0x3792404 VA: 0x3792404
	public static ResourceID GetResourceID() { }

	// RVA: 0x37924B0 Offset: 0x37924B0 VA: 0x37924B0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3792510 Offset: 0x3792510 VA: 0x3792510
	public static bool DontDestroy() { }

	// RVA: 0x379255C Offset: 0x379255C VA: 0x379255C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37926D8 Offset: 0x37926D8 VA: 0x37926D8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3793368 Offset: 0x3793368 VA: 0x3793368 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37937B4 Offset: 0x37937B4 VA: 0x37937B4
	private void OnPressHud(GameObject go, bool state) { }

	// RVA: 0x37939B8 Offset: 0x37939B8 VA: 0x37939B8
	private string OnBotAgentGetRunTimeData() { }

	// RVA: 0x37938C0 Offset: 0x37938C0 VA: 0x37938C0
	private void ChangePressState(bool state) { }

	[IteratorStateMachine]
	// RVA: 0x3793A98 Offset: 0x3793A98 VA: 0x3793A98
	private IEnumerator PressCheckCoroutine() { }

	// RVA: 0x3793B74 Offset: 0x3793B74 VA: 0x3793B74
	private void Update() { }

	// RVA: 0x3793E08 Offset: 0x3793E08 VA: 0x3793E08
	private void OnEnterMarkItemCDTime(UiItemmarkEnterCdContext ctx) { }

	// RVA: 0x3793E94 Offset: 0x3793E94 VA: 0x3793E94
	public CHJDJHMPOJG get_CurrentItemData() { }

	// RVA: 0x3793F58 Offset: 0x3793F58 VA: 0x3793F58
	public void RefreshPickLevel(AutoPickUpHelper helper) { }

	// RVA: 0x379445C Offset: 0x379445C VA: 0x379445C
	public bool ShowFullTutorial() { }

	// RVA: 0x379469C Offset: 0x379469C VA: 0x379469C
	public UIButton GetTutorialBtn() { }

	// RVA: 0x3794764 Offset: 0x3794764 VA: 0x3794764
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x379482C Offset: 0x379482C VA: 0x379482C
	private void ShowLightMask() { }

	// RVA: 0x3794ACC Offset: 0x3794ACC VA: 0x3794ACC
	private void HideLightMask() { }

	// RVA: 0x3794B40 Offset: 0x3794B40 VA: 0x3794B40
	private void SetLevelEffect() { }

	// RVA: 0x3794D9C Offset: 0x3794D9C VA: 0x3794D9C
	private void SetTermIcon() { }

	// RVA: 0x37952C0 Offset: 0x37952C0 VA: 0x37952C0
	public void SetUIData(BJIJPAFGAEG item, int index = 0) { }

	// RVA: 0x37964D8 Offset: 0x37964D8 VA: 0x37964D8
	private void UpdateWLIconBG(BJIJPAFGAEG item) { }

	// RVA: 0x3796A1C Offset: 0x3796A1C VA: 0x3796A1C
	private void UpdateCarni25BG(CHJDJHMPOJG itemData) { }

	// RVA: 0x3796788 Offset: 0x3796788 VA: 0x3796788
	private void UpdateTreasureHuntBG(CHJDJHMPOJG itemData) { }

	// RVA: 0x379781C Offset: 0x379781C VA: 0x379781C
	public bool IsEqualPickUp(BJIJPAFGAEG pu) { }

	// RVA: 0x3797A78 Offset: 0x3797A78 VA: 0x3797A78
	private void OnPickToBagClick() { }

	// RVA: 0x3797AFC Offset: 0x3797AFC VA: 0x3797AFC
	public void OnBtnItemActionClick() { }

	// RVA: 0x3797C98 Offset: 0x3797C98 VA: 0x3797C98 Slot: 56
	public virtual void OnPickUpItemAction(bool isAutoPickUp, bool isToSafeBox = false, bool equipImmediately = true) { }

	// RVA: 0x37980CC Offset: 0x37980CC VA: 0x37980CC
	private void OnPickUpCountAdd(uint pickupUID, uint itemCount) { }

	// RVA: 0x37976CC Offset: 0x37976CC VA: 0x37976CC
	private void OnPickUpSelectStateChange(uint paramUniqueID) { }

	// RVA: 0x37981A0 Offset: 0x37981A0 VA: 0x37981A0
	private void ShowPickupItemEffect(uint count) { }

	// RVA: 0x3796D0C Offset: 0x3796D0C VA: 0x3796D0C
	public void SetBuffData(uint buffId) { }

	// RVA: 0x3798440 Offset: 0x3798440 VA: 0x3798440 Slot: 57
	public virtual void SetHotTag(uint itemID) { }

	// RVA: 0x3798680 Offset: 0x3798680 VA: 0x3798680
	protected void SetHotTagState(bool show) { }

	// RVA: 0x3796EDC Offset: 0x3796EDC VA: 0x3796EDC
	public void SetNewTag(uint itemID) { }

	// RVA: 0x37986FC Offset: 0x37986FC VA: 0x37986FC
	private void OnPinMark() { }

	// RVA: 0x3797228 Offset: 0x3797228 VA: 0x3797228
	private void RefreshActivityIconTips() { }

	// RVA: 0x3793180 Offset: 0x3793180 VA: 0x3793180
	private void RefreshItemName(string nameStr, bool isAllowScroll = false) { }

	// RVA: 0x3798980 Offset: 0x3798980 VA: 0x3798980
	public void .ctor() { }

	// RVA: 0x3798A0C Offset: 0x3798A0C VA: 0x3798A0C
	private static void .cctor() { }

	// RVA: 0x3798A8C Offset: 0x3798A8C VA: 0x3798A8C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3798A94 Offset: 0x3798A94 VA: 0x3798A94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3798A9C Offset: 0x3798A9C VA: 0x3798A9C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3798AA4 Offset: 0x3798AA4 VA: 0x3798AA4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PressCheckCoroutine>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21769
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPickupListItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3793B48 Offset: 0x3793B48 VA: 0x3793B48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3798AAC Offset: 0x3798AAC VA: 0x3798AAC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3798AB0 Offset: 0x3798AB0 VA: 0x3798AB0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3798BCC Offset: 0x3798BCC VA: 0x3798BCC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3798BD4 Offset: 0x3798BD4 VA: 0x3798BD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3798C14 Offset: 0x3798C14 VA: 0x3798C14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
