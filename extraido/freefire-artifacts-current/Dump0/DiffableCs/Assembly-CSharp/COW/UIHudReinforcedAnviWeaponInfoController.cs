// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReinforcedAnviWeaponInfoController : UIBaseController // TypeDefIndex: 17402
{

	// Fields
	private UIHudReinforcedAnviWeaponInfoView m_View; // 0xB0
	private Dictionary<int, UIHudReinforcedAnviWeaponAttachmentItemController> m_AttachmentsDict; // 0xB8
	private LLKBKJNHFAO m_BindWeapon; // 0xC0
	private uint m_BindWeaponUniqueID; // 0xC8
	private uint m_ReinforceAnimEffectHideDelayID; // 0xCC
	private uint m_LastRequestedUniqueID; // 0xD0
	private uint m_RefreshAttachmentDelayCallID; // 0xD4
	public static uint CurrentSelectedWeaponUniqueID; // 0x0
	private int m_CurTokenCnt; // 0xD8

	// Methods

	// RVA: 0x223CCFC Offset: 0x223CCFC VA: 0x223CCFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x223CDB0 Offset: 0x223CDB0 VA: 0x223CDB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x223D7F8 Offset: 0x223D7F8 VA: 0x223D7F8
	private void OnItemSelect() { }

	// RVA: 0x223D8E4 Offset: 0x223D8E4 VA: 0x223D8E4
	private void OnReinforceBtnClick() { }

	// RVA: 0x223DAFC Offset: 0x223DAFC VA: 0x223DAFC
	private void OnNotEnoughTokenBtnClick() { }

	// RVA: 0x223DBC8 Offset: 0x223DBC8 VA: 0x223DBC8
	private void OnWeaponSelected() { }

	// RVA: 0x223E02C Offset: 0x223E02C VA: 0x223E02C
	private void OnTokenChanged(int data) { }

	// RVA: 0x223E098 Offset: 0x223E098 VA: 0x223E098
	private void OnReinforceRefresh(uint uniqueID) { }

	// RVA: 0x223EE34 Offset: 0x223EE34 VA: 0x223EE34
	private void TryStopAndHideReinforceAnimEffect() { }

	// RVA: 0x223EF44 Offset: 0x223EF44 VA: 0x223EF44
	private void OnReinforceSuccess(uint uniqueID) { }

	// RVA: 0x223B7BC Offset: 0x223B7BC VA: 0x223B7BC
	public void UpdateWeaponData(LLKBKJNHFAO weapon, bool force = false) { }

	// RVA: 0x223BD58 Offset: 0x223BD58 VA: 0x223BD58
	public uint GetBindWeaponUniqueID() { }

	// RVA: 0x223C040 Offset: 0x223C040 VA: 0x223C040
	public void UpdateWeaponAttachmentData(LLKBKJNHFAO weapon) { }

	// RVA: 0x223F5D4 Offset: 0x223F5D4 VA: 0x223F5D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x223E720 Offset: 0x223E720 VA: 0x223E720
	public void RefreshAttachmentState() { }

	// RVA: 0x223E26C Offset: 0x223E26C VA: 0x223E26C
	public void RefreshWeaponState() { }

	// RVA: 0x223F174 Offset: 0x223F174 VA: 0x223F174
	private void InitUIData(LLKBKJNHFAO weapon) { }

	// RVA: 0x223DC28 Offset: 0x223DC28 VA: 0x223DC28
	private void UpdateSelectedState() { }

	// RVA: 0x223D5E8 Offset: 0x223D5E8 VA: 0x223D5E8
	private void RefreshPriceLabel() { }

	// RVA: 0x223F780 Offset: 0x223F780 VA: 0x223F780
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x223F838 Offset: 0x223F838 VA: 0x223F838
	private void <OnReinforceRefresh>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x223F85C Offset: 0x223F85C VA: 0x223F85C
	private void <OnReinforceSuccess>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x223F8D4 Offset: 0x223F8D4 VA: 0x223F8D4
	private void <UpdateWeaponAttachmentData>b__21_0() { }

	// RVA: 0x223F8F8 Offset: 0x223F8F8 VA: 0x223F8F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x223F900 Offset: 0x223F900 VA: 0x223F900
	public void <>iFixBaseProxy_OnUIDestory() { }
}
