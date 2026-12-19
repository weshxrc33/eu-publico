// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudDreamlandBoyPetHPController : UIHudNameBaseController // TypeDefIndex: 32184
{

	// Fields
	private UIHudDreamlandBoyPetHPView m_View; // 0x108
	private LevelDreamlandBoyPet m_BindPet; // 0x110
	private float m_RaycastShowCheckInterval; // 0x118
	private float m_NextRaycastShowCheckTime; // 0x11C
	private bool m_IsRaycastShow; // 0x120

	// Methods

	// RVA: 0x556C38C Offset: 0x556C38C VA: 0x556C38C
	public static ResourceID GetResourceID() { }

	// RVA: 0x556C438 Offset: 0x556C438 VA: 0x556C438 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x556C61C Offset: 0x556C61C VA: 0x556C61C
	public void BindPet(uint petUID) { }

	// RVA: 0x556C864 Offset: 0x556C864 VA: 0x556C864
	public void UnBindPet() { }

	// RVA: 0x556C8C4 Offset: 0x556C8C4 VA: 0x556C8C4 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x556C924 Offset: 0x556C924 VA: 0x556C924
	private bool NeedShow() { }

	// RVA: 0x556CD54 Offset: 0x556CD54 VA: 0x556CD54 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x556D0A8 Offset: 0x556D0A8 VA: 0x556D0A8 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x556CEA0 Offset: 0x556CEA0 VA: 0x556CEA0
	private void UpdateHP() { }

	// RVA: 0x556D28C Offset: 0x556D28C VA: 0x556D28C
	public void .ctor() { }

	// RVA: 0x556D29C Offset: 0x556D29C VA: 0x556D29C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x556D2A4 Offset: 0x556D2A4 VA: 0x556D2A4
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x556D2AC Offset: 0x556D2AC VA: 0x556D2AC
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x556D2B4 Offset: 0x556D2B4 VA: 0x556D2B4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
