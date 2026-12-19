// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombDropPosMarkController : UIHudNameBaseController // TypeDefIndex: 27783
{

	// Fields
	private UIHudBombDropPosMarkView m_View; // 0x108
	private Vector3 m_BombPos; // 0x110

	// Methods

	// RVA: 0x4F7E8A4 Offset: 0x4F7E8A4 VA: 0x4F7E8A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F7E950 Offset: 0x4F7E950 VA: 0x4F7E950 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F7ED54 Offset: 0x4F7ED54 VA: 0x4F7ED54 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4F7EF90 Offset: 0x4F7EF90 VA: 0x4F7EF90
	private void OnBombPickupDrop(UiBombPickupDropContext ctx) { }

	// RVA: 0x4F7F1FC Offset: 0x4F7F1FC VA: 0x4F7F1FC
	private void OnBombPickupGet(uint id) { }

	// RVA: 0x4F7F278 Offset: 0x4F7F278 VA: 0x4F7F278 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x4F7F32C Offset: 0x4F7F32C VA: 0x4F7F32C Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x4F7F38C Offset: 0x4F7F38C VA: 0x4F7F38C Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x4F7F4AC Offset: 0x4F7F4AC VA: 0x4F7F4AC Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x4F7F50C Offset: 0x4F7F50C VA: 0x4F7F50C
	private void OnODFactionChanged(int odFaction) { }

	// RVA: 0x4F7F59C Offset: 0x4F7F59C VA: 0x4F7F59C Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x4F7F678 Offset: 0x4F7F678 VA: 0x4F7F678
	private void UpdateNameAlpha() { }

	// RVA: 0x4F7F974 Offset: 0x4F7F974 VA: 0x4F7F974
	public void .ctor() { }

	// RVA: 0x4F7F9E4 Offset: 0x4F7F9E4 VA: 0x4F7F9E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F7F9EC Offset: 0x4F7F9EC VA: 0x4F7F9EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4F7F9F4 Offset: 0x4F7F9F4 VA: 0x4F7F9F4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x4F7F9FC Offset: 0x4F7F9FC VA: 0x4F7F9FC
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x4F7FA04 Offset: 0x4F7FA04 VA: 0x4F7FA04
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x4F7FA0C Offset: 0x4F7FA0C VA: 0x4F7FA0C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x4F7FA14 Offset: 0x4F7FA14 VA: 0x4F7FA14
	public void <>iFixBaseProxy_LateUpdate() { }
}
