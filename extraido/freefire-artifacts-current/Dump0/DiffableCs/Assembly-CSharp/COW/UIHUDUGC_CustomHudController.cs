// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_CustomHudController : UIBaseController, IUIHUDBaseController // TypeDefIndex: 19577
{

	// Fields
	private UGCHudPrefabRoot m_PrefabRoot; // 0xB0
	private UGCCustomHudRepItem m_ViewData; // 0xB8
	private UGCEntityRepItem m_UGCEntityRepItem; // 0xC0
	public UIPanel m_Panel; // 0xC8
	private Dictionary<string, UIHUDUGC_BaseController> m_AllChildrenWidgets; // 0xD0
	private string m_EntityID; // 0xD8
	private uint m_HudId; // 0xE0
	private int m_InitDepth; // 0xE4
	public List<UIHUDUGC_BaseController> Children; // 0xE8
	private List<UIHUDUGC_BaseController> m_PendingFlushControllers; // 0xF0
	public bool NeedRefreshDepth; // 0xF8
	public bool NeedRefreshSizeAndPosition; // 0xF9
	public bool NeedRefreshLayer; // 0xFA
	private bool m_OpenPlayerView; // 0xFB
	private bool m_InScene; // 0xFC
	private int m_CachedLayer; // 0x100
	private Camera m_FollowCamera; // 0x108
	private Camera m_UICamera; // 0x110
	private MultiBillboard m_SceneUIBillboard; // 0x118
	private bool m_SceneUIIsBillboard; // 0x120
	private UGCDistanceVisibilityRuntime m_DistanceVisibilityRuntime; // 0x128
	private bool m_ForcedHiddenByCameraMode; // 0x130
	private int prefabIDOldValue; // 0x134

	// Properties
	public UGCHudPrefabRoot PrefabRoot { get; }
	private int ExpectedLayer { get; }

	// Methods

	// RVA: 0x2C452F0 Offset: 0x2C452F0 VA: 0x2C452F0
	public UGCHudPrefabRoot get_PrefabRoot() { }

	// RVA: 0x2C45348 Offset: 0x2C45348 VA: 0x2C45348
	private int get_ExpectedLayer() { }

	// RVA: 0x2C453B8 Offset: 0x2C453B8 VA: 0x2C453B8
	public void AddChildWidget(string entityID, UIHUDUGC_BaseController ctrl) { }

	// RVA: 0x2C4546C Offset: 0x2C4546C VA: 0x2C4546C
	public static UIHUDUGC_CustomHudController Rebuild(string entityID, Transform parent, int layer, int initDepth) { }

	// RVA: 0x2C45644 Offset: 0x2C45644 VA: 0x2C45644
	public static UIHUDUGC_CustomHudController GetOrAdd(GameObject go) { }

	// RVA: 0x2C45C54 Offset: 0x2C45C54 VA: 0x2C45C54 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C457A8 Offset: 0x2C457A8 VA: 0x2C457A8
	private void Init(int initDepth) { }

	// RVA: 0x2C45FA4 Offset: 0x2C45FA4 VA: 0x2C45FA4
	public void InitHudInfo() { }

	// RVA: 0x2C4582C Offset: 0x2C4582C VA: 0x2C4582C Slot: 56
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C45E54 Offset: 0x2C45E54 VA: 0x2C45E54 Slot: 57
	public void DestroyEntity() { }

	// RVA: 0x2C46EAC Offset: 0x2C46EAC VA: 0x2C46EAC
	public void RemoveWidgetEntity(string entityID) { }

	// RVA: 0x2C46F54 Offset: 0x2C46F54 VA: 0x2C46F54 Slot: 58
	protected virtual void OnOpenStateChanged(bool value) { }

	// RVA: 0x2C4700C Offset: 0x2C4700C VA: 0x2C4700C
	private void OnPrefabIDChanged(int cur) { }

	// RVA: 0x2C46AF8 Offset: 0x2C46AF8 VA: 0x2C46AF8
	public void RebuildRoot() { }

	// RVA: 0x2C472CC Offset: 0x2C472CC VA: 0x2C472CC
	private void OnDepthChanged(int cur) { }

	// RVA: 0x2C474BC Offset: 0x2C474BC VA: 0x2C474BC
	private void OnOpenPlayerViewChanged(bool cur) { }

	// RVA: 0x2C47538 Offset: 0x2C47538 VA: 0x2C47538
	private void OnWorldPositionChanged(Vector3 cur) { }

	// RVA: 0x2C4761C Offset: 0x2C4761C VA: 0x2C4761C
	private void RefreshPlayerViewPosition(Vector3 cur) { }

	// RVA: 0x2C47BAC Offset: 0x2C47BAC VA: 0x2C47BAC
	private void OnRotationChanged(Vector3 cur) { }

	// RVA: 0x2C47C80 Offset: 0x2C47C80 VA: 0x2C47C80
	private void OnScaleChanged(Vector3 cur) { }

	// RVA: 0x2C47E0C Offset: 0x2C47E0C VA: 0x2C47E0C
	private void OnInSceneChanged(bool cur) { }

	// RVA: 0x2C47174 Offset: 0x2C47174 VA: 0x2C47174
	private void OnSceneUIIsBillboardChanged(bool cur) { }

	// RVA: 0x2C47EA0 Offset: 0x2C47EA0 VA: 0x2C47EA0
	private void RefreshSceneUIBillboard() { }

	// RVA: 0x2C481D0 Offset: 0x2C481D0 VA: 0x2C481D0
	private void RefreshLayer() { }

	// RVA: 0x2C48450 Offset: 0x2C48450 VA: 0x2C48450
	private void InorderSetLayer(UIHUDUGC_BaseController ctrl, int layer) { }

	// RVA: 0x2C48670 Offset: 0x2C48670 VA: 0x2C48670
	public UGCUIBehaviour FindWidget(string widgetId) { }

	// RVA: 0x2C4874C Offset: 0x2C4874C VA: 0x2C4874C
	private void Update() { }

	// RVA: 0x2C48944 Offset: 0x2C48944 VA: 0x2C48944
	public void RequestFlushPendingChanges(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2C48A94 Offset: 0x2C48A94 VA: 0x2C48A94
	public void RemoveFlushPendingChanges(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2C48804 Offset: 0x2C48804 VA: 0x2C48804
	private void FlushPendingChanges() { }

	// RVA: 0x2C4650C Offset: 0x2C4650C VA: 0x2C4650C
	public void RefreshDepthAndSize() { }

	// RVA: 0x2C471E0 Offset: 0x2C471E0 VA: 0x2C471E0
	private void AttachDistanceVisibilityRuntime() { }

	// RVA: 0x2C493B0 Offset: 0x2C493B0 VA: 0x2C493B0
	private void DetachDistanceVisibilityRuntime() { }

	// RVA: 0x2C47AD4 Offset: 0x2C47AD4 VA: 0x2C47AD4
	private void NotifyDistanceVisibilityExternalAlphaChanged() { }

	// RVA: 0x2C47D34 Offset: 0x2C47D34 VA: 0x2C47D34
	private void NotifyDistanceVisibilityExternalScaleChanged() { }

	// RVA: 0x2C48B50 Offset: 0x2C48B50 VA: 0x2C48B50
	private Vector2Int InorderSetDepth(UIHUDUGC_BaseController ctrl, Vector2Int depth, int stepDepth) { }

	// RVA: 0x2C49044 Offset: 0x2C49044 VA: 0x2C49044
	public void InorderSetSizeAndPosition(UIHUDUGC_BaseController ctrl, UIHUDUGC_BaseController parentCtrl, bool parentDirty) { }

	// RVA: 0x2C494B8 Offset: 0x2C494B8 VA: 0x2C494B8
	public void SetForcedHiddenByCameraMode(bool forceHidden) { }

	// RVA: 0x2C49564 Offset: 0x2C49564 VA: 0x2C49564
	public void .ctor() { }

	// RVA: 0x2C496A0 Offset: 0x2C496A0 VA: 0x2C496A0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19576
{

	// Fields
	public static readonly UIHUDUGC_CustomHudController.<>c <>9; // 0x0
	public static Comparison<UIHUDUGC_BaseController> <>9__55_1; // 0x8
	public static Comparison<UIHUDUGC_BaseController> <>9__55_0; // 0x10
	public static Comparison<UIHUDUGC_BaseController> <>9__60_0; // 0x18
	public static Comparison<UIHUDUGC_BaseController> <>9__61_0; // 0x20

	// Methods

	// RVA: 0x2C496A8 Offset: 0x2C496A8 VA: 0x2C496A8
	private static void .cctor() { }

	// RVA: 0x2C4970C Offset: 0x2C4970C VA: 0x2C4970C
	public void .ctor() { }

	// RVA: 0x2C49714 Offset: 0x2C49714 VA: 0x2C49714
	internal int <RefreshDepthAndSize>b__55_1(UIHUDUGC_BaseController a, UIHUDUGC_BaseController b) { }

	// RVA: 0x2C49740 Offset: 0x2C49740 VA: 0x2C49740
	internal int <RefreshDepthAndSize>b__55_0(UIHUDUGC_BaseController a, UIHUDUGC_BaseController b) { }

	// RVA: 0x2C4976C Offset: 0x2C4976C VA: 0x2C4976C
	internal int <InorderSetDepth>b__60_0(UIHUDUGC_BaseController a, UIHUDUGC_BaseController b) { }

	// RVA: 0x2C49798 Offset: 0x2C49798 VA: 0x2C49798
	internal int <InorderSetSizeAndPosition>b__61_0(UIHUDUGC_BaseController a, UIHUDUGC_BaseController b) { }
}
