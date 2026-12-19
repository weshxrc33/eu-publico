// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditSkyBoxAttributeColorController : UIBaseController // TypeDefIndex: 18597
{

	// Fields
	private UIHudSceneEditSkyBoxAttributeColorView m_View; // 0xB0
	private UIHudBlockEditColorSetterWndController m_ColorWnd; // 0xB8
	private Action<string> m_ValueChangeCallback; // 0xC0
	private string m_CurValue; // 0xC8
	private float m_OriginalAlpha; // 0xD0

	// Properties
	private string CurValue { get; set; }
	private Color CurColor { get; set; }
	public float OriginalAlpha { get; set; }

	// Methods

	// RVA: 0x2822C88 Offset: 0x2822C88 VA: 0x2822C88
	public static ResourceID GetResourceID() { }

	// RVA: 0x2822D3C Offset: 0x2822D3C VA: 0x2822D3C
	private void set_CurValue(string value) { }

	// RVA: 0x2822DD4 Offset: 0x2822DD4 VA: 0x2822DD4
	private string get_CurValue() { }

	// RVA: 0x2822E34 Offset: 0x2822E34 VA: 0x2822E34
	private Color get_CurColor() { }

	// RVA: 0x2822EBC Offset: 0x2822EBC VA: 0x2822EBC
	private void set_CurColor(Color value) { }

	// RVA: 0x2823004 Offset: 0x2823004 VA: 0x2823004
	public float get_OriginalAlpha() { }

	// RVA: 0x2823064 Offset: 0x2823064 VA: 0x2823064
	public void set_OriginalAlpha(float value) { }

	// RVA: 0x282315C Offset: 0x282315C VA: 0x282315C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2823390 Offset: 0x2823390 VA: 0x2823390 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2823494 Offset: 0x2823494 VA: 0x2823494
	public void InitShowData(string title, string curValue) { }

	// RVA: 0x2823600 Offset: 0x2823600 VA: 0x2823600
	public void OnColorBtnClick() { }

	// RVA: 0x28239D4 Offset: 0x28239D4 VA: 0x28239D4
	public void RegisetrValueChangeCallback(Action<string> callBack) { }

	// RVA: 0x2823A44 Offset: 0x2823A44 VA: 0x2823A44
	private void OnLogClick() { }

	// RVA: 0x2823B54 Offset: 0x2823B54 VA: 0x2823B54
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2823BEC Offset: 0x2823BEC VA: 0x2823BEC
	private void <OnColorBtnClick>b__18_0(Color value) { }

	// RVA: 0x2823C58 Offset: 0x2823C58 VA: 0x2823C58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2823C60 Offset: 0x2823C60 VA: 0x2823C60
	public void <>iFixBaseProxy_OnUIClose() { }
}
