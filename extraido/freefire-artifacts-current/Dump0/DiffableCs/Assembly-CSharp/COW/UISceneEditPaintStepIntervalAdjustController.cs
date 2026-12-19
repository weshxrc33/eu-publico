// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditPaintStepIntervalAdjustController : UIBaseController // TypeDefIndex: 23389
{

	// Fields
	private SceneEditPaintTool mPaintTool; // 0xB0
	private SceneEditAgent mAgent; // 0xB8
	public Action<bool> m_OnSelectedCallback; // 0xC0
	private UISceneEditPaintStepIntervalAdjustView m_View; // 0xC8
	private bool m_IsSelect; // 0xD0
	private List<float> mXIntervalList; // 0xD8
	private List<float> mZIntervalList; // 0xE0
	private float mSliderLen; // 0xE8
	private List<GameObject> m_IndicatorCacheX; // 0xF0
	private List<GameObject> m_IndicatorCacheZ; // 0xF8

	// Properties
	private SceneEditPaintTool PaintTool { get; }
	private SceneEditAgent Agent { get; }
	private float INTERVAL_MAX { get; }
	public bool IsSelect { get; set; }

	// Methods

	// RVA: 0x3F55568 Offset: 0x3F55568 VA: 0x3F55568
	private SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x3F55674 Offset: 0x3F55674 VA: 0x3F55674
	private SceneEditAgent get_Agent() { }

	// RVA: 0x3F55784 Offset: 0x3F55784 VA: 0x3F55784
	private float get_INTERVAL_MAX() { }

	// RVA: 0x3F557F0 Offset: 0x3F557F0 VA: 0x3F557F0
	public bool get_IsSelect() { }

	// RVA: 0x3F55850 Offset: 0x3F55850 VA: 0x3F55850
	public void set_IsSelect(bool value) { }

	// RVA: 0x3F55A60 Offset: 0x3F55A60 VA: 0x3F55A60
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F55B0C Offset: 0x3F55B0C VA: 0x3F55B0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F56114 Offset: 0x3F56114 VA: 0x3F56114 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F56188 Offset: 0x3F56188 VA: 0x3F56188
	private float GetIntervalValue(float value) { }

	// RVA: 0x3F562A8 Offset: 0x3F562A8 VA: 0x3F562A8
	private float GetIntervalPercent(float value) { }

	// RVA: 0x3F563BC Offset: 0x3F563BC VA: 0x3F563BC
	private void OnSliderXChange() { }

	// RVA: 0x3F5645C Offset: 0x3F5645C VA: 0x3F5645C
	private void OnSliderZChange() { }

	// RVA: 0x3F564FC Offset: 0x3F564FC VA: 0x3F564FC
	private void OnInputXSubmit() { }

	// RVA: 0x3F565A8 Offset: 0x3F565A8 VA: 0x3F565A8
	private void OnInputZSubmit() { }

	// RVA: 0x3F56654 Offset: 0x3F56654 VA: 0x3F56654
	private void OnStartChangeSlider() { }

	// RVA: 0x3F56704 Offset: 0x3F56704 VA: 0x3F56704
	private void OnStopChangeSlider() { }

	// RVA: 0x3F56A60 Offset: 0x3F56A60 VA: 0x3F56A60
	public void RegisterStepSelectedCallback(Action<bool> callback) { }

	// RVA: 0x3F56B68 Offset: 0x3F56B68 VA: 0x3F56B68
	public void RefreshUIByPaintState() { }

	// RVA: 0x3F56CA8 Offset: 0x3F56CA8 VA: 0x3F56CA8
	public void RefreshSolidOrHollowShow() { }

	// RVA: 0x3F56D90 Offset: 0x3F56D90 VA: 0x3F56D90
	public void RefreshCtrlByInterval() { }

	// RVA: 0x3F56F30 Offset: 0x3F56F30 VA: 0x3F56F30
	public void RefreshIndicatorByItems() { }

	// RVA: 0x3F577CC Offset: 0x3F577CC VA: 0x3F577CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F57928 Offset: 0x3F57928 VA: 0x3F57928
	private void <OnUIInit>b__15_0() { }

	// RVA: 0x3F579A4 Offset: 0x3F579A4 VA: 0x3F579A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F579AC Offset: 0x3F579AC VA: 0x3F579AC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 23388
{

	// Fields
	public float valueX; // 0x10
	public float valueZ; // 0x14

	// Methods

	// RVA: 0x3F56A58 Offset: 0x3F56A58 VA: 0x3F56A58
	public void .ctor() { }

	// RVA: 0x3F579B4 Offset: 0x3F579B4 VA: 0x3F579B4
	internal float <OnStopChangeSlider>b__0(float x) { }

	// RVA: 0x3F579C0 Offset: 0x3F579C0 VA: 0x3F579C0
	internal float <OnStopChangeSlider>b__1(float z) { }
}
