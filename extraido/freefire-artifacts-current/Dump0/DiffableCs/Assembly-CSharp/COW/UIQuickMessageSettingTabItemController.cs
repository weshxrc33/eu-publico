// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageSettingTabItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23211
{

	// Fields
	private UIQuickMessageSettingTabItemView m_View; // 0xC8
	private UIQuickMessageSettingController m_Parent; // 0xD0
	private uint m_GroupId; // 0xD8
	private bool m_NeedDownload; // 0xDC
	private UIModelQuickMessage m_ModelQuickMessage; // 0xE0
	private ResourceID m_SpecialUIFXResourceID; // 0xE8
	private GameObject m_SpecialUIFXObj; // 0xF0
	private const string m_TacticIconName = "UI_Priview_icon_weapon";
	private const int m_TacticIconSize = 48;
	private const string m_DirectionIconName = "FF_Icon_Footprint";
	private const int m_DirectionIconSize = 40;
	private const string m_DiscussionIconName = "Icon_Chat_FastMessage";
	private const int m_DiscussionIconSize = 48;
	private EQuickChatMainTab m_MainTab; // 0xF8

	// Properties
	public EQuickChatMainTab MainTab { get; set; }
	public uint GroupId { get; }

	// Methods

	// RVA: 0x3E96F6C Offset: 0x3E96F6C VA: 0x3E96F6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E97018 Offset: 0x3E97018 VA: 0x3E97018
	public EQuickChatMainTab get_MainTab() { }

	// RVA: 0x3E93050 Offset: 0x3E93050 VA: 0x3E93050
	public void set_MainTab(EQuickChatMainTab value) { }

	// RVA: 0x3E97078 Offset: 0x3E97078 VA: 0x3E97078
	public uint get_GroupId() { }

	// RVA: 0x3E970D8 Offset: 0x3E970D8 VA: 0x3E970D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E973F4 Offset: 0x3E973F4 VA: 0x3E973F4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x3E97528 Offset: 0x3E97528 VA: 0x3E97528 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E97B9C Offset: 0x3E97B9C VA: 0x3E97B9C
	private void RefreshSpecialUIFX(ResourceID resId) { }

	// RVA: 0x3E97E9C Offset: 0x3E97E9C VA: 0x3E97E9C
	private void RefreshDownloadView() { }

	// RVA: 0x3E97F68 Offset: 0x3E97F68 VA: 0x3E97F68
	public void SetItemSelectedView(bool isShow) { }

	// RVA: 0x3E97FE4 Offset: 0x3E97FE4 VA: 0x3E97FE4
	private void OnCustomizationItemClick(uint groupId) { }

	// RVA: 0x3E980CC Offset: 0x3E980CC VA: 0x3E980CC Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3E98208 Offset: 0x3E98208 VA: 0x3E98208 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3E98278 Offset: 0x3E98278 VA: 0x3E98278 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E98350 Offset: 0x3E98350 VA: 0x3E98350 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E983DC Offset: 0x3E983DC VA: 0x3E983DC
	public void .ctor() { }

	// RVA: 0x3E98450 Offset: 0x3E98450 VA: 0x3E98450
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E98458 Offset: 0x3E98458 VA: 0x3E98458
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x3E98460 Offset: 0x3E98460 VA: 0x3E98460
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x3E98468 Offset: 0x3E98468 VA: 0x3E98468
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
