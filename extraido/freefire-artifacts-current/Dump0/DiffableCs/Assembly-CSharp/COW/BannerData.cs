// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BannerData : CSVBaseData, IGetId // TypeDefIndex: 11273
{

	// Fields
	public string baseResName; // 0x10
	public ResourceID effectRes; // 0x18
	public uint sortId; // 0x1C
	public uint iID; // 0x20
	public int IntSourceType; // 0x24
	public bool NotInCDN; // 0x28
	public ResourceID baseRes; // 0x2C
	public static bool LocIdxSerialized; // 0x0
	public uint nameId; // 0x30

	// Properties
	public string name { get; }
	public ESourceType sourceTypeKey { get; }

	// Methods

	// RVA: 0x450DF34 Offset: 0x450DF34 VA: 0x450DF34 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x450DF90 Offset: 0x450DF90 VA: 0x450DF90 Slot: 14
	public uint GetId() { }

	// RVA: 0x450DFE8 Offset: 0x450DFE8 VA: 0x450DFE8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x450E040 Offset: 0x450E040 VA: 0x450E040 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x450E098 Offset: 0x450E098 VA: 0x450E098 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x450E2C4 Offset: 0x450E2C4 VA: 0x450E2C4
	public string get_name() { }

	// RVA: 0x450E354 Offset: 0x450E354 VA: 0x450E354 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x450E3F4 Offset: 0x450E3F4 VA: 0x450E3F4
	public ESourceType get_sourceTypeKey() { }

	// RVA: 0x450E44C Offset: 0x450E44C VA: 0x450E44C
	public void .ctor() { }

	// RVA: 0x450E4D4 Offset: 0x450E4D4 VA: 0x450E4D4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x450E520 Offset: 0x450E520 VA: 0x450E520
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x450E528 Offset: 0x450E528 VA: 0x450E528
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x450E530 Offset: 0x450E530 VA: 0x450E530
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x450E538 Offset: 0x450E538 VA: 0x450E538
	public void <>iFixBaseProxy_PostDeserializeData() { }
}
