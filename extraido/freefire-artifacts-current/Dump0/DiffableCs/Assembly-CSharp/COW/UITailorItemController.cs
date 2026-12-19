// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITailorItemController : UIBaseController // TypeDefIndex: 19268
{

	// Fields
	private UITailorItemView m_View; // 0xB0
	private UIStandardItemMidController m_MidCtrl; // 0xB8
	private TailorItemInfo m_TailorItemInfo; // 0xC0
	private UIModelTailor m_ModelTailor; // 0xC8
	private uint m_TailorID; // 0xD0
	private TailorSettingDesc m_TailorSettingDesc; // 0xD8
	private List<TailorItemCondition> m_TailorConditionItemList; // 0xE0

	// Methods

	// RVA: 0x2B14BAC Offset: 0x2B14BAC VA: 0x2B14BAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B14ED4 Offset: 0x2B14ED4 VA: 0x2B14ED4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B14F80 Offset: 0x2B14F80 VA: 0x2B14F80
	public void SetData(TailorItemInfo info, uint tailorID, bool hideHighLight = false) { }

	// RVA: 0x2B15050 Offset: 0x2B15050 VA: 0x2B15050
	private void RefreshView(bool hideHighLight) { }

	// RVA: 0x2B15278 Offset: 0x2B15278 VA: 0x2B15278
	private void HideAllUI(bool hideHighLight) { }

	// RVA: 0x2B15458 Offset: 0x2B15458 VA: 0x2B15458
	private void ShowBaseItemView() { }

	// RVA: 0x2B15810 Offset: 0x2B15810 VA: 0x2B15810
	private void ShowToken() { }

	// RVA: 0x2B15AB8 Offset: 0x2B15AB8 VA: 0x2B15AB8
	private void ShowProgress() { }

	// RVA: 0x2B15EC8 Offset: 0x2B15EC8 VA: 0x2B15EC8
	private void ShowEquip() { }

	// RVA: 0x2B15FA4 Offset: 0x2B15FA4 VA: 0x2B15FA4
	private void ShowTips() { }

	// RVA: 0x2B16110 Offset: 0x2B16110 VA: 0x2B16110
	private void OnBtnClick() { }

	// RVA: 0x2B1624C Offset: 0x2B1624C VA: 0x2B1624C
	private void OnTailorItemClick(TailorItemInfo ctx) { }

	// RVA: 0x2B16364 Offset: 0x2B16364 VA: 0x2B16364
	private void OnTailorEquipCloth(UiTailorEquipClothContext data) { }

	// RVA: 0x2B16478 Offset: 0x2B16478 VA: 0x2B16478
	private void OnShowUnlockEffect() { }

	// RVA: 0x2B1664C Offset: 0x2B1664C VA: 0x2B1664C
	public void ShowGuideEffect() { }

	// RVA: 0x2B16794 Offset: 0x2B16794 VA: 0x2B16794 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B1685C Offset: 0x2B1685C VA: 0x2B1685C
	public void .ctor() { }

	// RVA: 0x2B16914 Offset: 0x2B16914 VA: 0x2B16914
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B1691C Offset: 0x2B1691C VA: 0x2B1691C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
