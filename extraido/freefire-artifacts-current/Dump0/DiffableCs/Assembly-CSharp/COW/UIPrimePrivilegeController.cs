// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePrivilegeController : UIPreviewBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18298
{

	// Fields
	private UIPrimePrivilegeView m_View; // 0xC8
	private UIModelPrime m_ModelPrime; // 0xD0
	private UIModelCollection m_ModelCollection; // 0xD8
	private UIModelInventory m_ModelInventory; // 0xE0
	private List<UIPrimePrivilegeLevelItemController> m_PrivilegeCtrls; // 0xE8
	private List<UIPrimePrivilegeLevelItemController> m_PrivilegeShrinkCtrls; // 0xF0
	private uint m_CurrentSelectedPrivilegeId; // 0xF8
	private uint m_CurrentSelectedLevel; // 0xFC
	private bool m_Expand; // 0x100
	private bool m_HasExpandInit; // 0x101
	private bool m_HasShrinkInit; // 0x102
	private UIPrimePrivilegeBadgeController m_BadgeCtrl; // 0x108
	private UIPrimePrivilegeSuperBadgeController m_SuperBadgeCtrl; // 0x110
	private UIPrimePrivilegeBannerController m_BannerCtrl; // 0x118
	private UIPrimePrivilegeExtraFriendsController m_ExtraFriendsCtrl; // 0x120
	private UIPrimePrivilegeProfileAniController m_ProfileAniCtrl; // 0x128
	private Vector3 EXPAND_CDN_POS; // 0x130
	private Vector3 SHRINK_CDN_POS; // 0x13C
	private Vector3 EXPAND_CDN_SCALE; // 0x148
	private const string SETSHARE_REMAIN_NUM_FORMAT = "{0}/{1}";
	private bool m_AvatarFrameSelectWndOpen; // 0x154

	// Methods

	// RVA: 0x26FB140 Offset: 0x26FB140 VA: 0x26FB140
	public static ResourceID GetResourceID() { }

	// RVA: 0x26FB1EC Offset: 0x26FB1EC VA: 0x26FB1EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26FB6C0 Offset: 0x26FB6C0 VA: 0x26FB6C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26FB724 Offset: 0x26FB724 VA: 0x26FB724 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x26FB7D4 Offset: 0x26FB7D4 VA: 0x26FB7D4 Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x26FB834 Offset: 0x26FB834 VA: 0x26FB834 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x26FB89C Offset: 0x26FB89C VA: 0x26FB89C
	private void InitExpandPrivileges() { }

	// RVA: 0x26FC9D0 Offset: 0x26FC9D0 VA: 0x26FC9D0
	private void InitShrinkPrivileges() { }

	// RVA: 0x26FD220 Offset: 0x26FD220 VA: 0x26FD220
	public void InitPrivileges() { }

	// RVA: 0x26FA714 Offset: 0x26FA714 VA: 0x26FA714
	public void SelectPrivilege(uint privilegeId, uint level, uint expand = 0, bool needScrollTo = false) { }

	// RVA: 0x26FD298 Offset: 0x26FD298 VA: 0x26FD298
	public void RefreshPrivilegeShow() { }

	// RVA: 0x26FD408 Offset: 0x26FD408 VA: 0x26FD408
	private void RefreshTopRight() { }

	// RVA: 0x26FE70C Offset: 0x26FE70C VA: 0x26FE70C
	private void RefreshAvatarFrameDisplayBtn() { }

	// RVA: 0x26FD868 Offset: 0x26FD868 VA: 0x26FD868
	private void RefreshCenterPreview() { }

	// RVA: 0x26FE3A8 Offset: 0x26FE3A8 VA: 0x26FE3A8
	private void RefreshCenterChargeDesc() { }

	// RVA: 0x26FE8F0 Offset: 0x26FE8F0 VA: 0x26FE8F0
	private void RefreshCDNPreviewSize() { }

	// RVA: 0x26FF3A0 Offset: 0x26FF3A0 VA: 0x26FF3A0
	private void OnCheckBtnClick() { }

	// RVA: 0x26FF580 Offset: 0x26FF580 VA: 0x26FF580
	private void OnSwitchBtnClick() { }

	// RVA: 0x26FF61C Offset: 0x26FF61C VA: 0x26FF61C
	private void OnDoNotUseBtnChanged() { }

	// RVA: 0x26FF7B0 Offset: 0x26FF7B0 VA: 0x26FF7B0
	private void OnGotoTopUpClick() { }

	// RVA: 0x26FF8FC Offset: 0x26FF8FC VA: 0x26FF8FC
	private void OnDisplayBtnClick() { }

	// RVA: 0x26FFBCC Offset: 0x26FFBCC VA: 0x26FFBCC
	private void OnAvatarFrameSelectWndClose() { }

	// RVA: 0x26FFC30 Offset: 0x26FFC30 VA: 0x26FFC30
	private void OnTabChanged(int value) { }

	// RVA: 0x26FFCC0 Offset: 0x26FFCC0 VA: 0x26FFCC0 Slot: 90
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26FFD8C Offset: 0x26FFD8C VA: 0x26FFD8C Slot: 91
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26FFE18 Offset: 0x26FFE18 VA: 0x26FFE18
	public void .ctor() { }

	// RVA: 0x26FFEE8 Offset: 0x26FFEE8 VA: 0x26FFEE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26FFEF0 Offset: 0x26FFEF0 VA: 0x26FFEF0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26FFEF8 Offset: 0x26FFEF8 VA: 0x26FFEF8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
