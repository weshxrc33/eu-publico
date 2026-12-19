// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudSkillLevelObjOwnerController : UIBaseController // TypeDefIndex: 32230
{

	// Fields
	private UIHudSkillLevelObjOwnerView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private Transform m_SelfTransform; // 0xC0
	private Camera m_WorldCamera; // 0xC8
	private Camera m_UICamera; // 0xD0
	private Transform m_BindedTransform; // 0xD8
	private Vector3 m_BindedOffset; // 0xE0

	// Methods

	// RVA: 0x55A1E58 Offset: 0x55A1E58 VA: 0x55A1E58
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A1F04 Offset: 0x55A1F04 VA: 0x55A1F04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A2118 Offset: 0x55A2118 VA: 0x55A2118 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x55A2378 Offset: 0x55A2378 VA: 0x55A2378 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x55A23D8 Offset: 0x55A23D8 VA: 0x55A23D8 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x55A25D4 Offset: 0x55A25D4 VA: 0x55A25D4
	internal void Bind(Transform transform, Vector3 offset, Player player) { }

	// RVA: 0x55A251C Offset: 0x55A251C VA: 0x55A251C
	internal void Unbind() { }

	// RVA: 0x55A2718 Offset: 0x55A2718 VA: 0x55A2718
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x55A2498 Offset: 0x55A2498 VA: 0x55A2498
	public void SetAlpha(float alpha) { }

	// RVA: 0x55A2184 Offset: 0x55A2184 VA: 0x55A2184
	private void InitCamera() { }

	// RVA: 0x55A2A58 Offset: 0x55A2A58 VA: 0x55A2A58
	private void LateUpdate() { }

	// RVA: 0x55A2B48 Offset: 0x55A2B48 VA: 0x55A2B48
	private void UpdatePosition() { }

	// RVA: 0x55A2D48 Offset: 0x55A2D48 VA: 0x55A2D48
	public void .ctor() { }

	// RVA: 0x55A2DD0 Offset: 0x55A2DD0 VA: 0x55A2DD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A2DD8 Offset: 0x55A2DD8 VA: 0x55A2DD8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x55A2DE0 Offset: 0x55A2DE0 VA: 0x55A2DE0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x55A2DE8 Offset: 0x55A2DE8 VA: 0x55A2DE8
	public void <>iFixBaseProxy_OnRecyle() { }
}
