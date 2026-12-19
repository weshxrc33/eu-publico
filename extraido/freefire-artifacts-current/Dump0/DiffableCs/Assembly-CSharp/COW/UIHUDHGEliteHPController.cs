// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDHGEliteHPController : UIBaseController // TypeDefIndex: 17018
{

	// Fields
	private UIHUDHGEliteHPView m_View; // 0xB0
	private HMGPJFPFGNN m_BindId; // 0xB8
	private Camera m_FollowCamera; // 0xD0
	private Camera m_UICamera; // 0xD8
	private Vector3 m_LastNamePos; // 0xE0

	// Methods

	// RVA: 0x20539E0 Offset: 0x20539E0 VA: 0x20539E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2053A8C Offset: 0x2053A8C VA: 0x2053A8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2053C28 Offset: 0x2053C28 VA: 0x2053C28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2053CAC Offset: 0x2053CAC VA: 0x2053CAC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2053D18 Offset: 0x2053D18 VA: 0x2053D18
	private void InitCamera() { }

	// RVA: 0x2053F04 Offset: 0x2053F04 VA: 0x2053F04
	public void BindAI(HMGPJFPFGNN aiId) { }

	// RVA: 0x2054454 Offset: 0x2054454 VA: 0x2054454
	public void UpdateHp(uint curHP, uint maxHP) { }

	// RVA: 0x205450C Offset: 0x205450C VA: 0x205450C
	private void LateUpdate() { }

	// RVA: 0x2053F94 Offset: 0x2053F94 VA: 0x2053F94
	private void UpdatePos() { }

	// RVA: 0x205456C Offset: 0x205456C VA: 0x205456C
	private Vector3 GetAIRefPos(NetworkAIPawn ai) { }

	// RVA: 0x205461C Offset: 0x205461C VA: 0x205461C
	public void .ctor() { }

	// RVA: 0x20546A4 Offset: 0x20546A4 VA: 0x20546A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20546AC Offset: 0x20546AC VA: 0x20546AC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20546B4 Offset: 0x20546B4 VA: 0x20546B4
	public void <>iFixBaseProxy_OnUIOpen() { }
}
