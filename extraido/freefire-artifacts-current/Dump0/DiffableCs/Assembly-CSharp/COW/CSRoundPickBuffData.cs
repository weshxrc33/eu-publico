// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSRoundPickBuffData : CSVBaseData // TypeDefIndex: 11406
{

	// Fields
	public uint Id; // 0x10
	public string Desc; // 0x18
	public string DescParams; // 0x20
	public string[] Params; // 0x28
	public uint level; // 0x30
	public uint maxLevel; // 0x34
	public string name; // 0x38
	public ResourceID icon; // 0x40
	public ResourceID iconQuality; // 0x44
	public uint showType; // 0x48

	// Methods

	// RVA: 0x475BEA8 Offset: 0x475BEA8 VA: 0x475BEA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475BF04 Offset: 0x475BF04 VA: 0x475BF04 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475C36C Offset: 0x475C36C VA: 0x475C36C
	public void .ctor() { }

	// RVA: 0x475C3F4 Offset: 0x475C3F4 VA: 0x475C3F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475C440 Offset: 0x475C440 VA: 0x475C440
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
