// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EpicClothesTextData : CSVBaseData, IGetId // TypeDefIndex: 11268
{

	// Fields
	public uint ClothesID; // 0x10
	public string[] Conditions; // 0x18
	public ResourceID WaitingRoomEffect; // 0x20
	public ResourceID[] KillEffects; // 0x28
	public ResourceID[] ActionEffects; // 0x30
	public ResourceID[] InGameActionEffects; // 0x38
	public ResourceID Flag; // 0x40
	public ResourceID ToggleIcon; // 0x44
	public uint ChickenSprite; // 0x48
	public uint LootBox; // 0x4C

	// Methods

	// RVA: 0x43F352C Offset: 0x43F352C VA: 0x43F352C Slot: 14
	public uint GetId() { }

	// RVA: 0x43F3584 Offset: 0x43F3584 VA: 0x43F3584 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F35E0 Offset: 0x43F35E0 VA: 0x43F35E0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F39A8 Offset: 0x43F39A8 VA: 0x43F39A8
	public ResourceID GetEffect(ResourceID[] reses, int level) { }

	// RVA: 0x43F3AA4 Offset: 0x43F3AA4 VA: 0x43F3AA4
	public void .ctor() { }

	// RVA: 0x43F3B2C Offset: 0x43F3B2C VA: 0x43F3B2C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F3B78 Offset: 0x43F3B78 VA: 0x43F3B78
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
