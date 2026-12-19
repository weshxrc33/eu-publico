// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIReviveBoxMapIconController : UIManagedLevelObjectMapIconController // TypeDefIndex: 18064
{

	// Fields
	private const float IconSize = 70;
	private const float IconHalfSize = 35;
	private const float SideArrowRotateBottom = 0;
	private const float SideArrowRotateRight = 90;
	private const float SideArrowRotateTop = 180;
	private const float SideArrowRotateLeft = 270;
	private const float HighlightUIFXDuration = 1;
	private const float SideArrowMarkDuration = 2;
	private const string ReviveBoxProgressParam = "Progress";
	private UIReviveBoxMapIconView m_View; // 0xC0
	private UIReviveBoxMapIconViewData m_ViewData; // 0xC8
	private VisualInstanceHolder m_UIFXHolder; // 0xD0
	private VisualInstanceHolder m_UIFXHighlightHolder; // 0xD8
	private Animator m_UIFXAnimator; // 0xE0
	private float m_SelfRemainingPercent; // 0xE8
	private uint m_UIFXHighlightReleaseDelayID; // 0xEC
	private uint m_SideArrowMarkDelayID; // 0xF0
	private bool m_SideArrowMarkActive; // 0xF4
	private Vector3 m_DefaultMainLocalPosition; // 0xF8
	private bool m_IsIconVisible; // 0x104
	private bool m_HasTeammateInfo; // 0x105

	// Methods

	// RVA: 0x26099E0 Offset: 0x26099E0 VA: 0x26099E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2609A8C Offset: 0x2609A8C VA: 0x2609A8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2609DA0 Offset: 0x2609DA0 VA: 0x2609DA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x260A0AC Offset: 0x260A0AC VA: 0x260A0AC Slot: 59
	public override bool KeepRotationUp() { }

	// RVA: 0x260A10C Offset: 0x260A10C VA: 0x260A10C Slot: 60
	public override bool KeepVisuallyConstantWhenScale() { }

	// RVA: 0x260A16C Offset: 0x260A16C VA: 0x260A16C Slot: 68
	public override bool IsMarkingSupported() { }

	// RVA: 0x260A1CC Offset: 0x260A1CC VA: 0x260A1CC Slot: 69
	public override DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x260A22C Offset: 0x260A22C VA: 0x260A22C Slot: 70
	public override ODCBFLLAEKD GetMarkPointType() { }

	// RVA: 0x260A28C Offset: 0x260A28C VA: 0x260A28C Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x260ABB8 Offset: 0x260ABB8 VA: 0x260ABB8 Slot: 64
	public override void OnTrackedPlayerChanged(HMGPJFPFGNN trackedPlayer) { }

	// RVA: 0x260AC40 Offset: 0x260AC40 VA: 0x260AC40 Slot: 65
	public override bool IconBoundsContainsPos(Vector3 position) { }

	// RVA: 0x260AD00 Offset: 0x260AD00 VA: 0x260AD00 Slot: 66
	protected override Nullable<Bounds> GetIconBounds() { }

	// RVA: 0x260AE50 Offset: 0x260AE50 VA: 0x260AE50 Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x260AEE0 Offset: 0x260AEE0 VA: 0x260AEE0
	public void PlayHighlightUIFX(ResourceID resID) { }

	// RVA: 0x260B150 Offset: 0x260B150 VA: 0x260B150
	private void ActivateSideArrowMark() { }

	// RVA: 0x260B30C Offset: 0x260B30C VA: 0x260B30C
	private void DeactivateSideArrowMarkByDelay() { }

	// RVA: 0x2609E1C Offset: 0x2609E1C VA: 0x2609E1C
	private void DeactivateSideArrowMark() { }

	// RVA: 0x260B368 Offset: 0x260B368 VA: 0x260B368
	private void Update() { }

	// RVA: 0x2609C5C Offset: 0x2609C5C VA: 0x2609C5C
	private void SetupDefaultState() { }

	// RVA: 0x260A3E4 Offset: 0x260A3E4 VA: 0x260A3E4
	private void StartUIFX() { }

	// RVA: 0x260B3EC Offset: 0x260B3EC VA: 0x260B3EC
	private void OnUIFXAttached(GameObject instance) { }

	// RVA: 0x2609F10 Offset: 0x2609F10 VA: 0x2609F10
	private void ReleaseUIFX() { }

	// RVA: 0x260B56C Offset: 0x260B56C VA: 0x260B56C
	private void ReleaseHighlightUIFXByDelay() { }

	// RVA: 0x2609F9C Offset: 0x2609F9C VA: 0x2609F9C
	private void ReleaseHighlightUIFX() { }

	// RVA: 0x260B5C8 Offset: 0x260B5C8 VA: 0x260B5C8
	private bool ShouldShowIcon() { }

	// RVA: 0x260A6CC Offset: 0x260A6CC VA: 0x260A6CC
	private void RefreshTeammateInfo() { }

	// RVA: 0x260A960 Offset: 0x260A960 VA: 0x260A960
	private void UpdateIcon() { }

	// RVA: 0x260B928 Offset: 0x260B928 VA: 0x260B928
	private void UpdateProgress() { }

	// RVA: 0x260B86C Offset: 0x260B86C VA: 0x260B86C
	private void SetIconVisible(bool visible) { }

	// RVA: 0x260BA38 Offset: 0x260BA38 VA: 0x260BA38
	private void UpdateSideArrow() { }

	// RVA: 0x260BD38 Offset: 0x260BD38 VA: 0x260BD38
	private void ApplySideArrowRotation(Vector3 iconWorldPosition, float clampedX, float clampedY) { }

	// RVA: 0x260BE6C Offset: 0x260BE6C VA: 0x260BE6C
	public void .ctor() { }

	// RVA: 0x260BEF4 Offset: 0x260BEF4 VA: 0x260BEF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x260BEFC Offset: 0x260BEFC VA: 0x260BEFC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x260BF04 Offset: 0x260BF04 VA: 0x260BF04
	public bool <>iFixBaseProxy_KeepRotationUp() { }

	// RVA: 0x260BF6C Offset: 0x260BF6C VA: 0x260BF6C
	public bool <>iFixBaseProxy_KeepVisuallyConstantWhenScale() { }

	// RVA: 0x260BFD4 Offset: 0x260BFD4 VA: 0x260BFD4
	public bool <>iFixBaseProxy_IsMarkingSupported() { }

	// RVA: 0x260C054 Offset: 0x260C054 VA: 0x260C054
	public DJPPHMNBDGN <>iFixBaseProxy_GetLevelObjectType() { }

	// RVA: 0x260C0B4 Offset: 0x260C0B4 VA: 0x260C0B4
	public ODCBFLLAEKD <>iFixBaseProxy_GetMarkPointType() { }

	// RVA: 0x260C114 Offset: 0x260C114 VA: 0x260C114
	public void <>iFixBaseProxy_SetViewData(object P0) { }

	// RVA: 0x260C118 Offset: 0x260C118 VA: 0x260C118
	public void <>iFixBaseProxy_OnTrackedPlayerChanged(HMGPJFPFGNN P0) { }

	// RVA: 0x260C190 Offset: 0x260C190 VA: 0x260C190
	public bool <>iFixBaseProxy_IconBoundsContainsPos(Vector3 P0) { }

	// RVA: 0x260C194 Offset: 0x260C194 VA: 0x260C194
	public Nullable<Bounds> <>iFixBaseProxy_GetIconBounds() { }

	// RVA: 0x260C210 Offset: 0x260C210 VA: 0x260C210
	public void <>iFixBaseProxy_RestoreBeforeRecycled() { }
}
