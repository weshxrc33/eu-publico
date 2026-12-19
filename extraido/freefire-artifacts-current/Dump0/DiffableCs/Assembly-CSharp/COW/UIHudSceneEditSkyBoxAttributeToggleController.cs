// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditSkyBoxAttributeToggleController : UIBaseController // TypeDefIndex: 18600
{

	// Fields
	private UIHudSceneEditSkyBoxAttributeToggleView m_View; // 0xB0
	private Action<string> m_ValueChangeCallback; // 0xB8
	private string m_CurValue; // 0xC0
	private string m_TipKey; // 0xC8

	// Properties
	private string CurValue { get; set; }

	// Methods

	// RVA: 0x28259A8 Offset: 0x28259A8 VA: 0x28259A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2825A5C Offset: 0x2825A5C VA: 0x2825A5C
	private void set_CurValue(string value) { }

	// RVA: 0x2825AF4 Offset: 0x2825AF4 VA: 0x2825AF4
	private string get_CurValue() { }

	// RVA: 0x2825B54 Offset: 0x2825B54 VA: 0x2825B54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2825DE8 Offset: 0x2825DE8 VA: 0x2825DE8
	public void InitShowData(string title, string curValue) { }

	// RVA: 0x2825F4C Offset: 0x2825F4C VA: 0x2825F4C
	public void RegisetrValueChangeCallback(Action<string> callBack) { }

	// RVA: 0x2825FBC Offset: 0x2825FBC VA: 0x2825FBC
	private void OnToggleSwitchClick() { }

	// RVA: 0x28261B4 Offset: 0x28261B4 VA: 0x28261B4
	private void OnClickHintButton() { }

	// RVA: 0x28263D8 Offset: 0x28263D8 VA: 0x28263D8
	public void .ctor() { }

	// RVA: 0x2826480 Offset: 0x2826480 VA: 0x2826480
	public void <>iFixBaseProxy_OnUIInit() { }
}
