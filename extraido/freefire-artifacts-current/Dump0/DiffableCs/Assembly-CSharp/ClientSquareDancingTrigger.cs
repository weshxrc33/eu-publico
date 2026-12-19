// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClientSquareDancingTrigger : Entity // TypeDefIndex: 104
{

	// Fields
	public uint ServerConfigUID; // 0x68
	public bool isCabinDanceTrigger; // 0x6C
	private uint m_CollectEmoteID; // 0x70

	// Properties
	public uint CollectEmoteID { get; }

	// Methods

	// RVA: 0x154CBD4 Offset: 0x154CBD4 VA: 0x154CBD4
	public uint get_CollectEmoteID() { }

	// RVA: 0x154CBDC Offset: 0x154CBDC VA: 0x154CBDC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x154CCC4 Offset: 0x154CCC4 VA: 0x154CCC4
	public void OnServerSyncSwitchData(uint collectEmoteID) { }

	// RVA: 0x154CDA4 Offset: 0x154CDA4 VA: 0x154CDA4
	public void OnServerCreate(uint collectEmoteID) { }

	// RVA: 0x154CE88 Offset: 0x154CE88 VA: 0x154CE88
	public void .ctor() { }
}
