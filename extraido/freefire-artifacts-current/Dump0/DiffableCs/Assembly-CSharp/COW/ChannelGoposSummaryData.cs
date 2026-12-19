// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChannelGoposSummaryData : CSVBaseData, IGetId // TypeDefIndex: 11307
{

	// Fields
	public uint Channel; // 0x10
	public uint Priority; // 0x14
	public uint GoposFormat; // 0x18
	public string SubgoposFormat; // 0x20
	public string ChannelIcon; // 0x28
	public string ChannelKEY; // 0x30

	// Methods

	// RVA: 0x45162E0 Offset: 0x45162E0 VA: 0x45162E0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451633C Offset: 0x451633C VA: 0x451633C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451656C Offset: 0x451656C VA: 0x451656C Slot: 14
	public uint GetId() { }

	// RVA: 0x45165C4 Offset: 0x45165C4 VA: 0x45165C4
	public void .ctor() { }

	// RVA: 0x451664C Offset: 0x451664C VA: 0x451664C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4516698 Offset: 0x4516698 VA: 0x4516698
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
