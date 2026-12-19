// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMapOrangeFoxIconController : UIBaseController // TypeDefIndex: 22706
{

	// Fields
	private UIMapOrangeFoxIconView m_View; // 0xB0

	// Methods

	// RVA: 0x3C1FB6C Offset: 0x3C1FB6C VA: 0x3C1FB6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1FC18 Offset: 0x3C1FC18 VA: 0x3C1FC18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1FDB4 Offset: 0x3C1FDB4 VA: 0x3C1FDB4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C1FE18 Offset: 0x3C1FE18 VA: 0x3C1FE18 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C1FE7C Offset: 0x3C1FE7C VA: 0x3C1FE7C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C1FEE0 Offset: 0x3C1FEE0 VA: 0x3C1FEE0
	public void RefreshByWorldPos(Vector3 worldPos, UIMapUtil.MapOffsetContext ctx, float mapHalfWidth, float mapHalfHeight) { }

	// RVA: 0x3C20048 Offset: 0x3C20048 VA: 0x3C20048
	private Vector2 ClampInsideMap(Vector2 iconLocalPos, float mapHalfWidth, float mapHalfHeight) { }

	// RVA: 0x3C204FC Offset: 0x3C204FC VA: 0x3C204FC
	private Vector3 GetScaleInControllerSpace(Transform target) { }

	// RVA: 0x3C2024C Offset: 0x3C2024C VA: 0x3C2024C
	private void FaceMapCenter(Vector2 iconLocalPos) { }

	// RVA: 0x3C20674 Offset: 0x3C20674 VA: 0x3C20674
	public void .ctor() { }

	// RVA: 0x3C206FC Offset: 0x3C206FC VA: 0x3C206FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C20704 Offset: 0x3C20704 VA: 0x3C20704
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C2070C Offset: 0x3C2070C VA: 0x3C2070C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3C20714 Offset: 0x3C20714 VA: 0x3C20714
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
