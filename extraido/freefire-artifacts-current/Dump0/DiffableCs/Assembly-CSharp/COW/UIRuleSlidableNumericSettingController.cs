// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleSlidableNumericSettingController : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18581
{

	// Fields
	protected UIRuleSlidableNumericSettingView m_View; // 0xB0
	public CRangeData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private bool m_IsSliderChangedInternally; // 0xC8
	protected string unitText; // 0xD0
	public int ValueChangeCount; // 0xD8

	// Methods

	// RVA: 0x2813D08 Offset: 0x2813D08 VA: 0x2813D08
	private void Update() { }

	// RVA: 0x2813D68 Offset: 0x2813D68 VA: 0x2813D68
	public static ResourceID GetResourceID() { }

	// RVA: 0x2813E14 Offset: 0x2813E14 VA: 0x2813E14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28140F8 Offset: 0x28140F8 VA: 0x28140F8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x281415C Offset: 0x281415C VA: 0x281415C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x28141C0 Offset: 0x28141C0 VA: 0x28141C0 Slot: 58
	protected virtual void OnEnable() { }

	// RVA: 0x2814958 Offset: 0x2814958 VA: 0x2814958 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2814A98 Offset: 0x2814A98 VA: 0x2814A98 Slot: 59
	public virtual void SetViewData(CRangeData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x2814DB0 Offset: 0x2814DB0 VA: 0x2814DB0
	private void OnPlusBtnClick() { }

	// RVA: 0x2814EA8 Offset: 0x2814EA8 VA: 0x2814EA8
	private void OnSubBtnClick() { }

	// RVA: 0x2814FA0 Offset: 0x2814FA0 VA: 0x2814FA0 Slot: 60
	protected virtual void OnSliderChanged() { }

	// RVA: 0x28152E4 Offset: 0x28152E4 VA: 0x28152E4
	private void UpdateValueText() { }

	// RVA: 0x2814288 Offset: 0x2814288 VA: 0x2814288
	protected void SetFloatValue(float newValue) { }

	// RVA: 0x2814618 Offset: 0x2814618 VA: 0x2814618
	protected void SetIntValue(int newValue) { }

	// RVA: 0x2815484 Offset: 0x2815484 VA: 0x2815484 Slot: 61
	protected virtual void OnValueChanged() { }

	// RVA: 0x2815C6C Offset: 0x2815C6C VA: 0x2815C6C Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x2815CF4 Offset: 0x2815CF4 VA: 0x2815CF4 Slot: 62
	public virtual UIWidget GetBindWidget() { }

	// RVA: 0x2815D5C Offset: 0x2815D5C VA: 0x2815D5C
	public void .ctor() { }

	// RVA: 0x2815DE4 Offset: 0x2815DE4 VA: 0x2815DE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2815DEC Offset: 0x2815DEC VA: 0x2815DEC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2815DF4 Offset: 0x2815DF4 VA: 0x2815DF4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2815DFC Offset: 0x2815DFC VA: 0x2815DFC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
