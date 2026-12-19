// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleInputSlidableNumericSettingController : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18573
{

	// Fields
	protected UIRuleInputSlidableNumericSettingView m_View; // 0xB0
	public CInputSliderData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private bool m_IsSliderChangedInternally; // 0xC8
	private string unitText; // 0xD0
	public int ValueChangeCount; // 0xD8
	private static readonly Color32 m_GrayColor; // 0x0

	// Methods

	// RVA: 0x2806930 Offset: 0x2806930 VA: 0x2806930
	private void Update() { }

	// RVA: 0x2806990 Offset: 0x2806990 VA: 0x2806990
	public static ResourceID GetResourceID() { }

	// RVA: 0x2806A3C Offset: 0x2806A3C VA: 0x2806A3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2806E18 Offset: 0x2806E18 VA: 0x2806E18 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2806E7C Offset: 0x2806E7C VA: 0x2806E7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2806EE0 Offset: 0x2806EE0 VA: 0x2806EE0
	protected void OnEnable() { }

	// RVA: 0x2807C6C Offset: 0x2807C6C VA: 0x2807C6C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2807DAC Offset: 0x2807DAC VA: 0x2807DAC
	public void SetViewData(CInputSliderData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x28083C4 Offset: 0x28083C4 VA: 0x28083C4
	private void OnPlusBtnClick() { }

	// RVA: 0x28084BC Offset: 0x28084BC VA: 0x28084BC
	private void OnInputFieldChange() { }

	// RVA: 0x28085B8 Offset: 0x28085B8 VA: 0x28085B8
	private void OnSubBtnClick() { }

	// RVA: 0x28086B0 Offset: 0x28086B0 VA: 0x28086B0
	private void OnMaskClick() { }

	// RVA: 0x280881C Offset: 0x280881C VA: 0x280881C Slot: 58
	protected virtual void OnSliderChanged() { }

	// RVA: 0x2808B60 Offset: 0x2808B60 VA: 0x2808B60
	private void UpdateValueText() { }

	// RVA: 0x2806FA0 Offset: 0x2806FA0 VA: 0x2806FA0
	protected void SetFloatValue(float newValue) { }

	// RVA: 0x2807350 Offset: 0x2807350 VA: 0x2807350
	protected void SetIntValue(int newValue) { }

	// RVA: 0x2808D70 Offset: 0x2808D70 VA: 0x2808D70 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x2808DF8 Offset: 0x2808DF8 VA: 0x2808DF8 Slot: 59
	public virtual UIWidget GetBindWidget() { }

	// RVA: 0x28076B0 Offset: 0x28076B0 VA: 0x28076B0
	protected void OnValueChanged() { }

	// RVA: 0x2808E60 Offset: 0x2808E60 VA: 0x2808E60
	private void UpdateChangeState(bool canChange) { }

	// RVA: 0x280927C Offset: 0x280927C VA: 0x280927C
	public void .ctor() { }

	// RVA: 0x2809304 Offset: 0x2809304 VA: 0x2809304
	private static void .cctor() { }

	// RVA: 0x2809358 Offset: 0x2809358 VA: 0x2809358
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2809360 Offset: 0x2809360 VA: 0x2809360
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2809368 Offset: 0x2809368 VA: 0x2809368
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2809370 Offset: 0x2809370 VA: 0x2809370
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
