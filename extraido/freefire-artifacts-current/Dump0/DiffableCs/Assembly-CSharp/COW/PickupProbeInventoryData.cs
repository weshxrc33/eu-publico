// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class PickupProbeInventoryData // TypeDefIndex: 18225
{

	// Fields
	public uint UniqueID; // 0x10
	public uint DataID; // 0x14
	public uint Count; // 0x18
	public ushort ContainerObjectID; // 0x1C
	public ushort RunTimeValue; // 0x1E
	public uint BountyOwnerID; // 0x20
	public byte MissionTeamID; // 0x24
	public byte MissionType; // 0x25
	public uint BuffId; // 0x28
	public string UGCEntityID; // 0x30
	public byte SpecialFlagForItem; // 0x38

	// Methods

	// RVA: 0x26BFC1C Offset: 0x26BFC1C VA: 0x26BFC1C
	public static PickupProbeInventoryData CopyFrom(NFPGAAPNKDO source) { }

	// RVA: 0x26BFD54 Offset: 0x26BFD54 VA: 0x26BFD54
	public BJIJPAFGAEG ToPickUp() { }

	// RVA: 0x26BFD4C Offset: 0x26BFD4C VA: 0x26BFD4C
	public void .ctor() { }
}
