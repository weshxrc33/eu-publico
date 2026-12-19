// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditSkyBoxAttributeSliderController : UIBaseController // TypeDefIndex: 18599
{

	// Fields
	private UIHudSceneEditSkyBoxAttributeSliderView m_View; // 0xB0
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

	// RVA: 0x2824918 Offset: 0x2824918 VA: 0x2824918 Slot: 56
	protected virtual string get_CurValue() { }

	// RVA: 0x2824978 Offset: 0x2824978 VA: 0x2824978
	public void SetCurValue(string value, bool callBack = true) { }

	// RVA: 0x2824C60 Offset: 0x2824C60 VA: 0x2824C60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2824F9C Offset: 0x2824F9C VA: 0x2824F9C
	private void OnLogClick() { }

	// RVA: 0x28250AC Offset: 0x28250AC VA: 0x28250AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2825160 Offset: 0x2825160 VA: 0x2825160 Slot: 57
	public virtual void InitShowData(string title, string minValue, string maxValue, string stepValue, string curValue, bool isInt, int decimalPlaces, string tipKey) { }

	// RVA: 0x2825428 Offset: 0x2825428 VA: 0x2825428
	public void RegisetrValueChangeCallback(Action<string> callBack) { }

	// RVA: 0x2825498 Offset: 0x2825498 VA: 0x2825498
	private void OnInputLabelChanged() { }

	// RVA: 0x2825638 Offset: 0x2825638 VA: 0x2825638
	private void OnSliderBarChangedManully() { }

	// RVA: 0x2825740 Offset: 0x2825740 VA: 0x2825740 Slot: 58
	protected virtual void UpdateLabelText() { }

	// RVA: 0x2825380 Offset: 0x2825380 VA: 0x2825380
	protected void UpdateSliderBar() { }

	// RVA: 0x28258E8 Offset: 0x28258E8 VA: 0x28258E8
	public void .ctor() { }

	// RVA: 0x28259A0 Offset: 0x28259A0 VA: 0x28259A0
	public void <>iFixBaseProxy_OnUIInit() { }
}
