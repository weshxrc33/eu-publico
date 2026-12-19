// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCChatHudBridge : IBridgingEntity // TypeDefIndex: 38470
{

	// Fields
	private readonly UGCModuleSocial m_Module; // 0x10
	private string m_EntityID; // 0x18

	// Methods

	// RVA: 0x6FF3528 Offset: 0x6FF3528 VA: 0x6FF3528
	public void .ctor(UGCModuleSocial module, string entityID) { }

	// RVA: 0x6FF3578 Offset: 0x6FF3578 VA: 0x6FF3578 Slot: 4
	public int BridgingTypeID() { }

	// RVA: 0x6FF35D8 Offset: 0x6FF35D8 VA: 0x6FF35D8 Slot: 5
	public string UGCEntityID() { }

	// RVA: 0x6FF3638 Offset: 0x6FF3638 VA: 0x6FF3638 Slot: 6
	public void OnLogicEntityCreated(string entityID) { }

	// RVA: 0x6FF36A8 Offset: 0x6FF36A8 VA: 0x6FF36A8 Slot: 7
	public IUGCValue BridgingPropGetter(long propID) { }

	// RVA: 0x6FF38EC Offset: 0x6FF38EC VA: 0x6FF38EC Slot: 8
	public bool BridgingPropSetter(long propID, UGCSimpleValue value) { }
}
