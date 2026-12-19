// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorHaloData : CSVBaseData, IGetId // TypeDefIndex: 25064
{

	// Fields
	public uint EffectItemID; // 0x10
	public HashSet<uint> ClothesID; // 0x18

	// Methods

	// RVA: 0x45928D0 Offset: 0x45928D0 VA: 0x45928D0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4592930 Offset: 0x4592930 VA: 0x4592930 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4592990 Offset: 0x4592990 VA: 0x4592990 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x45929F4 Offset: 0x45929F4 VA: 0x45929F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4592BC4 Offset: 0x4592BC4 VA: 0x4592BC4
	public void .ctor() { }

	// RVA: 0x4592C7C Offset: 0x4592C7C VA: 0x4592C7C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4592C84 Offset: 0x4592C84 VA: 0x4592C84
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4592CD0 Offset: 0x4592CD0 VA: 0x4592CD0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
