// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudRoutePlanningMapMarkerController : UIManagedMapContentIconController // TypeDefIndex: 18026
{

	// Fields
	private const int m_PointingStateIconsMaxDepth = 44;
	private const int m_PointingStateBgMaxDepth = 43;
	private const int m_DotLineMaxDepth = 30;
	private const int m_TeamMemberPointingStateDepthOffset = 3;
	private const int m_TeamMemberDotLienDepthOffset = 1;
	private const float m_MinimapScaleFactor = 0.55;
	private const float m_NotPassedMarkerAlpha = 1;
	private const float m_PassedMarkerAlpha = 0.5;
	private UIHudRoutePlanningMapMarkerView m_View; // 0xB0
	private UIHudRoutePlanningMapMarkerViewData m_ViewData; // 0xB8

	// Methods

	// RVA: 0x2602C68 Offset: 0x2602C68 VA: 0x2602C68 Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x2602E00 Offset: 0x2602E00 VA: 0x2602E00
	public static ResourceID GetResourceID() { }

	// RVA: 0x2602EB4 Offset: 0x2602EB4 VA: 0x2602EB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2603044 Offset: 0x2603044 VA: 0x2603044 Slot: 61
	public override void SetLocalRotation(Quaternion localRotation) { }

	// RVA: 0x2603170 Offset: 0x2603170 VA: 0x2603170 Slot: 62
	public override void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x2603370 Offset: 0x2603370 VA: 0x2603370 Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x26036A8 Offset: 0x26036A8 VA: 0x26036A8
	public bool IsReached() { }

	// RVA: 0x2603710 Offset: 0x2603710 VA: 0x2603710
	public uint GetMarkerUUID() { }

	// RVA: 0x2603778 Offset: 0x2603778 VA: 0x2603778
	public void SetAsWaypoint(UIHudRoutePlanningMapMarkerController target) { }

	// RVA: 0x2603E94 Offset: 0x2603E94 VA: 0x2603E94
	public void SetAsEndpoint() { }

	// RVA: 0x2603F04 Offset: 0x2603F04 VA: 0x2603F04
	public void SetReached(bool reached) { }

	// RVA: 0x2603F74 Offset: 0x2603F74 VA: 0x2603F74
	public void UpdatePassedMarkerAlpha(UIHudRoutePlanningMapMarkerController nextMarker) { }

	// RVA: 0x2603B70 Offset: 0x2603B70 VA: 0x2603B70
	private void UpdatePointingStateIconsWithState(ERoutePlanningMarkerState state) { }

	// RVA: 0x2603CA8 Offset: 0x2603CA8 VA: 0x2603CA8
	private void UpdatePassedMarkerAlphaInternal(UIHudRoutePlanningMapMarkerController nextMarker) { }

	// RVA: 0x2603FE0 Offset: 0x2603FE0 VA: 0x2603FE0
	private void SetPointingStateIconsColor(Color color) { }

	// RVA: 0x26034BC Offset: 0x26034BC VA: 0x26034BC
	private void SetPointingStateIconsColorWithIndex(int teamIndex) { }

	// RVA: 0x2603578 Offset: 0x2603578 VA: 0x2603578
	private void SetDepthsWithIndex(int teamIndex) { }

	// RVA: 0x2602CD8 Offset: 0x2602CD8 VA: 0x2602CD8
	private void SetupDefaultState() { }

	// RVA: 0x2604138 Offset: 0x2604138 VA: 0x2604138
	public void .ctor() { }

	// RVA: 0x26041C0 Offset: 0x26041C0 VA: 0x26041C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26041C8 Offset: 0x26041C8 VA: 0x26041C8
	public void <>iFixBaseProxy_SetLocalRotation(Quaternion P0) { }

	// RVA: 0x26041CC Offset: 0x26041CC VA: 0x26041CC
	public void <>iFixBaseProxy_SetLocalScale(Vector3 P0) { }

	// RVA: 0x26041D0 Offset: 0x26041D0 VA: 0x26041D0
	public void <>iFixBaseProxy_SetViewData(object P0) { }
}
