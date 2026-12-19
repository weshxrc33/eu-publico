// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditPaintStepAreaDrawController : UIBaseController // TypeDefIndex: 23387
{

	// Fields
	private SceneEditPaintTool mPaintTool; // 0xB0
	private bool m_IsSelect; // 0xB8
	public Action<bool> m_OnSelectedCallback; // 0xC0
	private UISceneEditPaintStepAreaDrawView m_View; // 0xC8

	// Properties
	private SceneEditPaintTool PaintTool { get; }
	public bool IsSelect { get; set; }

	// Methods

	// RVA: 0x3F54614 Offset: 0x3F54614 VA: 0x3F54614
	private SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x3F54730 Offset: 0x3F54730 VA: 0x3F54730
	public bool get_IsSelect() { }

	// RVA: 0x3F54790 Offset: 0x3F54790 VA: 0x3F54790
	public void set_IsSelect(bool value) { }

	// RVA: 0x3F549A0 Offset: 0x3F549A0 VA: 0x3F549A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F54A4C Offset: 0x3F54A4C VA: 0x3F54A4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F54D5C Offset: 0x3F54D5C VA: 0x3F54D5C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F54DD0 Offset: 0x3F54DD0 VA: 0x3F54DD0
	public void RegisterStepSelectedCallback(Action<bool> callback) { }

	// RVA: 0x3F54ED8 Offset: 0x3F54ED8 VA: 0x3F54ED8
	private void OnRedrawBtnClick() { }

	// RVA: 0x3F54F48 Offset: 0x3F54F48 VA: 0x3F54F48
	public void RefreshUIByPaintState() { }

	// RVA: 0x3F550F4 Offset: 0x3F550F4 VA: 0x3F550F4
	public void RefreshUIByPaintShapeAndSolidOrHollow() { }

	// RVA: 0x3F553A0 Offset: 0x3F553A0 VA: 0x3F553A0
	public void ShowWarning() { }

	// RVA: 0x3F55454 Offset: 0x3F55454 VA: 0x3F55454
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F554DC Offset: 0x3F554DC VA: 0x3F554DC
	private void <OnUIInit>b__10_0() { }

	// RVA: 0x3F55558 Offset: 0x3F55558 VA: 0x3F55558
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F55560 Offset: 0x3F55560 VA: 0x3F55560
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
