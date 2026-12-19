// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemMAXNB2Controller : UIEasyListItemController // TypeDefIndex: 14707
{

	// Fields
	public UIStandardItemMAXNB2View m_View; // 0xC8
	protected BaseItemInfo m_BaseItemInfo; // 0xD0
	private bool m_CanNotEquipTitleForAvartar; // 0xD8
	public bool ForceFullScreenPreview; // 0xD9
	private bool m_CanNotEquipTitleCustomize; // 0xDA
	private static string CanNotEquipTitle_NOT_HEADADDITIVE; // 0x0
	private static string CanNotEquipTitle_UNABLE_EQUIP; // 0x8
	public bool NeedShowLaunchTag; // 0xDB
	private UILaunchTagFrameController m_LaunchTag; // 0xE0
	private UIModelInventory m_ModelInventory; // 0xE8

	// Methods

	// RVA: 0x16DDFFC Offset: 0x16DDFFC VA: 0x16DDFFC Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x16DE094 Offset: 0x16DE094 VA: 0x16DE094
	public static ResourceID GetResourceID() { }

	// RVA: 0x16DE140 Offset: 0x16DE140 VA: 0x16DE140 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16DE6E8 Offset: 0x16DE6E8 VA: 0x16DE6E8
	public void SetData(BaseItemInfo newItemInfo) { }

	// RVA: 0x16DEF30 Offset: 0x16DEF30 VA: 0x16DEF30
	public void SetBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x16DF02C Offset: 0x16DF02C VA: 0x16DF02C
	public void SetBtnPreviewEvent() { }

	// RVA: 0x16DF144 Offset: 0x16DF144 VA: 0x16DF144
	public void SetBtnTipsEvent() { }

	// RVA: 0x16DF25C Offset: 0x16DF25C VA: 0x16DF25C
	public void OnBtnPreviewClick() { }

	// RVA: 0x16DF408 Offset: 0x16DF408 VA: 0x16DF408
	private void ShowItemPreview() { }

	// RVA: 0x16DF4D4 Offset: 0x16DF4D4 VA: 0x16DF4D4
	public void ShowItemName(bool show) { }

	// RVA: 0x16DF548 Offset: 0x16DF548 VA: 0x16DF548
	public void SetItemNameOverflow(UILabel.Overflow overflow) { }

	// RVA: 0x16DF5C4 Offset: 0x16DF5C4 VA: 0x16DF5C4
	public void SetItemNameColor(Color color) { }

	// RVA: 0x16DF67C Offset: 0x16DF67C VA: 0x16DF67C
	public void ShowExpireTime(bool isShow) { }

	// RVA: 0x16DF754 Offset: 0x16DF754 VA: 0x16DF754
	public void SetBtnState(bool enable) { }

	// RVA: 0x16DF7C8 Offset: 0x16DF7C8 VA: 0x16DF7C8
	public void SetCheckIconActive(bool active) { }

	[IDTag(0)]
	// RVA: 0x16DF824 Offset: 0x16DF824 VA: 0x16DF824 Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x16DF8C8 Offset: 0x16DF8C8 VA: 0x16DF8C8
	private void SetQuality(int Quality, UISprite QualityBG) { }

	// RVA: 0x16DE5D4 Offset: 0x16DE5D4 VA: 0x16DE5D4
	public void SetClaimedState(bool show) { }

	// RVA: 0x16DFA58 Offset: 0x16DFA58 VA: 0x16DFA58
	public void SetOwnedState(bool show) { }

	// RVA: 0x16DFAB4 Offset: 0x16DFAB4 VA: 0x16DFAB4
	public void SetCanNotEquipState(bool show, bool forAvatar = false) { }

	// RVA: 0x16DFB24 Offset: 0x16DFB24 VA: 0x16DFB24
	public void SetCanNotEquipStateCustomize(bool show, string content) { }

	// RVA: 0x16DE68C Offset: 0x16DE68C VA: 0x16DE68C
	public void SetHighLightState(bool show) { }

	// RVA: 0x16DE630 Offset: 0x16DE630 VA: 0x16DE630
	public void SetGreyBGState(bool show) { }

	[IDTag(1)]
	// RVA: 0x16DFB94 Offset: 0x16DFB94 VA: 0x16DFB94
	public void SetQualityBG(bool show) { }

	// RVA: 0x16DE8E0 Offset: 0x16DE8E0 VA: 0x16DE8E0
	protected void SetIPTagOrLaunchTag() { }

	// RVA: 0x16DED78 Offset: 0x16DED78 VA: 0x16DED78
	public void SetBundleTag() { }

	// RVA: 0x16DECF0 Offset: 0x16DECF0 VA: 0x16DECF0
	public void SetBoxTag() { }

	// RVA: 0x16DEE00 Offset: 0x16DEE00 VA: 0x16DEE00
	public void SetQualityLabelStyle() { }

	// RVA: 0x16DFC14 Offset: 0x16DFC14 VA: 0x16DFC14 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x16DFD78 Offset: 0x16DFD78 VA: 0x16DFD78
	public void SetHotFixDownload(bool show) { }

	// RVA: 0x16DFDD4 Offset: 0x16DFDD4 VA: 0x16DFDD4
	public void SetOptionalDownloadDontShowState(bool show) { }

	// RVA: 0x16DFE44 Offset: 0x16DFE44 VA: 0x16DFE44
	public BaseItemView2 GetBaseInfoView() { }

	// RVA: 0x16DE7F0 Offset: 0x16DE7F0 VA: 0x16DE7F0
	private void ResizeItemIconSize() { }

	// RVA: 0x16DFEA4 Offset: 0x16DFEA4 VA: 0x16DFEA4
	public void .ctor() { }

	// RVA: 0x16DFEAC Offset: 0x16DFEAC VA: 0x16DFEAC
	private static void .cctor() { }

	// RVA: 0x16DFF3C Offset: 0x16DFF3C VA: 0x16DFF3C
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x16DFFB8 Offset: 0x16DFFB8 VA: 0x16DFFB8
	public void <>iFixBaseProxy_OnUIInit() { }
}
