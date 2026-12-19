// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunPrivilegeTimelineController : UIBaseController // TypeDefIndex: 16664
{

	// Fields
	private UIEvoGunPrivilegeTimelineView m_View; // 0xB0
	private readonly List<UIEvoGunPrivilegeLevelItemController> m_LevelPool; // 0xB8
	private readonly List<EvoGunPrivilegeLevelData> m_SortedLevelData; // 0xC0
	private readonly List<UISprite> m_RailSegments; // 0xC8
	private EvoGunPrivilegeTimelineData m_Data; // 0xD0
	private IEvoGunPrivilegeInteractionHost m_InteractionHost; // 0xD8
	private UIEvoGunPrivilegeArcLayout m_Layout; // 0xE0
	private int m_ActiveLevelCount; // 0xE8
	private bool m_HasSelection; // 0xEC
	private PrivilegeKey m_SelectedKey; // 0xF0
	private bool m_ArcDirty; // 0xF8
	private float m_LastClipOffsetY; // 0xFC
	private uint m_FocusSkinId; // 0x100
	private UIEvoGunPrivilegeLevelItemController m_ProgressLevel; // 0x108

	// Methods

	// RVA: 0x1E9FA74 Offset: 0x1E9FA74 VA: 0x1E9FA74
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E9FB20 Offset: 0x1E9FB20 VA: 0x1E9FB20
	public void SetPanelDepth(int depth) { }

	// RVA: 0x1E9FC1C Offset: 0x1E9FC1C VA: 0x1E9FC1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EA01B4 Offset: 0x1EA01B4 VA: 0x1EA01B4 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x1EA0310 Offset: 0x1EA0310 VA: 0x1EA0310
	public void SetData(EvoGunPrivilegeTimelineData data, IEvoGunPrivilegeInteractionHost interactionHost) { }

	// RVA: 0x1EA05C8 Offset: 0x1EA05C8 VA: 0x1EA05C8
	public void SetDataWithoutDefaultSelection(EvoGunPrivilegeTimelineData data, IEvoGunPrivilegeInteractionHost interactionHost) { }

	// RVA: 0x1EA064C Offset: 0x1EA064C VA: 0x1EA064C
	public void SetDataAtInitialPosition(EvoGunPrivilegeTimelineData data, IEvoGunPrivilegeInteractionHost interactionHost) { }

	[IDTag(0)]
	// RVA: 0x1EA0394 Offset: 0x1EA0394 VA: 0x1EA0394
	private void SetData(EvoGunPrivilegeTimelineData data, IEvoGunPrivilegeInteractionHost interactionHost, bool selectDefaultPrivilege, bool showHighestLevel) { }

	[IDTag(1)]
	// RVA: 0x1EA1800 Offset: 0x1EA1800 VA: 0x1EA1800
	public bool SelectPrivilege(PrivilegeKey key, bool ensureVisible = true) { }

	// RVA: 0x1EA1C74 Offset: 0x1EA1C74 VA: 0x1EA1C74
	public void ClearSelection() { }

	// RVA: 0x1EA1D4C Offset: 0x1EA1D4C VA: 0x1EA1D4C
	public void SetPreviewLevelClaimState(EvoGunPrivilegeLevelData selectedLevelData) { }

	// RVA: 0x1EA1F00 Offset: 0x1EA1F00 VA: 0x1EA1F00
	public void FocusLevel(uint skinId) { }

	// RVA: 0x1EA2284 Offset: 0x1EA2284 VA: 0x1EA2284
	public void ClearFocus() { }

	// RVA: 0x1EA22E4 Offset: 0x1EA22E4 VA: 0x1EA22E4
	public void RelayoutAfterShow() { }

	// RVA: 0x1EA23B0 Offset: 0x1EA23B0 VA: 0x1EA23B0
	public bool PlayUnlockFeedback(uint skinId) { }

	// RVA: 0x1EA0E30 Offset: 0x1EA0E30 VA: 0x1EA0E30
	private UIEvoGunPrivilegeLevelItemController FindLevel(uint skinId) { }

	// RVA: 0x1EA0FB0 Offset: 0x1EA0FB0 VA: 0x1EA0FB0
	private void RefreshFocusPosition(UIEvoGunPrivilegeLevelItemController level) { }

	// RVA: 0x1EA201C Offset: 0x1EA201C VA: 0x1EA201C
	private void CenterLevel(UIEvoGunPrivilegeLevelItemController level) { }

	// RVA: 0x1E9FFC0 Offset: 0x1E9FFC0 VA: 0x1E9FFC0
	private void ResetVisualState() { }

	// RVA: 0x1EA06D8 Offset: 0x1EA06D8 VA: 0x1EA06D8
	private void BuildSortedLevelData() { }

	// RVA: 0x1EA2620 Offset: 0x1EA2620 VA: 0x1EA2620
	private static int CompareLevelDescending(EvoGunPrivilegeLevelData left, EvoGunPrivilegeLevelData right) { }

	// RVA: 0x1EA0918 Offset: 0x1EA0918 VA: 0x1EA0918
	private void RefreshLevelItems() { }

	// RVA: 0x1EA26A4 Offset: 0x1EA26A4 VA: 0x1EA26A4
	private bool CanUpgradeNextLevel() { }

	// RVA: 0x1EA27A8 Offset: 0x1EA27A8 VA: 0x1EA27A8
	private UIEvoGunPrivilegeLevelItemController GetOrCreateLevel(int index) { }

	// RVA: 0x1EA124C Offset: 0x1EA124C VA: 0x1EA124C
	private void RefreshInitialPosition() { }

	// RVA: 0x1EA0C58 Offset: 0x1EA0C58 VA: 0x1EA0C58
	private UIEvoGunPrivilegeLevelItemController FindCurrentLevel() { }

	// RVA: 0x1EA10CC Offset: 0x1EA10CC VA: 0x1EA10CC
	private void RefreshHighestPrivilegePosition() { }

	// RVA: 0x1EA13F0 Offset: 0x1EA13F0 VA: 0x1EA13F0
	private void RefreshRail() { }

	// RVA: 0x1EA29EC Offset: 0x1EA29EC VA: 0x1EA29EC
	private bool RefreshRailImage(float baseX, float halfHeight) { }

	// RVA: 0x1EA2E68 Offset: 0x1EA2E68 VA: 0x1EA2E68
	private void RefreshRailProgressImage() { }

	// RVA: 0x1EA3684 Offset: 0x1EA3684 VA: 0x1EA3684
	private void RefreshRailProgress() { }

	// RVA: 0x1EA24FC Offset: 0x1EA24FC VA: 0x1EA24FC
	private void HideRailSegments() { }

	// RVA: 0x1EA3060 Offset: 0x1EA3060 VA: 0x1EA3060
	private void EnsureRailSegments() { }

	// RVA: 0x1EA3904 Offset: 0x1EA3904 VA: 0x1EA3904
	private void LateUpdate() { }

	// RVA: 0x1EA3A20 Offset: 0x1EA3A20 VA: 0x1EA3A20
	private void ApplyArcLayout() { }

	// RVA: 0x1EA3320 Offset: 0x1EA3320 VA: 0x1EA3320
	private void RefreshRailSegments(float railBaseX, float halfHeight) { }

	// RVA: 0x1EA3D50 Offset: 0x1EA3D50 VA: 0x1EA3D50
	private static void ApplyRailSegment(UISprite segment, Vector2 from, Vector2 to) { }

	// RVA: 0x1EA1614 Offset: 0x1EA1614 VA: 0x1EA1614
	private void SelectDefaultPrivilege() { }

	// RVA: 0x1EA40D4 Offset: 0x1EA40D4 VA: 0x1EA40D4
	private void OnPrivilegeItemClick(UIEvoGunPrivilegeLevelItemController levelController, UIEvoGunPrivilegeItemController itemController) { }

	[IDTag(0)]
	// RVA: 0x1EA1978 Offset: 0x1EA1978 VA: 0x1EA1978
	private void SelectPrivilege(UIEvoGunPrivilegeLevelItemController levelController, UIEvoGunPrivilegeItemController itemController, bool ensureVisible, bool notifyHost) { }

	// RVA: 0x1EA4158 Offset: 0x1EA4158 VA: 0x1EA4158
	private void EnsureVisible(UIWidget itemWidget) { }

	// RVA: 0x1EA4424 Offset: 0x1EA4424 VA: 0x1EA4424
	public void .ctor() { }

	// RVA: 0x1EA4584 Offset: 0x1EA4584 VA: 0x1EA4584
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EA458C Offset: 0x1EA458C VA: 0x1EA458C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
