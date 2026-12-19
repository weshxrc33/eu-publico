// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudScout3PHPController : UIHudNameBaseController // TypeDefIndex: 32227
{

	// Fields
	private UIHudScout3PHPView m_View; // 0x108
	private uint m_BindScoutID; // 0x110
	private LevelScout m_BindScout; // 0x118
	private float m_RaycastTime; // 0x120
	private float m_RaycastShowCheckInterval; // 0x124
	private float m_NextRaycastShowCheckTime; // 0x128
	private bool m_IsRaycastShow; // 0x12C

	// Methods

	// RVA: 0x559FC1C Offset: 0x559FC1C VA: 0x559FC1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x559FCC8 Offset: 0x559FCC8 VA: 0x559FCC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x559FEAC Offset: 0x559FEAC VA: 0x559FEAC
	public void BindScout(uint scoutUID) { }

	// RVA: 0x55A00F4 Offset: 0x55A00F4 VA: 0x55A00F4
	public void UnBindScout() { }

	// RVA: 0x55A0154 Offset: 0x55A0154 VA: 0x55A0154 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x55A01B4 Offset: 0x55A01B4 VA: 0x55A01B4
	private bool NeedShow() { }

	// RVA: 0x55A0578 Offset: 0x55A0578 VA: 0x55A0578 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x55A08CC Offset: 0x55A08CC VA: 0x55A08CC Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55A06C4 Offset: 0x55A06C4 VA: 0x55A06C4
	private void UpdateHP() { }

	// RVA: 0x55A09DC Offset: 0x55A09DC VA: 0x55A09DC
	public void .ctor() { }

	// RVA: 0x55A09EC Offset: 0x55A09EC VA: 0x55A09EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A09F4 Offset: 0x55A09F4 VA: 0x55A09F4
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x55A09FC Offset: 0x55A09FC VA: 0x55A09FC
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x55A0A04 Offset: 0x55A0A04 VA: 0x55A0A04
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
