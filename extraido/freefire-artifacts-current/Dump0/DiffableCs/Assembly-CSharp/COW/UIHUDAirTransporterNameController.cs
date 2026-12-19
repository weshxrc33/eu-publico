// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAirTransporterNameController : UIHudNameBaseController // TypeDefIndex: 21104
{

	// Fields
	private UIHUDAirTransporterNameView m_View; // 0x108
	private Camera m_FollowCamera; // 0x110
	private FollowCamera m_FollowCameraComponent; // 0x118
	private Camera m_UICamera; // 0x120
	private AirTransporter m_AirTransporter; // 0x128
	private GameObject[] m_GameObjects; // 0x130
	private UISprite[] m_Sprites; // 0x138
	private float viewPortBoundary; // 0x140
	private int m_CurShow; // 0x144

	// Methods

	// RVA: 0x33EB0AC Offset: 0x33EB0AC VA: 0x33EB0AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x33EB158 Offset: 0x33EB158 VA: 0x33EB158 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33EB5DC Offset: 0x33EB5DC VA: 0x33EB5DC
	private void OnRoomOBIsCamTypeFree(bool isFree) { }

	// RVA: 0x33EB674 Offset: 0x33EB674 VA: 0x33EB674 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33EB6D8 Offset: 0x33EB6D8 VA: 0x33EB6D8 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x33EB744 Offset: 0x33EB744 VA: 0x33EB744
	protected void Refresh() { }

	// RVA: 0x33EBB6C Offset: 0x33EBB6C VA: 0x33EBB6C
	private void RefreshRoomOBColor(HMGPJFPFGNN playerId) { }

	// RVA: 0x33EBD0C Offset: 0x33EBD0C VA: 0x33EBD0C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x33EBE34 Offset: 0x33EBE34 VA: 0x33EBE34
	public void .ctor() { }

	// RVA: 0x33EBE3C Offset: 0x33EBE3C VA: 0x33EBE3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33EBE44 Offset: 0x33EBE44 VA: 0x33EBE44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33EBE4C Offset: 0x33EBE4C VA: 0x33EBE4C
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x33EBE54 Offset: 0x33EBE54 VA: 0x33EBE54
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
