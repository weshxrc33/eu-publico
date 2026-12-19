// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIRulePopmenuWithPickerSettingController : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18579
{

	// Fields
	private UIRulePopmenuWithPickerSettingV2View m_View; // 0xB0
	private SceneEditAgent m_Agent; // 0xB8
	public CPopMenuData Data; // 0xC0
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC8
	private UIPopMenuSmallControler m_PopMenu; // 0xD0
	private List<PopMenuData> m_PopMenuList; // 0xD8
	private string m_CurrentSelection; // 0xE0

	// Properties
	private SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x281185C Offset: 0x281185C VA: 0x281185C
	private SceneEditAgent get_Agent() { }

	// RVA: 0x281196C Offset: 0x281196C VA: 0x281196C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2811A18 Offset: 0x2811A18 VA: 0x2811A18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2811CD8 Offset: 0x2811CD8 VA: 0x2811CD8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2811E8C Offset: 0x2811E8C VA: 0x2811E8C
	public void SetViewData(CPopMenuData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x2812608 Offset: 0x2812608 VA: 0x2812608
	private void GeneratePopList() { }

	// RVA: 0x28128FC Offset: 0x28128FC VA: 0x28128FC
	private void SelectItemCallback(object data) { }

	// RVA: 0x28129EC Offset: 0x28129EC VA: 0x28129EC
	private void SetValue(int newValue) { }

	// RVA: 0x2812A94 Offset: 0x2812A94 VA: 0x2812A94
	private int GetValueAsIndex() { }

	// RVA: 0x2812B90 Offset: 0x2812B90 VA: 0x2812B90 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x2812C18 Offset: 0x2812C18 VA: 0x2812C18 Slot: 57
	public UIWidget GetBindWidget() { }

	// RVA: 0x281240C Offset: 0x281240C VA: 0x281240C
	protected void OnValueChanged() { }

	// RVA: 0x2812C80 Offset: 0x2812C80 VA: 0x2812C80
	protected void OnItemsChanged() { }

	// RVA: 0x2812F00 Offset: 0x2812F00 VA: 0x2812F00
	public void OnClickPickButton() { }

	// RVA: 0x28131F0 Offset: 0x28131F0 VA: 0x28131F0
	public void OnGetEntityChange(SceneEditObjectBase editObj) { }

	// RVA: 0x281332C Offset: 0x281332C VA: 0x281332C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28133E4 Offset: 0x28133E4 VA: 0x28133E4
	private bool <GetValueAsIndex>b__16_0(CPopMenuData.PopMenuItem item) { }

	// RVA: 0x281344C Offset: 0x281344C VA: 0x281344C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2813454 Offset: 0x2813454 VA: 0x2813454
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
