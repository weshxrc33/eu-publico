// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICustomRoomCountDownWindowController : UIPopupWindowController // TypeDefIndex: 20332
{

	// Fields
	private UICustomRoomCountDownWindowView m_View; // 0xF0
	private UIModelCustomRoom m_Model; // 0xF8
	private ulong m_CountDownTimeStampMS; // 0x100
	private uint m_CountDownTime; // 0x108
	private uint m_CurrentCountDownTime; // 0x10C
	private uint m_LastCountDownTime; // 0x110
	private bool m_IsRoomOwner; // 0x114

	// Methods

	// RVA: 0x303BD24 Offset: 0x303BD24 VA: 0x303BD24
	public static ResourceID GetResourceID() { }

	// RVA: 0x303BDD0 Offset: 0x303BDD0 VA: 0x303BDD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x303C200 Offset: 0x303C200 VA: 0x303C200 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x303C25C Offset: 0x303C25C VA: 0x303C25C
	private void FixedUpdate() { }

	// RVA: 0x303C4FC Offset: 0x303C4FC VA: 0x303C4FC
	public void SetCountDownTime(uint time) { }

	// RVA: 0x303C704 Offset: 0x303C704 VA: 0x303C704 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x303C768 Offset: 0x303C768 VA: 0x303C768
	public void .ctor() { }

	// RVA: 0x303C77C Offset: 0x303C77C VA: 0x303C77C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x303C784 Offset: 0x303C784 VA: 0x303C784
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x303C78C Offset: 0x303C78C VA: 0x303C78C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
