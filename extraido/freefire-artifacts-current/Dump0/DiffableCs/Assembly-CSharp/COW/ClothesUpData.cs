// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesUpData : CSVBaseData, IGetId // TypeDefIndex: 11267
{

	// Fields
	public uint ID; // 0x10
	public uint ClothesID; // 0x14
	public uint EffectsTriggerID; // 0x18
	public uint ClothesUpID; // 0x1C
	public ResourceID EffectIDM; // 0x20
	public ResourceID EffectIDF; // 0x24

	// Methods

	// RVA: 0x43F3144 Offset: 0x43F3144 VA: 0x43F3144 Slot: 14
	public uint GetId() { }

	// RVA: 0x43F319C Offset: 0x43F319C VA: 0x43F319C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F31F8 Offset: 0x43F31F8 VA: 0x43F31F8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F3450 Offset: 0x43F3450 VA: 0x43F3450
	public void .ctor() { }

	// RVA: 0x43F34D8 Offset: 0x43F34D8 VA: 0x43F34D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F3524 Offset: 0x43F3524 VA: 0x43F3524
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
