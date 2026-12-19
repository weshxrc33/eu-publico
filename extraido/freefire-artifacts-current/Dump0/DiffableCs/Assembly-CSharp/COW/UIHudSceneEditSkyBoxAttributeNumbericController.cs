// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditSkyBoxAttributeNumbericController : UIBaseController // TypeDefIndex: 18598
{

	// Fields
	private UIHudSceneEditSkyBoxAttributeNumbericView m_View; // 0xB0
	protected Action<string> m_ValueChangeCallback; // 0xB8
	protected string m_CurValue; // 0xC0
	protected float m_MinValue; // 0xC8
	protected float m_MaxValue; // 0xCC
	protected float m_StepValue; // 0xD0
	protected int m_DecimalPlaces; // 0xD4
	protected bool m_CheckStepValidation; // 0xD8
	protected string m_TipKey; // 0xE0
	private bool m_IsInt; // 0xE8

	// Properties
	protected virtual string CurValue { get; }

	// Methods

	// RVA: 0x2823C68 Offset: 0x2823C68 VA: 0x2823C68 Slot: 56
	protected virtual string get_CurValue() { }

	// RVA: 0x2823CC8 Offset: 0x2823CC8 VA: 0x2823CC8
	public void SetCurValue(string value, bool callBack = true) { }

	// RVA: 0x2823FB0 Offset: 0x2823FB0 VA: 0x2823FB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28241E4 Offset: 0x28241E4 VA: 0x28241E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2824298 Offset: 0x2824298 VA: 0x2824298 Slot: 57
	public virtual void InitShowData(string title, string minValue, string maxValue, string stepValue, string curValue, bool isInt, int decimalPlaces, string tipKey) { }

	// RVA: 0x2824474 Offset: 0x2824474 VA: 0x2824474
	public void RegisetrValueChangeCallback(Action<string> callBack) { }

	// RVA: 0x28244E4 Offset: 0x28244E4 VA: 0x28244E4
	private void OnInputLabelChanged() { }

	// RVA: 0x28246A8 Offset: 0x28246A8 VA: 0x28246A8 Slot: 58
	protected virtual void UpdateLabelText() { }

	// RVA: 0x2824850 Offset: 0x2824850 VA: 0x2824850
	public void .ctor() { }

	// RVA: 0x2824910 Offset: 0x2824910 VA: 0x2824910
	public void <>iFixBaseProxy_OnUIInit() { }
}
