// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorEffectData : CSVBaseData, IGetId // TypeDefIndex: 25063
{

	// Fields
	public uint EffectItemID; // 0x10
	public HashSet<uint> ClothesID; // 0x18

	// Methods

	// RVA: 0x45924C8 Offset: 0x45924C8 VA: 0x45924C8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4592528 Offset: 0x4592528 VA: 0x4592528 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4592588 Offset: 0x4592588 VA: 0x4592588 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x45925EC Offset: 0x45925EC VA: 0x45925EC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45927BC Offset: 0x45927BC VA: 0x45927BC
	public void .ctor() { }

	// RVA: 0x4592874 Offset: 0x4592874 VA: 0x4592874
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x459287C Offset: 0x459287C VA: 0x459287C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45928C8 Offset: 0x45928C8 VA: 0x45928C8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
