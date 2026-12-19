// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemMAXBController : UIEasyListItemController // TypeDefIndex: 19223
{

	// Fields
	public UIStandardItemMAXBView m_View; // 0xC8
	protected BaseItemInfo m_BaseItemInfo; // 0xD0
	private bool m_CanNotEquipTitleForAvartar; // 0xD8
	public bool ForceFullScreenPreview; // 0xD9
	private bool m_CanNotEquipTitleCustomize; // 0xDA
	private static string CanNotEquipTitle_NOT_HEADADDITIVE; // 0x0
	private static string CanNotEquipTitle_UNABLE_EQUIP; // 0x8
	public bool NeedShowLaunchTag; // 0xDB
	public bool NeedShowIPTag; // 0xDC
	private UILaunchTagFrameController m_LaunchTag; // 0xE0
	private UIModelInventory m_ModelInventory; // 0xE8

	// Methods

	// RVA: 0x2AF52BC Offset: 0x2AF52BC VA: 0x2AF52BC Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2AF535C Offset: 0x2AF535C VA: 0x2AF535C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AF5408 Offset: 0x2AF5408 VA: 0x2AF5408 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AF5ABC Offset: 0x2AF5ABC VA: 0x2AF5ABC
	public void SetData(BaseItemInfo newItemInfo) { }

	// RVA: 0x2AF62B0 Offset: 0x2AF62B0 VA: 0x2AF62B0
	public void SetBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2AF63AC Offset: 0x2AF63AC VA: 0x2AF63AC
	public void SetBtnPreviewEvent() { }

	// RVA: 0x2AF64C4 Offset: 0x2AF64C4 VA: 0x2AF64C4
	public void SetBtnTipsEvent() { }

	// RVA: 0x2AF65E4 Offset: 0x2AF65E4 VA: 0x2AF65E4
	public void OnBtnPreviewClick() { }

	// RVA: 0x2AF6790 Offset: 0x2AF6790 VA: 0x2AF6790
	private void ShowItemPreview() { }

	// RVA: 0x2AF68FC Offset: 0x2AF68FC VA: 0x2AF68FC
	public void ShowItemName(bool show) { }

	// RVA: 0x2AF6978 Offset: 0x2AF6978 VA: 0x2AF6978
	public void SetItemNameOverflow(UILabel.Overflow overflow) { }

	// RVA: 0x2AF69FC Offset: 0x2AF69FC VA: 0x2AF69FC
	public void SetItemNameColor(Color color) { }

	// RVA: 0x2AF6ABC Offset: 0x2AF6ABC VA: 0x2AF6ABC
	public void ShowExpireTime(bool isShow) { }

	// RVA: 0x2AF6B94 Offset: 0x2AF6B94 VA: 0x2AF6B94
	public void SetBtnState(bool enable) { }

	// RVA: 0x2AF6C08 Offset: 0x2AF6C08 VA: 0x2AF6C08
	public void SetCheckIconActive(bool active) { }

	[IDTag(0)]
	// RVA: 0x2AF6C7C Offset: 0x2AF6C7C VA: 0x2AF6C7C Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x2AF5960 Offset: 0x2AF5960 VA: 0x2AF5960
	public void SetClaimedState(bool show) { }

	// RVA: 0x2AF6D8C Offset: 0x2AF6D8C VA: 0x2AF6D8C
	public void SetOwnedState(bool show) { }

	// RVA: 0x2AF6E00 Offset: 0x2AF6E00 VA: 0x2AF6E00
	public void SetCanNotEquipState(bool show, bool forAvatar = false) { }

	// RVA: 0x2AF6F78 Offset: 0x2AF6F78 VA: 0x2AF6F78
	public void SetCanNotEquipStateCustomize(bool show, string content) { }

	// RVA: 0x2AF5A48 Offset: 0x2AF5A48 VA: 0x2AF5A48
	public void SetHighLightState(bool show) { }

	// RVA: 0x2AF59D4 Offset: 0x2AF59D4 VA: 0x2AF59D4
	public void SetGreyBGState(bool show) { }

	[IDTag(1)]
	// RVA: 0x2AF704C Offset: 0x2AF704C VA: 0x2AF704C
	public void SetQualityBG(bool show) { }

	// RVA: 0x2AF5BD8 Offset: 0x2AF5BD8 VA: 0x2AF5BD8
	protected void SetIPTagOrLaunchTag() { }

	// RVA: 0x2AF6070 Offset: 0x2AF6070 VA: 0x2AF6070
	public void SetBundleTag() { }

	// RVA: 0x2AF5FE8 Offset: 0x2AF5FE8 VA: 0x2AF5FE8
	public void SetBoxTag() { }

	[IDTag(0)]
	// RVA: 0x2AF60F8 Offset: 0x2AF60F8 VA: 0x2AF60F8
	public void SetQualityLabelStyle() { }

	// RVA: 0x2AF70CC Offset: 0x2AF70CC VA: 0x2AF70CC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2AF7230 Offset: 0x2AF7230 VA: 0x2AF7230
	public void SetHotFixDownload(bool show) { }

	// RVA: 0x2AF728C Offset: 0x2AF728C VA: 0x2AF728C
	public void SetOptionalDownloadDontShowState(bool show) { }

	// RVA: 0x2AF7304 Offset: 0x2AF7304 VA: 0x2AF7304
	public BaseItemView2 GetBaseInfoView() { }

	// RVA: 0x2AF7364 Offset: 0x2AF7364 VA: 0x2AF7364
	public void SetForceShowTime() { }

	[IDTag(1)]
	// RVA: 0x2AF6228 Offset: 0x2AF6228 VA: 0x2AF6228
	public void SetQualityLabelStyle(bool show) { }

	// RVA: 0x2AF73D0 Offset: 0x2AF73D0 VA: 0x2AF73D0
	public void SetUGCState(bool show, string state, string time) { }

	// RVA: 0x2AF75C0 Offset: 0x2AF75C0 VA: 0x2AF75C0
	public void SetToggleContainerActive(bool show, bool active) { }

	// RVA: 0x2AF79B8 Offset: 0x2AF79B8 VA: 0x2AF79B8
	private void OnRewardToggleChanged() { }

	// RVA: 0x2AF7A88 Offset: 0x2AF7A88 VA: 0x2AF7A88
	private void SyncToggleVisual(bool checkedState) { }

	// RVA: 0x2AF7B8C Offset: 0x2AF7B8C VA: 0x2AF7B8C
	public bool IsToggleChecked() { }

	// RVA: 0x2AF7C78 Offset: 0x2AF7C78 VA: 0x2AF7C78
	public uint GetItemID() { }

	// RVA: 0x2AF7CF0 Offset: 0x2AF7CF0 VA: 0x2AF7CF0
	public void .ctor() { }

	// RVA: 0x2AF7D00 Offset: 0x2AF7D00 VA: 0x2AF7D00
	private static void .cctor() { }

	// RVA: 0x2AF7D90 Offset: 0x2AF7D90 VA: 0x2AF7D90
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2AF7E0C Offset: 0x2AF7E0C VA: 0x2AF7E0C
	public void <>iFixBaseProxy_OnUIInit() { }
}
