// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDTrapActionController : UIBaseController // TypeDefIndex: 24028
{

	// Fields
	private UIHUDTrapActionView m_View; // 0xB0
	private int m_RescureTrapID; // 0xB8
	private bool m_IsBeginInTrapAnim; // 0xBC
	private float m_InTrapEndTime; // 0xC0
	private float m_TrapDuration; // 0xC4
	private uint m_DelayRescureID; // 0xC8
	private float m_ResucreEndTime; // 0xCC
	private float m_ResucreUseTime; // 0xD0

	// Methods

	// RVA: 0x423BB88 Offset: 0x423BB88 VA: 0x423BB88
	public static ResourceID GetResourceID() { }

	// RVA: 0x423BC34 Offset: 0x423BC34 VA: 0x423BC34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x423C074 Offset: 0x423C074 VA: 0x423C074 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x423C1C0 Offset: 0x423C1C0 VA: 0x423C1C0
	public void ShowInTrap(float endTime, float totalTime) { }

	// RVA: 0x423C274 Offset: 0x423C274 VA: 0x423C274
	public void EnterTrapRescureTrigger(int trapID) { }

	// RVA: 0x423C2F8 Offset: 0x423C2F8 VA: 0x423C2F8
	public void ExitTrapRescureTrigger() { }

	// RVA: 0x423C518 Offset: 0x423C518 VA: 0x423C518
	private bool IsInRescuring() { }

	// RVA: 0x423C5B4 Offset: 0x423C5B4 VA: 0x423C5B4
	private void BeginRescure() { }

	// RVA: 0x423C37C Offset: 0x423C37C VA: 0x423C37C
	private void CanclRescure() { }

	// RVA: 0x423C798 Offset: 0x423C798 VA: 0x423C798
	private void RequestServerRescure() { }

	// RVA: 0x423C88C Offset: 0x423C88C VA: 0x423C88C
	private void OnCanclAction(GEvent param) { }

	// RVA: 0x423C988 Offset: 0x423C988 VA: 0x423C988
	private void Update() { }

	// RVA: 0x423CAA0 Offset: 0x423CAA0 VA: 0x423CAA0
	private void UpdateInTrapAnim() { }

	// RVA: 0x423CBB0 Offset: 0x423CBB0 VA: 0x423CBB0
	private void UpdateRescureAnim() { }

	// RVA: 0x423CD00 Offset: 0x423CD00 VA: 0x423CD00
	public void .ctor() { }

	// RVA: 0x423CDA8 Offset: 0x423CDA8 VA: 0x423CDA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x423CDB0 Offset: 0x423CDB0 VA: 0x423CDB0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
