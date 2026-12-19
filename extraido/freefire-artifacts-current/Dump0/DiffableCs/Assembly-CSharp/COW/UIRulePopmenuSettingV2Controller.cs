// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRulePopmenuSettingV2Controller : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18576
{

	// Fields
	private UIRulePopmenuSettingV2View m_View; // 0xB0
	public CPopMenuData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private UIPopMenuSmallControler m_PopMenu; // 0xC8
	private List<PopMenuData> m_PopMenuList; // 0xD0
	private string m_CurrentSelection; // 0xD8

	// Methods

	// RVA: 0x280E18C Offset: 0x280E18C VA: 0x280E18C
	public static ResourceID GetResourceID() { }

	// RVA: 0x280E238 Offset: 0x280E238 VA: 0x280E238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x280E46C Offset: 0x280E46C VA: 0x280E46C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x280E4D0 Offset: 0x280E4D0 VA: 0x280E4D0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x280E534 Offset: 0x280E534 VA: 0x280E534 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x280E6E8 Offset: 0x280E6E8 VA: 0x280E6E8
	protected void OnEnable() { }

	// RVA: 0x280EBC8 Offset: 0x280EBC8 VA: 0x280EBC8
	public void SetViewData(CPopMenuData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x280F208 Offset: 0x280F208 VA: 0x280F208
	private void GeneratePopList() { }

	// RVA: 0x280F4F8 Offset: 0x280F4F8 VA: 0x280F4F8 Slot: 58
	protected virtual void SelectItemCallback(object data) { }

	// RVA: 0x280E780 Offset: 0x280E780 VA: 0x280E780
	private void SetValue(int newValue) { }

	// RVA: 0x280F5F8 Offset: 0x280F5F8 VA: 0x280F5F8
	private int GetValueAsIndex() { }

	// RVA: 0x280F6F4 Offset: 0x280F6F4 VA: 0x280F6F4 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x280F77C Offset: 0x280F77C VA: 0x280F77C Slot: 57
	public UIWidget GetBindWidget() { }

	// RVA: 0x280EA34 Offset: 0x280EA34 VA: 0x280EA34
	protected void OnValueChanged() { }

	// RVA: 0x280E828 Offset: 0x280E828 VA: 0x280E828
	protected void OnItemsChanged() { }

	// RVA: 0x280F7E4 Offset: 0x280F7E4 VA: 0x280F7E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x280F89C Offset: 0x280F89C VA: 0x280F89C
	private bool <GetValueAsIndex>b__16_0(CPopMenuData.PopMenuItem item) { }

	// RVA: 0x280F904 Offset: 0x280F904 VA: 0x280F904
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x280F90C Offset: 0x280F90C VA: 0x280F90C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x280F914 Offset: 0x280F914 VA: 0x280F914
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x280F91C Offset: 0x280F91C VA: 0x280F91C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
