// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMetropolisHPController : UIHudNameBaseController // TypeDefIndex: 17956
{

	// Fields
	private UIHudMetropolisHPView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayerID; // 0x110
	public float Counter; // 0x128
	private Player m_BindPlayer; // 0x130
	private List<UIHudMetropolisFactionStar> m_StarList; // 0x138

	// Methods

	// RVA: 0x25275B0 Offset: 0x25275B0 VA: 0x25275B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x252765C Offset: 0x252765C VA: 0x252765C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2527A8C Offset: 0x2527A8C VA: 0x2527A8C Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x2527AEC Offset: 0x2527AEC VA: 0x2527AEC Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2527B4C Offset: 0x2527B4C VA: 0x2527B4C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2527D08 Offset: 0x2527D08 VA: 0x2527D08 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2527D64 Offset: 0x2527D64 VA: 0x2527D64
	private void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x2527FB4 Offset: 0x2527FB4 VA: 0x2527FB4
	public void UnbindPlayer() { }

	// RVA: 0x25280FC Offset: 0x25280FC VA: 0x25280FC
	public void OnHpChanged(HMGPJFPFGNN id, int oldHP, int curHP, int maxHP) { }

	// RVA: 0x252874C Offset: 0x252874C VA: 0x252874C
	private void Update() { }

	// RVA: 0x25287EC Offset: 0x25287EC VA: 0x25287EC
	public void .ctor() { }

	// RVA: 0x25288E8 Offset: 0x25288E8 VA: 0x25288E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25288F0 Offset: 0x25288F0 VA: 0x25288F0
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x25288F8 Offset: 0x25288F8 VA: 0x25288F8
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2528900 Offset: 0x2528900 VA: 0x2528900
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2528908 Offset: 0x2528908 VA: 0x2528908
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}
