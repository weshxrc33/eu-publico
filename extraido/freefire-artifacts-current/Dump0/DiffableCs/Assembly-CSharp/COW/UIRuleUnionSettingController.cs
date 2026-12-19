// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRuleUnionSettingController : UIBaseController // TypeDefIndex: 18590
{

	// Fields
	private UIRuleUnionSettingView m_View; // 0xB0
	public CUninonData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private Action m_ValueChangeCallback; // 0xC8
	private Action m_OnRepositionCallback; // 0xD0

	// Methods

	// RVA: 0x281C728 Offset: 0x281C728 VA: 0x281C728
	public static ResourceID GetResourceID() { }

	// RVA: 0x281C7D4 Offset: 0x281C7D4 VA: 0x281C7D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x281CA30 Offset: 0x281CA30 VA: 0x281CA30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x281CB38 Offset: 0x281CB38 VA: 0x281CB38
	public void SetViewData(CUninonData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x281CD7C Offset: 0x281CD7C VA: 0x281CD7C
	private void OnTipEnabledChanged() { }

	// RVA: 0x281CE3C Offset: 0x281CE3C VA: 0x281CE3C
	public void AddElement(IModeEditComponentData data, int width, int index, Action callback) { }

	// RVA: 0x281D38C Offset: 0x281D38C VA: 0x281D38C
	private void OnEnableChanged() { }

	// RVA: 0x281D40C Offset: 0x281D40C VA: 0x281D40C
	public void SetOnRepositionCallback(Action callback) { }

	// RVA: 0x281D47C Offset: 0x281D47C VA: 0x281D47C
	private void OnReposition() { }

	// RVA: 0x281D748 Offset: 0x281D748 VA: 0x281D748
	public void .ctor() { }

	// RVA: 0x281D7D0 Offset: 0x281D7D0 VA: 0x281D7D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x281D7D8 Offset: 0x281D7D8 VA: 0x281D7D8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
