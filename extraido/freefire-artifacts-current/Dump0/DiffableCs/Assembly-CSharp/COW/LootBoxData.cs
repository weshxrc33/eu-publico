// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LootBoxData : CSVBaseData, IGetId // TypeDefIndex: 11333
{

	// Fields
	public ResourceID briefRes; // 0x10
	public ESourceType sourceTypeKey; // 0x14
	public ResourceID inGameRes; // 0x18
	public ResourceID previewRes; // 0x1C
	public uint sortId; // 0x20
	public ResourceID inGameTexture; // 0x24
	public uint NewMatType; // 0x28
	public uint iID; // 0x2C
	public bool IsWithEffect; // 0x30

	// Methods

	// RVA: 0x451CDD4 Offset: 0x451CDD4 VA: 0x451CDD4 Slot: 14
	public uint GetId() { }

	// RVA: 0x451CE2C Offset: 0x451CE2C VA: 0x451CE2C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451CE88 Offset: 0x451CE88 VA: 0x451CE88 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451D04C Offset: 0x451D04C VA: 0x451D04C
	public void .ctor() { }

	// RVA: 0x451D128 Offset: 0x451D128 VA: 0x451D128
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451D174 Offset: 0x451D174 VA: 0x451D174
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
