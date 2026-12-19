// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINavigationTopbarController : UIBaseController // TypeDefIndex: 22786
{

	// Fields
	private UINavigationTopbarView m_View; // 0xB0
	protected UILobbyProfileController m_Profile; // 0xB8
	private UILobbyV2CoinsController m_V2Coins; // 0xC0
	protected UITopButtonGroupController m_TopBtns; // 0xC8
	private UILobbyChatController m_ChatBtn; // 0xD0
	private UILobbyOptionalDownloaderController m_OptionalDownload; // 0xD8
	private UIClanTopLeftProfileController m_ClanCtrl; // 0xE0
	private UILobbyV2LobbySwitchBtnController m_LobbySwitchBtn; // 0xE8
	private UINavigationTopbarViewData m_ViewData; // 0xF0

	// Properties
	public UIWidget TopBarHelpBtnWidget { get; }

	// Methods

	// RVA: 0x3C5DBC4 Offset: 0x3C5DBC4 VA: 0x3C5DBC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C5DC70 Offset: 0x3C5DC70 VA: 0x3C5DC70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C5E764 Offset: 0x3C5E764 VA: 0x3C5E764
	private void OnShowTakePhoto() { }

	// RVA: 0x3C5E81C Offset: 0x3C5E81C VA: 0x3C5E81C
	private void OnCloseTakePhoto() { }

	// RVA: 0x3C5E8D4 Offset: 0x3C5E8D4 VA: 0x3C5E8D4
	public void SetTakePhotoEndPos() { }

	// RVA: 0x3C5E95C Offset: 0x3C5E95C VA: 0x3C5E95C
	public void SetTakePhotoStartPos() { }

	// RVA: 0x3C5E9E4 Offset: 0x3C5E9E4 VA: 0x3C5E9E4
	private void OpenTopButtonGotoTokenWithDetailData(UINavigationTopbarViewData.GotoTokenDetailData detailData) { }

	// RVA: 0x3C5EB20 Offset: 0x3C5EB20 VA: 0x3C5EB20
	private void AppendAndOpenGotoTokenDetailData(UINavigationTopbarViewData viewData, UINavigationTopbarViewData.GotoTokenDetailData detailData) { }

	// RVA: 0x3C5EDA8 Offset: 0x3C5EDA8 VA: 0x3C5EDA8
	public void SetViewData(UINavigationTopbarViewData viewData) { }

	// RVA: 0x3C60A54 Offset: 0x3C60A54 VA: 0x3C60A54
	public void RefreshTopBtnOwnerInfo() { }

	// RVA: 0x3C60004 Offset: 0x3C60004 VA: 0x3C60004
	private void UpdateUIActiveState() { }

	// RVA: 0x3C60890 Offset: 0x3C60890 VA: 0x3C60890
	private void UpdateProfileState(ulong account) { }

	// RVA: 0x3C60EC0 Offset: 0x3C60EC0 VA: 0x3C60EC0
	private void UpdateClanState(bool show) { }

	// RVA: 0x3C61038 Offset: 0x3C61038 VA: 0x3C61038
	private void OnViewDataPropertyChanged(UINavigationTopbarViewData.PropertyChangeName propertyName) { }

	// RVA: 0x3C60B84 Offset: 0x3C60B84 VA: 0x3C60B84
	private void SetControllActive(UIBaseController controller, bool active) { }

	// RVA: 0x3C61920 Offset: 0x3C61920 VA: 0x3C61920
	public UIWidget get_TopBarHelpBtnWidget() { }

	// RVA: 0x3C619FC Offset: 0x3C619FC VA: 0x3C619FC
	public void SetLobbySwitchBtnVisiable(uint flag, bool v) { }

	// RVA: 0x3C5DF4C Offset: 0x3C5DF4C VA: 0x3C5DF4C
	private void InitCtrl() { }

	// RVA: 0x3C61AFC Offset: 0x3C61AFC VA: 0x3C61AFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C61B84 Offset: 0x3C61B84 VA: 0x3C61B84
	private void <InitCtrl>b__27_0() { }

	// RVA: 0x3C61C24 Offset: 0x3C61C24 VA: 0x3C61C24
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 22785
{

	// Fields
	public UINavigationTopbarViewData viewData; // 0x10
	public UINavigationTopbarController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C5FD54 Offset: 0x3C5FD54 VA: 0x3C5FD54
	public void .ctor() { }

	// RVA: 0x3C61C2C Offset: 0x3C61C2C VA: 0x3C61C2C
	internal void <SetViewData>b__0() { }

	// RVA: 0x3C61C70 Offset: 0x3C61C70 VA: 0x3C61C70
	internal void <SetViewData>b__1(ResourceID gotoSpriteID, ResourceID gotoTagID, string label) { }

	// RVA: 0x3C61CFC Offset: 0x3C61CFC VA: 0x3C61CFC
	internal UITopButtonGotoTokenController <SetViewData>b__2(int index) { }

	// RVA: 0x3C61D44 Offset: 0x3C61D44 VA: 0x3C61D44
	internal void <SetViewData>b__3(UINavigationTopbarViewData.GotoTokenDetailData detailData) { }

	// RVA: 0x3C61D68 Offset: 0x3C61D68 VA: 0x3C61D68
	internal void <SetViewData>b__4(string pageIcon, string pageLocKey, Action onTopBarEntryClick) { }

	// RVA: 0x3C61FF4 Offset: 0x3C61FF4 VA: 0x3C61FF4
	internal void <SetViewData>b__5(bool reposition) { }

	// RVA: 0x3C620D0 Offset: 0x3C620D0 VA: 0x3C620D0
	internal UIWidget <SetViewData>b__6() { }

	// RVA: 0x3C62118 Offset: 0x3C62118 VA: 0x3C62118
	internal UIWidget <SetViewData>b__7() { }

	// RVA: 0x3C62160 Offset: 0x3C62160 VA: 0x3C62160
	internal UIButton <SetViewData>b__8() { }

	// RVA: 0x3C621A8 Offset: 0x3C621A8 VA: 0x3C621A8
	internal void <SetViewData>b__9(int index, bool state, bool reposition) { }

	// RVA: 0x3C62290 Offset: 0x3C62290 VA: 0x3C62290
	internal void <SetViewData>b__10(int index, ResourceID id, int num, bool timeLimit, uint itemID) { }

	// RVA: 0x3C62414 Offset: 0x3C62414 VA: 0x3C62414
	internal void <SetViewData>b__11(uint chestID) { }

	// RVA: 0x3C62458 Offset: 0x3C62458 VA: 0x3C62458
	internal void <SetViewData>b__12(uint chestID) { }

	// RVA: 0x3C6249C Offset: 0x3C6249C VA: 0x3C6249C
	internal UIBaseController <SetViewData>b__13(Type uiType) { }

	// RVA: 0x3C624E4 Offset: 0x3C624E4 VA: 0x3C624E4
	internal void <SetViewData>b__14(bool IsShow) { }
}
