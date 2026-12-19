// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITopButtonGroupController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23594
{

	// Fields
	private UITopButtonGroupView m_View; // 0xB0
	private Dictionary<int, UISprite> m_TokenSpriteDic; // 0xB8
	private Dictionary<int, UILabel> m_TokenCountLebelDic; // 0xC0
	private Dictionary<int, GameObject> m_TokenTimeLimitDic; // 0xC8
	private Dictionary<int, UIButton> m_TokenButtonDic; // 0xD0
	private Dictionary<int, UIWidget> m_TokenSpaceDic; // 0xD8
	private UIModelUser m_ModelUser; // 0xE0
	private List<UIBaseController> m_CustomControllerList; // 0xE8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xF0
	private readonly List<UITopButtonGotoTokenController> m_GotoTokenControllerList; // 0xF8
	private UITopButtonGroupGachaCouponsController m_GachaCouponController; // 0x100
	private UITopButtonGroupDrawshopCouponsController m_DrawShopCouponController; // 0x108
	private UILobbyV2TopButtonController m_LobbyV2TopCtrl; // 0x110
	private const float BATTERY_EMPTY_DISPLAY_SCALE = 0.1;
	private const float BATTERY_LEVEL_THRESHOLD_LOW_MEDIUM = 0.2;
	private const float BATTERY_LEVEL_THRESHOLD_MEDIUM_HIGH = 0.5;
	private readonly Color BATTERY_LEVEL_COLOR_LOW; // 0x118
	private readonly Color BATTERY_LEVEL_COLOR_MEDIUM; // 0x128
	private readonly Color BATTERY_LEVEL_COLOR_HIGH; // 0x138
	private readonly Color BATTERY_LEVEL_COLOR_CHARGING; // 0x148
	private Vector3 batteryLevelScale; // 0x158
	private string m_DefaultLeaveSoundID; // 0x168
	private IEnumerator m_RestoreLeaveSoundCoroutine; // 0x170

	// Properties
	public UIWidget HelpBtnWidget { get; }

	// Methods

	// RVA: 0x40426E8 Offset: 0x40426E8 VA: 0x40426E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4042794 Offset: 0x4042794 VA: 0x4042794 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40433EC Offset: 0x40433EC VA: 0x40433EC
	public UIBaseController AddCustomControl(Type customControllerType) { }

	// RVA: 0x4043698 Offset: 0x4043698 VA: 0x4043698
	public void ClearAllCustomControl() { }

	// RVA: 0x4043848 Offset: 0x4043848 VA: 0x4043848
	public void SetViewState(bool isLobby) { }

	// RVA: 0x4043A1C Offset: 0x4043A1C VA: 0x4043A1C
	public void ShowNaviPage(bool show) { }

	// RVA: 0x4043A9C Offset: 0x4043A9C VA: 0x4043A9C
	public void ShowHelpBtn(bool show) { }

	// RVA: 0x4043B44 Offset: 0x4043B44 VA: 0x4043B44
	public void NaviPageReposition() { }

	// RVA: 0x4043BBC Offset: 0x4043BBC VA: 0x4043BBC
	private void OnHelpBtnClick() { }

	// RVA: 0x4043C7C Offset: 0x4043C7C VA: 0x4043C7C Slot: 58
	protected virtual void OnBackButtonClick() { }

	// RVA: 0x4043D3C Offset: 0x4043D3C VA: 0x4043D3C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4043E70 Offset: 0x4043E70 VA: 0x4043E70
	private void OnSettingBtnInRoomClick() { }

	// RVA: 0x4043FE0 Offset: 0x4043FE0 VA: 0x4043FE0
	public void ShowSettingBtnInNaviPage(bool show) { }

	// RVA: 0x4044088 Offset: 0x4044088 VA: 0x4044088
	public void RefreshOwnerInfo() { }

	// RVA: 0x40444B4 Offset: 0x40444B4 VA: 0x40444B4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40446F0 Offset: 0x40446F0 VA: 0x40446F0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40432A4 Offset: 0x40432A4 VA: 0x40432A4
	private void UpdateBattery() { }

	// RVA: 0x40442E4 Offset: 0x40442E4 VA: 0x40442E4
	public void UpdateTitle(string title, bool showPrivilegeIcon, BadgeInfoLobby badgeInfoLobby) { }

	// RVA: 0x4043044 Offset: 0x4043044 VA: 0x4043044
	public void ResetTopItemState() { }

	// RVA: 0x4044B64 Offset: 0x4044B64 VA: 0x4044B64
	public void SetToken1Visibility(bool flag = false) { }

	// RVA: 0x4044C0C Offset: 0x4044C0C VA: 0x4044C0C
	public void SetToken2Visibility(bool flag = false) { }

	// RVA: 0x4044CB4 Offset: 0x4044CB4 VA: 0x4044CB4
	public void SetGachaCouponVisibility(bool flag = false) { }

	// RVA: 0x4044D5C Offset: 0x4044D5C VA: 0x4044D5C
	public void SetCloseSprite(ResourceID resID) { }

	// RVA: 0x4044E20 Offset: 0x4044E20 VA: 0x4044E20
	public void SetLeaveButtonSound(string soundID) { }

	[IteratorStateMachine]
	// RVA: 0x404500C Offset: 0x404500C VA: 0x404500C
	private IEnumerator RestoreDefaultLeaveSoundNextFrame() { }

	// RVA: 0x40450E0 Offset: 0x40450E0 VA: 0x40450E0
	public void SetCloseBGActive(bool flag) { }

	// RVA: 0x4045154 Offset: 0x4045154 VA: 0x4045154
	public void UpdateGotoBtnShow(ResourceID GotoSpriteID, ResourceID GotoTagID, string label) { }

	// RVA: 0x404542C Offset: 0x404542C VA: 0x404542C
	public void UpdateTokenByIndex(int index, ResourceID id, int num, bool timeLimit = false, uint itemID = 0) { }

	// RVA: 0x40457C8 Offset: 0x40457C8 VA: 0x40457C8
	public void UpdateGachaCoupon(uint chestID) { }

	// RVA: 0x40460A4 Offset: 0x40460A4 VA: 0x40460A4
	public void UpdateDrawShopCoupon(uint chestID) { }

	[IteratorStateMachine]
	// RVA: 0x4045FFC Offset: 0x4045FFC VA: 0x4045FFC
	private IEnumerator DelayRepostion() { }

	// RVA: 0x40463E8 Offset: 0x40463E8 VA: 0x40463E8
	internal UITopButtonGotoTokenController AddGotoToken(UINavigationTopbarViewData.GotoTokenDetailData detailData) { }

	// RVA: 0x40420A0 Offset: 0x40420A0 VA: 0x40420A0
	public void OnGotoTokenLayoutUpdate() { }

	// RVA: 0x404663C Offset: 0x404663C VA: 0x404663C
	public void CloseAllGotoToken(bool reposition = true) { }

	// RVA: 0x404686C Offset: 0x404686C VA: 0x404686C
	public void SetGotoTokenState(int index, bool state, bool reposition = true) { }

	// RVA: 0x40469C8 Offset: 0x40469C8 VA: 0x40469C8
	public UIWidget GetGachaCouponGuideWidget() { }

	// RVA: 0x4046B0C Offset: 0x4046B0C VA: 0x4046B0C
	public UIWidget GetGachaCouponIconsWidget() { }

	// RVA: 0x4046C50 Offset: 0x4046C50 VA: 0x4046C50
	public UIButton GetGachaCouponButton() { }

	// RVA: 0x4046D94 Offset: 0x4046D94 VA: 0x4046D94
	public UITopButtonGotoTokenController GetGotoTokenByIndex(int index) { }

	// RVA: 0x4046E64 Offset: 0x4046E64 VA: 0x4046E64
	private void OnToken1Click() { }

	// RVA: 0x4046FE4 Offset: 0x4046FE4 VA: 0x4046FE4
	private void OnToken2Click() { }

	// RVA: 0x4047164 Offset: 0x4047164 VA: 0x4047164
	private void OnExchangeStoreClick() { }

	// RVA: 0x40471C0 Offset: 0x40471C0 VA: 0x40471C0
	public void PlayAnimation() { }

	// RVA: 0x4047228 Offset: 0x4047228 VA: 0x4047228
	public UIWidget get_HelpBtnWidget() { }

	// RVA: 0x4043150 Offset: 0x4043150 VA: 0x4043150
	private void InitLobbyV2TopView() { }

	// RVA: 0x40447DC Offset: 0x40447DC VA: 0x40447DC
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x40472C0 Offset: 0x40472C0 VA: 0x40472C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40473E0 Offset: 0x40473E0 VA: 0x40473E0
	private void <AddGotoToken>b__54_0() { }

	// RVA: 0x4047490 Offset: 0x4047490 VA: 0x4047490
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4047498 Offset: 0x4047498 VA: 0x4047498
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRepostion>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23592
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITopButtonGroupController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40463BC Offset: 0x40463BC VA: 0x40463BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40474A0 Offset: 0x40474A0 VA: 0x40474A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40474A4 Offset: 0x40474A4 VA: 0x40474A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4047544 Offset: 0x4047544 VA: 0x4047544 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x404754C Offset: 0x404754C VA: 0x404754C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x404758C Offset: 0x404758C VA: 0x404758C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RestoreDefaultLeaveSoundNextFrame>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23593
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITopButtonGroupController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40450B4 Offset: 0x40450B4 VA: 0x40450B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4047594 Offset: 0x4047594 VA: 0x4047594 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4047598 Offset: 0x4047598 VA: 0x4047598 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40476D0 Offset: 0x40476D0 VA: 0x40476D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40476D8 Offset: 0x40476D8 VA: 0x40476D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4047718 Offset: 0x4047718 VA: 0x4047718 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
