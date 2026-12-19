// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLandCollapseMapItemController : UIBaseController // TypeDefIndex: 21596
{

	// Fields
	private const int LandCollapseMinRegionId = 1;
	private static readonly Color CollapsedMaskOutsideSafeZoneColor; // 0x0
	private static readonly int ClipRangePropertyID; // 0x10
	private static readonly int ClipArgsPropertyID; // 0x14
	private static readonly int OuterInnerCenterPosPropertyID; // 0x18
	private static readonly int NextCircleCenterPosPropertyID; // 0x1C
	private static readonly int DottedCircleCenterPosPropertyID; // 0x20
	private static readonly int CircleRadiusPropertyID; // 0x24
	private static readonly int CircleLineWidthPropertyID; // 0x28
	private static readonly int GlobalMissionZonePropertyID; // 0x2C
	private static readonly int VehicleChipScanZonePropertyID; // 0x30
	private static readonly int TechBuildChooseZonePropertyID; // 0x34
	private static readonly int OuterCenterForwardPropertyID; // 0x38
	private static readonly int OuterSizePropertyID; // 0x3C
	private static readonly int OuterCircleLineWidthPropertyID; // 0x40
	private UIHudLandCollapseMapItemView m_View; // 0xB0
	private GameObject[] m_PreDanger1Masks; // 0xB8
	private GameObject[] m_PreDanger2Masks; // 0xC0
	private GameObject[] m_PreDanger3Masks; // 0xC8
	private GameObject[] m_PreDanger1Flickers; // 0xD0
	private GameObject[] m_PreDanger2Flickers; // 0xD8
	private GameObject[] m_CollapsedMasks; // 0xE0
	private UISprite[] m_CollapsedMaskSprites; // 0xE8
	private Color[] m_CollapsedMaskDefaultColors; // 0xF0
	private UITexture m_MapBG; // 0xF8
	private UITexture m_CollapsedMaskTexture; // 0x100
	private Material m_CollapsedMaskSourceMaterial; // 0x108
	private Rect m_CollapsedMaskSourceUVRect; // 0x110
	private Material m_CollapsedMaskMaterial; // 0x120
	private Vector2 m_CollapsedMaskMapUVOffset; // 0x128
	private float m_CollapsedMaskInverseUVScale; // 0x130
	private GameObject[] m_CountdownRoots; // 0x138
	private UILabel[] m_CountdownLabels; // 0x140
	private UISprite[] m_CountdownIcons; // 0x148
	private UISprite[] m_CountdownBackgrounds; // 0x150
	private int[] m_CountdownSeconds; // 0x158
	private Vector3[] m_CountdownCenters; // 0x160
	private Vector3[] m_CountdownHorizontalExtents; // 0x168
	private Vector3[] m_CountdownVerticalExtents; // 0x170
	private bool m_IsLayoutInitialized; // 0x178

	// Properties
	private int LandCollapseRegionCount { get; }

	// Methods

	// RVA: 0x36A5B4C Offset: 0x36A5B4C VA: 0x36A5B4C
	private int get_LandCollapseRegionCount() { }

	// RVA: 0x36A5BBC Offset: 0x36A5BBC VA: 0x36A5BBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x36A5C70 Offset: 0x36A5C70 VA: 0x36A5C70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36A676C Offset: 0x36A676C VA: 0x36A676C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36A6AFC Offset: 0x36A6AFC VA: 0x36A6AFC
	public void Refresh(UITexture mapBG) { }

	// RVA: 0x36A765C Offset: 0x36A765C VA: 0x36A765C
	internal void RefreshSafeZoneTint(SafeZone safeZone, Transform mapBG, UIMapUtil.MapOffsetContext ctx, bool isGameSafeZoneIgnoreFirstOne) { }

	// RVA: 0x36A79B0 Offset: 0x36A79B0 VA: 0x36A79B0
	private void Update() { }

	// RVA: 0x36A71F4 Offset: 0x36A71F4 VA: 0x36A71F4
	private void RefreshCountdowns() { }

	// RVA: 0x36A7BA4 Offset: 0x36A7BA4 VA: 0x36A7BA4
	public void SetCountdownScale(Vector3 scale) { }

	// RVA: 0x36A7EF4 Offset: 0x36A7EF4 VA: 0x36A7EF4
	public void SetCountdownRotation(Quaternion rotation) { }

	// RVA: 0x36A7C84 Offset: 0x36A7C84 VA: 0x36A7C84
	private void RefreshCountdownPosition(int index) { }

	// RVA: 0x36A6DC4 Offset: 0x36A6DC4 VA: 0x36A6DC4
	public void RefreshLayout(UITexture mapBG) { }

	// RVA: 0x36A81D8 Offset: 0x36A81D8 VA: 0x36A81D8
	private void InitCollapsedMaskTexture(UITexture mapBG) { }

	// RVA: 0x36A863C Offset: 0x36A863C VA: 0x36A863C
	private void RefreshCollapsedMaskMaterial(Material material) { }

	// RVA: 0x36A8A4C Offset: 0x36A8A4C VA: 0x36A8A4C
	private void TransformSafeZoneParameters(Material material) { }

	// RVA: 0x36A8FA0 Offset: 0x36A8FA0 VA: 0x36A8FA0
	private Vector4 TransformSafeZoneCenter(Vector4 center) { }

	// RVA: 0x36A9054 Offset: 0x36A9054 VA: 0x36A9054
	private Vector4 TransformSafeZoneCircle(Vector4 circle) { }

	// RVA: 0x36A6D50 Offset: 0x36A6D50 VA: 0x36A6D50
	public void SetVisible(bool visible) { }

	// RVA: 0x36A7144 Offset: 0x36A7144 VA: 0x36A7144
	private UIHudLandCollapseMapItemController.ERegionMaskType GetRegionMaskType(IKNEAMCFIHO.IBNEEEDDANN state, DDDGAPMMKCL.HGIJBIFDGPE mapPhase) { }

	// RVA: 0x36A5E08 Offset: 0x36A5E08 VA: 0x36A5E08
	private void InitRegionMasks() { }

	// RVA: 0x36A929C Offset: 0x36A929C VA: 0x36A929C
	private void ValidateRegionObjectCounts() { }

	// RVA: 0x36A9158 Offset: 0x36A9158 VA: 0x36A9158
	private GameObject[] GetChildGameObjects(GameObject parent) { }

	// RVA: 0x36A6ED4 Offset: 0x36A6ED4 VA: 0x36A6ED4
	private void SetRegionState(int regionId, bool visible, UIHudLandCollapseMapItemController.ERegionMaskType maskType) { }

	// RVA: 0x36A7A28 Offset: 0x36A7A28 VA: 0x36A7A28
	private void SetMaskVisible(GameObject mask, bool visible) { }

	// RVA: 0x36A7FE0 Offset: 0x36A7FE0 VA: 0x36A7FE0
	private void SetAllRegionDepth(int depth) { }

	// RVA: 0x36A9750 Offset: 0x36A9750 VA: 0x36A9750
	private GameObject GetRegionMask(int regionId, UIHudLandCollapseMapItemController.ERegionMaskType maskType) { }

	// RVA: 0x36A98E0 Offset: 0x36A98E0 VA: 0x36A98E0
	private GameObject GetRegionObject(GameObject[] objects, int regionId) { }

	// RVA: 0x36A9988 Offset: 0x36A9988 VA: 0x36A9988
	private GameObject[] GetMaskArray(UIHudLandCollapseMapItemController.ERegionMaskType maskType) { }

	// RVA: 0x36A9A30 Offset: 0x36A9A30 VA: 0x36A9A30
	public void .ctor() { }

	// RVA: 0x36A9AB8 Offset: 0x36A9AB8 VA: 0x36A9AB8
	private static void .cctor() { }

	// RVA: 0x36A9D74 Offset: 0x36A9D74 VA: 0x36A9D74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36A9D7C Offset: 0x36A9D7C VA: 0x36A9D7C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERegionMaskType // TypeDefIndex: 21595
{

	// Fields
	public int value__; // 0x0
	public const UIHudLandCollapseMapItemController.ERegionMaskType PreDanger1 = 0;
	public const UIHudLandCollapseMapItemController.ERegionMaskType PreDanger2 = 1;
	public const UIHudLandCollapseMapItemController.ERegionMaskType PreDanger3 = 2;
	public const UIHudLandCollapseMapItemController.ERegionMaskType Collapsed = 3;
}
