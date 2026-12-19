// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCannonInfoController : UIBaseController // TypeDefIndex: 21208
{

	// Fields
	private UIHudCannonInfoView m_View; // 0xB0
	private bool m_IsInCannon; // 0xB8
	private int m_CannonTotalShot; // 0xBC
	private int m_CurrentCannonShot; // 0xC0
	private uint m_AsyncLoadUIAtlasTicket; // 0xC4

	// Methods

	// RVA: 0x3460BCC Offset: 0x3460BCC VA: 0x3460BCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3460C78 Offset: 0x3460C78 VA: 0x3460C78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3460F14 Offset: 0x3460F14 VA: 0x3460F14 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34610EC Offset: 0x34610EC VA: 0x34610EC
	private void Update() { }

	// RVA: 0x34614B0 Offset: 0x34614B0 VA: 0x34614B0
	protected void OnPlayerInOrOutCannon(bool inCannon) { }

	// RVA: 0x3461348 Offset: 0x3461348 VA: 0x3461348
	private bool ShouldUpdateCannon(Player player) { }

	// RVA: 0x3461948 Offset: 0x3461948 VA: 0x3461948
	private void SetVisibleState() { }

	// RVA: 0x3461BA0 Offset: 0x3461BA0 VA: 0x3461BA0
	public void .ctor() { }

	// RVA: 0x3461C28 Offset: 0x3461C28 VA: 0x3461C28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3461C30 Offset: 0x3461C30 VA: 0x3461C30
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
