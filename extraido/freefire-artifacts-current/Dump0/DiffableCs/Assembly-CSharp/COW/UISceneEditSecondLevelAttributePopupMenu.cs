// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditSecondLevelAttributePopupMenu : UIBaseController, IUISceneEditSecondLevelAttributeItem // TypeDefIndex: 18863
{

	// Fields
	private UIRulePopmenuSettingV2View m_View; // 0xB0
	public ItemEditAttributeUIDataPopMenu_V2 Data; // 0xB8
	private UIPopMenuSmallControler m_PopMenu; // 0xC0
	private List<PopMenuData> m_PopMenuList; // 0xC8
	private int m_CurrentSelectionIdx; // 0xD0

	// Methods

	// RVA: 0x29228E8 Offset: 0x29228E8 VA: 0x29228E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2922994 Offset: 0x2922994 VA: 0x2922994 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2922C58 Offset: 0x2922C58 VA: 0x2922C58
	public void SetViewData(ItemEditAttributeUIDataPopMenu_V2 data, float width, float height, float paddingY, int depth) { }

	// RVA: 0x292312C Offset: 0x292312C VA: 0x292312C
	private void GeneratePopList() { }

	// RVA: 0x2923444 Offset: 0x2923444 VA: 0x2923444 Slot: 57
	protected virtual void SelectItemCallback(object data) { }

	// RVA: 0x29235D4 Offset: 0x29235D4 VA: 0x29235D4
	private void SetValue(MutableValue newValue) { }

	// RVA: 0x29236C4 Offset: 0x29236C4 VA: 0x29236C4
	private void OnClickTip() { }

	// RVA: 0x2923900 Offset: 0x2923900 VA: 0x2923900 Slot: 56
	public int GetHeight() { }

	// RVA: 0x2923970 Offset: 0x2923970 VA: 0x2923970
	public void .ctor() { }

	// RVA: 0x2923A28 Offset: 0x2923A28 VA: 0x2923A28
	public void <>iFixBaseProxy_OnUIInit() { }
}
