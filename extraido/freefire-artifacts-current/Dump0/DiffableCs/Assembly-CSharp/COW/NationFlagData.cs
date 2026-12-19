// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NationFlagData : CSVBaseData, IEventContext // TypeDefIndex: 24916
{

	// Fields
	public string countryOrArea; // 0x10
	public string region; // 0x18
	public string key; // 0x20
	public string locKey; // 0x28
	public string icon; // 0x30
	public bool switchFlag; // 0x38
	public bool isOpen; // 0x39

	// Methods

	// RVA: 0x455458C Offset: 0x455458C VA: 0x455458C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x45545EC Offset: 0x45545EC VA: 0x45545EC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4554930 Offset: 0x4554930 VA: 0x4554930
	public void .ctor() { }

	// RVA: 0x45549B8 Offset: 0x45549B8 VA: 0x45549B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4554A04 Offset: 0x4554A04 VA: 0x4554A04
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
