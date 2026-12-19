// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHud2NBGPBloodMoonAirdropPosMarkController : UIHudNameBaseController // TypeDefIndex: 14654
{

	// Fields
	private UIHud2NBGPBloodMoonAirdropPosMarkView m_View; // 0x108
	private uint m_TargetAirdropObjectID; // 0x110
	private Vector3 m_TargetWorldPosition; // 0x114
	private Vector2 m_RelativeWidgetBoundsSize; // 0x120
	[CompilerGenerated]
	private bool <IsTracking>k__BackingField; // 0x128

	// Properties
	public bool IsTracking { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x167C3BC Offset: 0x167C3BC VA: 0x167C3BC
	public bool get_IsTracking() { }

	[CompilerGenerated]
	// RVA: 0x167C3C4 Offset: 0x167C3C4 VA: 0x167C3C4
	private void set_IsTracking(bool value) { }

	// RVA: 0x167C3CC Offset: 0x167C3CC VA: 0x167C3CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x167C470 Offset: 0x167C470 VA: 0x167C470 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x167C9A0 Offset: 0x167C9A0 VA: 0x167C9A0 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x167C9F8 Offset: 0x167C9F8 VA: 0x167C9F8 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x167CA50 Offset: 0x167CA50 VA: 0x167CA50 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x167CAB4 Offset: 0x167CAB4 VA: 0x167CAB4 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x167CB14 Offset: 0x167CB14 VA: 0x167CB14
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x167CC3C Offset: 0x167CC3C VA: 0x167CC3C
	private void OnLocalPlayerDead() { }

	// RVA: 0x167C860 Offset: 0x167C860 VA: 0x167C860
	private void RegisterEvents() { }

	// RVA: 0x167CB78 Offset: 0x167CB78 VA: 0x167CB78
	private void UpdateTrackingState(bool tracking) { }

	// RVA: 0x167C6E4 Offset: 0x167C6E4 VA: 0x167C6E4
	private void SetupDefaultState() { }

	// RVA: 0x167C7B8 Offset: 0x167C7B8 VA: 0x167C7B8
	private void SetupWidgetBounds() { }

	// RVA: 0x167CE34 Offset: 0x167CE34 VA: 0x167CE34
	public void TrackTarget(uint airdropObjectID, Vector3 worldPosition) { }

	// RVA: 0x167CC98 Offset: 0x167CC98 VA: 0x167CC98
	public void SetLootState(bool lootUnlocked, int deathCount, int deathTarget) { }

	// RVA: 0x167CFC0 Offset: 0x167CFC0 VA: 0x167CFC0
	public void RestorePropertiesBeforeRecycled() { }

	// RVA: 0x167D084 Offset: 0x167D084 VA: 0x167D084
	public void .ctor() { }

	// RVA: 0x167D08C Offset: 0x167D08C VA: 0x167D08C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x167D094 Offset: 0x167D094 VA: 0x167D094
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x167D09C Offset: 0x167D09C VA: 0x167D09C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x167D0A4 Offset: 0x167D0A4 VA: 0x167D0A4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x167D0AC Offset: 0x167D0AC VA: 0x167D0AC
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}
