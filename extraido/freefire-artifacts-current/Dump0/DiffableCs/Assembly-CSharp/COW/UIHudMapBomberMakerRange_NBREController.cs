// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMapBomberMakerRange_NBREController : UIBaseController // TypeDefIndex: 21636
{

	// Fields
	private UIHudMapBomberMakerRange_NBREView m_View; // 0xB0
	private bool m_HasData; // 0xB8
	private bool m_IsFriend; // 0xB9
	private bool m_IsLocalPlayer; // 0xBA
	private float m_Radius; // 0xBC

	// Methods

	// RVA: 0x36DB7E4 Offset: 0x36DB7E4 VA: 0x36DB7E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x36DB890 Offset: 0x36DB890 VA: 0x36DB890 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36DBA2C Offset: 0x36DBA2C VA: 0x36DBA2C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36DBA90 Offset: 0x36DBA90 VA: 0x36DBA90 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x36DBAF4 Offset: 0x36DBAF4 VA: 0x36DBAF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x36DBB58 Offset: 0x36DBB58 VA: 0x36DBB58
	public void SetData(bool isFriend, bool isLocalPlayer, float radius, bool isBigMap = false, uint eventOwnerID = 0) { }

	// RVA: 0x36DBFE4 Offset: 0x36DBFE4 VA: 0x36DBFE4
	public void SetArrowActive(bool active) { }

	// RVA: 0x36DC064 Offset: 0x36DC064 VA: 0x36DC064
	public void .ctor() { }

	// RVA: 0x36DC0EC Offset: 0x36DC0EC VA: 0x36DC0EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36DC0F4 Offset: 0x36DC0F4 VA: 0x36DC0F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36DC0FC Offset: 0x36DC0FC VA: 0x36DC0FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x36DC104 Offset: 0x36DC104 VA: 0x36DC104
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
