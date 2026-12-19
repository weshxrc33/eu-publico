// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPocketRevivePointMapIconController : UIManagedLevelObjectMapIconController // TypeDefIndex: 18023
{

	// Fields
	private const string m_FriendlySpriteName = "Minimap_ResurrectionMachine_01";
	private const string m_HostileSpriteName = "Minimap_ResurrectionMachine_02";
	private VisualInstanceHolder m_BackgroundVfxHolder; // 0xC0
	private UIHudPocketRevivePointMapIconView m_View; // 0xC8
	private UIHudPocketRevivePointMapIconViewData m_ViewData; // 0xD0

	// Methods

	// RVA: 0x2601BF4 Offset: 0x2601BF4 VA: 0x2601BF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2601CA8 Offset: 0x2601CA8 VA: 0x2601CA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2601EDC Offset: 0x2601EDC VA: 0x2601EDC Slot: 59
	public override bool KeepRotationUp() { }

	// RVA: 0x2601F3C Offset: 0x2601F3C VA: 0x2601F3C Slot: 60
	public override bool KeepVisuallyConstantWhenScale() { }

	// RVA: 0x2601F9C Offset: 0x2601F9C VA: 0x2601F9C Slot: 68
	public override bool IsMarkingSupported() { }

	// RVA: 0x2601FF8 Offset: 0x2601FF8 VA: 0x2601FF8 Slot: 69
	public override DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x2602058 Offset: 0x2602058 VA: 0x2602058 Slot: 70
	public override ODCBFLLAEKD GetMarkPointType() { }

	// RVA: 0x26020B4 Offset: 0x26020B4 VA: 0x26020B4 Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x26023C4 Offset: 0x26023C4 VA: 0x26023C4 Slot: 64
	public override void OnTrackedPlayerChanged(HMGPJFPFGNN trackedPlayer) { }

	// RVA: 0x260244C Offset: 0x260244C VA: 0x260244C Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x2601E38 Offset: 0x2601E38 VA: 0x2601E38
	private void SetupDefaultState() { }

	// RVA: 0x26021C4 Offset: 0x26021C4 VA: 0x26021C4
	private void LoadVfxFromRelationWithTrackedPlayer() { }

	// RVA: 0x2602560 Offset: 0x2602560 VA: 0x2602560
	private void TryReleaseBackgroundVfxHolder() { }

	// RVA: 0x26025E4 Offset: 0x26025E4 VA: 0x26025E4
	private void LoadWorkingBackgroundVfx(ResourceID backgroundVfx) { }

	// RVA: 0x2602784 Offset: 0x2602784 VA: 0x2602784
	public void .ctor() { }

	// RVA: 0x260280C Offset: 0x260280C VA: 0x260280C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2602814 Offset: 0x2602814 VA: 0x2602814
	public bool <>iFixBaseProxy_KeepRotationUp() { }

	// RVA: 0x260287C Offset: 0x260287C VA: 0x260287C
	public bool <>iFixBaseProxy_KeepVisuallyConstantWhenScale() { }

	// RVA: 0x26028E4 Offset: 0x26028E4 VA: 0x26028E4
	public bool <>iFixBaseProxy_IsMarkingSupported() { }

	// RVA: 0x2602964 Offset: 0x2602964 VA: 0x2602964
	public DJPPHMNBDGN <>iFixBaseProxy_GetLevelObjectType() { }

	// RVA: 0x26029C4 Offset: 0x26029C4 VA: 0x26029C4
	public ODCBFLLAEKD <>iFixBaseProxy_GetMarkPointType() { }

	// RVA: 0x2602A24 Offset: 0x2602A24 VA: 0x2602A24
	public void <>iFixBaseProxy_SetViewData(object P0) { }

	// RVA: 0x2602A28 Offset: 0x2602A28 VA: 0x2602A28
	public void <>iFixBaseProxy_OnTrackedPlayerChanged(HMGPJFPFGNN P0) { }

	// RVA: 0x2602B0C Offset: 0x2602B0C VA: 0x2602B0C
	public void <>iFixBaseProxy_RestoreBeforeRecycled() { }
}
