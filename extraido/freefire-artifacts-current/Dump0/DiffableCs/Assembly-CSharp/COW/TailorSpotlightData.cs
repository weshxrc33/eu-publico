// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorSpotlightData : CSVBaseData, IGetId // TypeDefIndex: 25066
{

	// Fields
	public uint SpotlightItemId; // 0x10
	public List<uint> ClothItemids; // 0x18
	public uint SpotlightLobbyResId; // 0x20
	public uint SpotlightIngameResID; // 0x24

	// Methods

	// RVA: 0x4593078 Offset: 0x4593078 VA: 0x4593078 Slot: 14
	public uint GetId() { }

	// RVA: 0x45930D8 Offset: 0x45930D8 VA: 0x45930D8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4593138 Offset: 0x4593138 VA: 0x4593138 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x459319C Offset: 0x459319C VA: 0x459319C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45934D8 Offset: 0x45934D8 VA: 0x45934D8
	public void .ctor() { }

	// RVA: 0x4593590 Offset: 0x4593590 VA: 0x4593590
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4593598 Offset: 0x4593598 VA: 0x4593598
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45935E4 Offset: 0x45935E4 VA: 0x45935E4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
