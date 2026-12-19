// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditTransformVector3Controller : UIBaseController // TypeDefIndex: 18511
{

	// Fields
	private UIHudSceneEditItemTransformVector3View m_View; // 0xB0
	private EAdjustType m_AdjustType; // 0xB8
	private SceneEditObjectBase m_ModifyObj; // 0xC0
	private List<UISprite> m_PreciseContainer; // 0xC8
	private List<BoxCollider> m_PreciseCollider; // 0xD0
	private Vector3 m_PreciseData; // 0xD8
	private SceneEditAgent m_Agent; // 0xE8
	private WorkshopSceneData m_WorkshopSceneData; // 0xF0

	// Properties
	private SceneEditAgent Agent { get; }
	private WorkshopSceneData WorkshopSceneData { get; }

	// Methods

	// RVA: 0x27CE30C Offset: 0x27CE30C VA: 0x27CE30C
	private SceneEditAgent get_Agent() { }

	// RVA: 0x27CE41C Offset: 0x27CE41C VA: 0x27CE41C
	private WorkshopSceneData get_WorkshopSceneData() { }

	// RVA: 0x27CE4E4 Offset: 0x27CE4E4 VA: 0x27CE4E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x27CE598 Offset: 0x27CE598 VA: 0x27CE598 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27CBD78 Offset: 0x27CBD78 VA: 0x27CBD78
	public void SetViewData(EAdjustType adjustType, SceneEditObjectBase modifyObj) { }

	// RVA: 0x27CED7C Offset: 0x27CED7C VA: 0x27CED7C
	private void OnSubmitInput(Axis axis) { }

	// RVA: 0x27CEF68 Offset: 0x27CEF68 VA: 0x27CEF68
	private void SetModifyObjData(float target, Axis axis) { }

	[IDTag(0)]
	// RVA: 0x27CEC00 Offset: 0x27CEC00 VA: 0x27CEC00
	private void UpdatePreciseCoordinate() { }

	[IDTag(1)]
	// RVA: 0x27CF288 Offset: 0x27CF288 VA: 0x27CF288
	private void UpdatePreciseCoordinate(Vector3 data) { }

	// RVA: 0x27CF428 Offset: 0x27CF428 VA: 0x27CF428
	private void OnMoveDelegate() { }

	// RVA: 0x27CF4C4 Offset: 0x27CF4C4 VA: 0x27CF4C4
	private void OnRotateDelegate() { }

	// RVA: 0x27CF534 Offset: 0x27CF534 VA: 0x27CF534
	private void OnScaleDelegate() { }

	// RVA: 0x27CF5A4 Offset: 0x27CF5A4 VA: 0x27CF5A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x27CF7D4 Offset: 0x27CF7D4 VA: 0x27CF7D4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27CF85C Offset: 0x27CF85C VA: 0x27CF85C
	private void <OnUIInit>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x27CF864 Offset: 0x27CF864 VA: 0x27CF864
	private void <OnUIInit>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x27CF86C Offset: 0x27CF86C VA: 0x27CF86C
	private void <OnUIInit>b__13_2() { }

	// RVA: 0x27CF874 Offset: 0x27CF874 VA: 0x27CF874
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27CF87C Offset: 0x27CF87C VA: 0x27CF87C
	public void <>iFixBaseProxy_OnUIClose() { }
}
