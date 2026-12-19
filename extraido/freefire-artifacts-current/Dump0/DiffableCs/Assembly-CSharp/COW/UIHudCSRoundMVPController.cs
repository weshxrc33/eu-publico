// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSRoundMVPController : UIHudNameBaseController // TypeDefIndex: 16273
{

	// Fields
	protected UIHudCSRoundMVPView m_View; // 0x108
	private Vector3 m_AuthoredIconPosition; // 0x110
	private Vector3 m_AuthoredLabelPosition; // 0x11C
	private Quaternion m_AuthoredIconRotation; // 0x128
	private Quaternion m_AuthoredContainerRotation; // 0x138
	private UIWidget[] m_HeadSignWidgets; // 0x148
	private Transform m_HeadSignContainer; // 0x150
	private bool m_HasHeadSignBounds; // 0x158
	private int m_HeadSignLayoutSignature; // 0x15C
	private Vector3 m_HeadSignBottomCenter; // 0x160
	private bool m_IsWorldSpace; // 0x16C
	private bool m_ForceFirstRoundLayout; // 0x16D
	private Transform m_UIParent; // 0x170
	private Vector3 m_WorldContainerPosition; // 0x178
	private Vector3 m_WorldContainerScale; // 0x184
	private HMGPJFPFGNN m_PlayerID; // 0x190
	private bool m_IsDebugPreview; // 0x1A8
	private uint m_AttachedVFXUniqueID; // 0x1AC
	private CEPHHKLOMAI m_LastPhase; // 0x1B0
	private uint m_DelayCallHideMVPVFXID; // 0x1B4
	private int m_PlayerLayer; // 0x1B8
	private const float m_DelayCallHideMVPVFXTime = 5;
	private const int m_BattleBoardPanelDepth = 1001;
	private const int m_HeadSignPanelDepth = 1002;
	private const int m_HeadSignSortingOrder = 2;
	private const int m_HeadSignStartingRenderQueue = 3500;
	protected bool m_FirstRoundLayoutReady; // 0x1BC
	private Vector3 m_FirstRoundAnchor; // 0x1C0

	// Properties
	protected bool UsesFirstRoundWings { get; }

	// Methods

	// RVA: 0x1CE0080 Offset: 0x1CE0080 VA: 0x1CE0080
	protected bool get_UsesFirstRoundWings() { }

	// RVA: 0x1CE0150 Offset: 0x1CE0150 VA: 0x1CE0150 Slot: 78
	protected virtual void UpdateFirstRoundWings(bool visible) { }

	// RVA: 0x1CE01AC Offset: 0x1CE01AC VA: 0x1CE01AC Slot: 79
	protected virtual void SetFirstRoundWingsEnabled(bool enabled) { }

	// RVA: 0x1CE0208 Offset: 0x1CE0208 VA: 0x1CE0208 Slot: 80
	protected virtual void SetHeadSignAnchorVisible(bool visible) { }

	// RVA: 0x1CE0264 Offset: 0x1CE0264 VA: 0x1CE0264 Slot: 81
	protected virtual void OnHeadSignLayoutUpdated(bool worldSpace) { }

	// RVA: 0x1CE02C0 Offset: 0x1CE02C0 VA: 0x1CE02C0 Slot: 82
	protected virtual bool UpdateWorldHeadSignLayout() { }

	// RVA: 0x1CE0314 Offset: 0x1CE0314 VA: 0x1CE0314 Slot: 83
	protected virtual void SetAuthoredHeadVisible(bool visible) { }

	// RVA: 0x1CE0370 Offset: 0x1CE0370 VA: 0x1CE0370
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CE0414 Offset: 0x1CE0414 VA: 0x1CE0414
	public static Type GetControllerTypeByResID(ResourceID resID) { }

	// RVA: 0x1CE0574 Offset: 0x1CE0574 VA: 0x1CE0574
	public static Vector3 GetVFXLocalPosition() { }

	// RVA: 0x1CE05CC Offset: 0x1CE05CC VA: 0x1CE05CC
	public static Quaternion GetVFXLocalRotation() { }

	// RVA: 0x1CE0624 Offset: 0x1CE0624 VA: 0x1CE0624
	public static void GetVFXLocalPoseByResID(ResourceID resID, out Vector3 localPosition, out Quaternion localRotation) { }

	// RVA: 0x1CE07E4 Offset: 0x1CE07E4 VA: 0x1CE07E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CE0C80 Offset: 0x1CE0C80 VA: 0x1CE0C80
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1CE1194 Offset: 0x1CE1194 VA: 0x1CE1194
	private float GetHeadSignRemainingTime() { }

	// RVA: 0x1CE1568 Offset: 0x1CE1568 VA: 0x1CE1568 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CE1650 Offset: 0x1CE1650 VA: 0x1CE1650 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x1CE1C50 Offset: 0x1CE1C50 VA: 0x1CE1C50
	private void SetFirstRoundAnchorVisibility(bool visible) { }

	// RVA: 0x1CE1CFC Offset: 0x1CE1CFC VA: 0x1CE1CFC
	private void UpdateFirstRoundLayout(UIWidget baseAnchorWidget, UIWidget leaderboardBackground) { }

	// RVA: 0x1CE1F20 Offset: 0x1CE1F20 VA: 0x1CE1F20
	private Vector3 GetFirstRoundWidgetAnchor(UIWidget anchorWidget, float gap) { }

	// RVA: 0x1CE2304 Offset: 0x1CE2304 VA: 0x1CE2304
	private void AlignHeadSignInUI(Vector3 anchor) { }

	// RVA: 0x1CE24B8 Offset: 0x1CE24B8 VA: 0x1CE24B8
	private void LayoutHonorContent() { }

	// RVA: 0x1CE2994 Offset: 0x1CE2994 VA: 0x1CE2994
	private void RestoreAuthoredContentLayout() { }

	// RVA: 0x1CE2080 Offset: 0x1CE2080 VA: 0x1CE2080
	private int GetHeadSignLayoutSignature() { }

	// RVA: 0x1CE27CC Offset: 0x1CE27CC VA: 0x1CE27CC
	private void RefreshHeadSignBounds() { }

	// RVA: 0x1CE2B14 Offset: 0x1CE2B14 VA: 0x1CE2B14
	public void BindPlayer(HMGPJFPFGNN player_id) { }

	// RVA: 0x1CE2BB4 Offset: 0x1CE2BB4 VA: 0x1CE2BB4
	private void BindPlayerInternal(HMGPJFPFGNN player_id, bool debugPreview, bool forceFirstRoundLayout) { }

	// RVA: 0x1CE3004 Offset: 0x1CE3004 VA: 0x1CE3004
	private void EnterWorldSpace(Player player) { }

	// RVA: 0x1CE3340 Offset: 0x1CE3340 VA: 0x1CE3340
	private void EnterScreenSpace() { }

	// RVA: 0x1CE0F34 Offset: 0x1CE0F34 VA: 0x1CE0F34
	public void UnBindPlayer() { }

	// RVA: 0x1CE38B4 Offset: 0x1CE38B4 VA: 0x1CE38B4
	private void ShowPlayerMVP() { }

	// RVA: 0x1CE4304 Offset: 0x1CE4304 VA: 0x1CE4304
	private void RefreshLastHonorLabel() { }

	// RVA: 0x1CE4760 Offset: 0x1CE4760 VA: 0x1CE4760
	private void OnMVPVFXAttached(uint uniqueID, ResourceID resID, GameObject instance) { }

	// RVA: 0x1CE37B0 Offset: 0x1CE37B0 VA: 0x1CE37B0
	private static void RebindWidgetsToLocalPanel(GameObject root) { }

	// RVA: 0x1CE104C Offset: 0x1CE104C VA: 0x1CE104C
	public void DetachMVPVFX() { }

	// RVA: 0x1CE12DC Offset: 0x1CE12DC VA: 0x1CE12DC
	private void HideMVPContainer() { }

	// RVA: 0x1CE4A04 Offset: 0x1CE4A04 VA: 0x1CE4A04
	public void .ctor() { }

	// RVA: 0x1CE4A88 Offset: 0x1CE4A88 VA: 0x1CE4A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CE4A90 Offset: 0x1CE4A90 VA: 0x1CE4A90
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1CE4A98 Offset: 0x1CE4A98 VA: 0x1CE4A98
	public void <>iFixBaseProxy_LateUpdate() { }
}
