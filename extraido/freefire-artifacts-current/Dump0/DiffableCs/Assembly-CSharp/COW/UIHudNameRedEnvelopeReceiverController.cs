// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudNameRedEnvelopeReceiverController : UIHudNameBaseController, IEventContext // TypeDefIndex: 21711
{

	// Fields
	private UIHudNameRedEnvelopeReceiverView m_View; // 0x108
	private Player m_Receiver; // 0x110
	private uint m_DelayCall; // 0x118

	// Methods

	// RVA: 0x372A358 Offset: 0x372A358 VA: 0x372A358
	public static ResourceID GetResourceID() { }

	// RVA: 0x372A404 Offset: 0x372A404 VA: 0x372A404 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x372A630 Offset: 0x372A630 VA: 0x372A630 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x372A7C8 Offset: 0x372A7C8 VA: 0x372A7C8
	private void OnEventClose() { }

	// RVA: 0x372A82C Offset: 0x372A82C VA: 0x372A82C
	public void BindPlayer(Player player, ulong ownerID, string ownerName, bool isLucky, uint itemID) { }

	// RVA: 0x372AC88 Offset: 0x372AC88 VA: 0x372AC88
	private void RemoveSelf() { }

	// RVA: 0x372ADD0 Offset: 0x372ADD0 VA: 0x372ADD0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x372AF1C Offset: 0x372AF1C VA: 0x372AF1C Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x372AF7C Offset: 0x372AF7C VA: 0x372AF7C
	public void .ctor() { }

	// RVA: 0x372B03C Offset: 0x372B03C VA: 0x372B03C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x372B040 Offset: 0x372B040 VA: 0x372B040
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x372B048 Offset: 0x372B048 VA: 0x372B048
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x372B0D4 Offset: 0x372B0D4 VA: 0x372B0D4
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }
}
