// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSShopMysteryBoxOpenController : UIBaseController // TypeDefIndex: 16281
{

	// Fields
	private UIHudCSShopMysteryBoxOpenView m_View; // 0xB0
	private List<UIToggleButton> m_ListToggles; // 0xB8
	private uint m_SelectedBoxItemID; // 0xC0
	private uint m_SelectedBoxUniqueID; // 0xC4
	private UIHudCSMysteryBoxOptionItemView.MysterBoxData m_MysteryBoxData; // 0xC8
	private List<UIHudCSMysteryBoxOptionItemView.MysterBoxData> m_OptionItemsDataList; // 0xD0
	private UIHudCommonlTipsController m_CurrentTips; // 0xD8
	private UITimeLabelHelper m_TimeHelper; // 0xE0

	// Methods

	// RVA: 0x1CF9560 Offset: 0x1CF9560 VA: 0x1CF9560
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CF9604 Offset: 0x1CF9604 VA: 0x1CF9604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CF9A08 Offset: 0x1CF9A08 VA: 0x1CF9A08 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CF9B4C Offset: 0x1CF9B4C VA: 0x1CF9B4C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1CF9CA0 Offset: 0x1CF9CA0 VA: 0x1CF9CA0
	private void Update() { }

	// RVA: 0x1CF9E0C Offset: 0x1CF9E0C VA: 0x1CF9E0C
	public void SetUIData(List<ACLMGBOKENE> data, float duration) { }

	// RVA: 0x1CFA5B8 Offset: 0x1CFA5B8 VA: 0x1CFA5B8
	private void OnConfirmBtnClick() { }

	// RVA: 0x1CFA670 Offset: 0x1CFA670 VA: 0x1CFA670
	private void OnOptionItemSelected(UIHudCSMysteryBoxOptionItemView.MysterBoxData ctx) { }

	// RVA: 0x1CFA704 Offset: 0x1CFA704 VA: 0x1CFA704
	private void OnHelpBtnClick() { }

	// RVA: 0x1CF9D28 Offset: 0x1CF9D28 VA: 0x1CF9D28
	private void AutoChooseOption() { }

	// RVA: 0x1CFA9A4 Offset: 0x1CFA9A4 VA: 0x1CFA9A4
	public void OnTimeUp() { }

	// RVA: 0x1CFA9FC Offset: 0x1CFA9FC VA: 0x1CFA9FC
	public void .ctor() { }

	// RVA: 0x1CFAA84 Offset: 0x1CFAA84 VA: 0x1CFAA84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CFAA8C Offset: 0x1CFAA8C VA: 0x1CFAA8C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1CFAA94 Offset: 0x1CFAA94 VA: 0x1CFAA94
	public void <>iFixBaseProxy_OnUIClose() { }
}
