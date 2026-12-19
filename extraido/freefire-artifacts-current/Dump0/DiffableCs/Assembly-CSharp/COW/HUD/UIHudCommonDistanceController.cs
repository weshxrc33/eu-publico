// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudCommonDistanceController : UIHudNameBaseController // TypeDefIndex: 32183
{

	// Fields
	private UIHudCommonDistanceView m_View; // 0x108
	private HDKJAKFGGKL m_BindLevelObject; // 0x110
	private float m_ScaleFactorDefault; // 0x118

	// Methods

	// RVA: 0x556B73C Offset: 0x556B73C VA: 0x556B73C
	public static ResourceID GetResourceID() { }

	// RVA: 0x556B7E8 Offset: 0x556B7E8 VA: 0x556B7E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x556BA34 Offset: 0x556BA34 VA: 0x556BA34 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x556BA94 Offset: 0x556BA94 VA: 0x556BA94 Slot: 69
	protected override float GetScaleFactorDefault() { }

	// RVA: 0x556BAF4 Offset: 0x556BAF4 VA: 0x556BAF4
	public void SetScale(float scale) { }

	// RVA: 0x556BB60 Offset: 0x556BB60 VA: 0x556BB60
	public void BindLevelObject(DJPPHMNBDGN levelObjectType, uint levelObjectID) { }

	// RVA: 0x556BCA0 Offset: 0x556BCA0 VA: 0x556BCA0
	public void UnBindLevelObject() { }

	// RVA: 0x556BD00 Offset: 0x556BD00 VA: 0x556BD00
	private bool NeedShow() { }

	// RVA: 0x556BDE8 Offset: 0x556BDE8 VA: 0x556BDE8 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x556BEF4 Offset: 0x556BEF4 VA: 0x556BEF4
	private void UpdateDistanceLabel() { }

	// RVA: 0x556C1FC Offset: 0x556C1FC VA: 0x556C1FC Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x556C354 Offset: 0x556C354 VA: 0x556C354
	public void .ctor() { }

	// RVA: 0x556C364 Offset: 0x556C364 VA: 0x556C364
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x556C36C Offset: 0x556C36C VA: 0x556C36C
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x556C374 Offset: 0x556C374 VA: 0x556C374
	public float <>iFixBaseProxy_GetScaleFactorDefault() { }

	// RVA: 0x556C37C Offset: 0x556C37C VA: 0x556C37C
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x556C384 Offset: 0x556C384 VA: 0x556C384
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
