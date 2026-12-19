// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_3DContainerController : UIHUDUGC_WidgetBaseController // TypeDefIndex: 19547
{

	// Fields
	public UGCHud3DContainer m_Container; // 0xB0
	private UGCHud3DContainerRepItem m_ContainerCmpt; // 0xB8
	private string m_ResourceID; // 0xC0
	private const string PREFABID_PREFIX_REGEX = "/\\d*/";
	private string m_GOEntityID; // 0xC8
	private List<UGCEffectEntityRepItem> m_EffectList; // 0xD0
	private UGCGameObject m_GameObjectRes; // 0xD8
	private string m_LoadingGameObjectResID; // 0xE0

	// Methods

	// RVA: 0x2C253D0 Offset: 0x2C253D0 VA: 0x2C253D0 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2C25480 Offset: 0x2C25480 VA: 0x2C25480
	private void ReleaseGameObjectRes() { }

	// RVA: 0x2C2576C Offset: 0x2C2576C VA: 0x2C2576C Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2C25988 Offset: 0x2C25988 VA: 0x2C25988 Slot: 9
	public override void DestroyEntity() { }

	// RVA: 0x2C25AD4 Offset: 0x2C25AD4 VA: 0x2C25AD4 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2C25ED4 Offset: 0x2C25ED4 VA: 0x2C25ED4
	public void OnResourceIDChanged(string id) { }

	// RVA: 0x2C25B80 Offset: 0x2C25B80 VA: 0x2C25B80
	protected void OnScaleChanged(Vector3 cur) { }

	// RVA: 0x2C25C9C Offset: 0x2C25C9C VA: 0x2C25C9C
	protected void OnRotationChanged(Vector3 cur) { }

	// RVA: 0x2C25DB8 Offset: 0x2C25DB8 VA: 0x2C25DB8
	protected void OnPositionChanged(Vector3 cur) { }

	// RVA: 0x2C26014 Offset: 0x2C26014 VA: 0x2C26014 Slot: 32
	protected override void TryBindWidget() { }

	// RVA: 0x2C26C44 Offset: 0x2C26C44 VA: 0x2C26C44
	private bool IsPrefabID(string resourceID) { }

	// RVA: 0x2C265FC Offset: 0x2C265FC VA: 0x2C265FC
	private void TryCreate3DGameObject() { }

	// RVA: 0x2C270AC Offset: 0x2C270AC VA: 0x2C270AC Slot: 33
	public override void DynamicCreateWidget(Transform parent) { }

	// RVA: 0x2C26D18 Offset: 0x2C26D18 VA: 0x2C26D18
	private void RegisterRepChangeEvent(string entityID, UGCRuntime ugcRuntime, IUGCModuleTransform trs) { }

	// RVA: 0x2C2553C Offset: 0x2C2553C VA: 0x2C2553C
	private void UnRegisterRepChangeEvent() { }

	// RVA: 0x2C276E8 Offset: 0x2C276E8 VA: 0x2C276E8
	public void OnEffectTypeChanged(string valueNew) { }

	// RVA: 0x2C26B54 Offset: 0x2C26B54 VA: 0x2C26B54
	public void RefreshHudDepth() { }

	// RVA: 0x2C277E4 Offset: 0x2C277E4 VA: 0x2C277E4
	public void .ctor() { }

	// RVA: 0x2C2789C Offset: 0x2C2789C VA: 0x2C2789C
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2C278A4 Offset: 0x2C278A4 VA: 0x2C278A4
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C278AC Offset: 0x2C278AC VA: 0x2C278AC
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2C278B4 Offset: 0x2C278B4 VA: 0x2C278B4
	public void <>iFixBaseProxy_TryBindWidget() { }

	// RVA: 0x2C278BC Offset: 0x2C278BC VA: 0x2C278BC
	public void <>iFixBaseProxy_DynamicCreateWidget(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 19546
{

	// Fields
	public UIHUDUGC_3DContainerController <>4__this; // 0x10
	public string loadingGameObjectResID; // 0x18

	// Methods

	// RVA: 0x2C278C4 Offset: 0x2C278C4 VA: 0x2C278C4
	public void .ctor() { }

	// RVA: 0x2C278CC Offset: 0x2C278CC VA: 0x2C278CC
	internal void <TryCreate3DGameObject>b__0(bool succ, UGCGameObject resObj) { }
}
