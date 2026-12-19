// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassMatchResultMiniItemController : UIEasyListItemController // TypeDefIndex: 19878
{

	// Fields
	private UIBooyahPassMatchResultMiniItemView m_View; // 0xC8
	private UIStandardItemMiniController m_MiniCtrl; // 0xD0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xD8
	private BooyahPassBaseItemData m_BaseItemData; // 0xE0
	private BaseItemInfo m_Info; // 0xE8
	private Vector3 MATCH_RESULT_WND_ITEM_SCALE; // 0xF0
	private Vector3 m_OriginPos; // 0xFC
	private bool m_IsPP; // 0x108
	private uint m_CurGrade; // 0x10C
	private bool m_ShowCheckMark; // 0x110

	// Methods

	// RVA: 0x2DE549C Offset: 0x2DE549C VA: 0x2DE549C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE5548 Offset: 0x2DE5548 VA: 0x2DE5548 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE5740 Offset: 0x2DE5740 VA: 0x2DE5740 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DE57A4 Offset: 0x2DE57A4 VA: 0x2DE57A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DE5808 Offset: 0x2DE5808 VA: 0x2DE5808 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DE5190 Offset: 0x2DE5190 VA: 0x2DE5190
	public void SetCheckMark(bool value) { }

	// RVA: 0x2DE586C Offset: 0x2DE586C VA: 0x2DE586C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2DE62F8 Offset: 0x2DE62F8 VA: 0x2DE62F8
	private void ShowMatchResultRewardWnd() { }

	// RVA: 0x2DE5AF8 Offset: 0x2DE5AF8 VA: 0x2DE5AF8
	private void RefreshRewardView(int index) { }

	// RVA: 0x2DE669C Offset: 0x2DE669C VA: 0x2DE669C
	private void SetPrivilegeRewardView() { }

	// RVA: 0x2DE6518 Offset: 0x2DE6518 VA: 0x2DE6518
	private void SetBtnClickEvent(bool isPrivilegeReward) { }

	// RVA: 0x2DE6B80 Offset: 0x2DE6B80 VA: 0x2DE6B80
	private void ShowPrivilegeRewardTips() { }

	// RVA: 0x2DE6A90 Offset: 0x2DE6A90 VA: 0x2DE6A90
	private void SetNormalRewardView() { }

	// RVA: 0x2DE5F94 Offset: 0x2DE5F94 VA: 0x2DE5F94
	private void RefreshGradeView() { }

	// RVA: 0x2DE6ECC Offset: 0x2DE6ECC VA: 0x2DE6ECC
	public void .ctor() { }

	// RVA: 0x2DE6EE8 Offset: 0x2DE6EE8 VA: 0x2DE6EE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DE6EF0 Offset: 0x2DE6EF0 VA: 0x2DE6EF0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DE6EF8 Offset: 0x2DE6EF8 VA: 0x2DE6EF8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DE6F00 Offset: 0x2DE6F00 VA: 0x2DE6F00
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
