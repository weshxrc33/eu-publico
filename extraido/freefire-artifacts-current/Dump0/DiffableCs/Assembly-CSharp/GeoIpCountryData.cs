// Dll : Assembly-CSharp.dll
// Namespace: 
public class GeoIpCountryData : CSVBaseData // TypeDefIndex: 19
{

	// Fields
	public string CountryCode; // 0x10
	public bool IsBlackBlood; // 0x18
	public bool IsNoBlood; // 0x19
	public bool IsNoGacha; // 0x1A
	public bool Is18AgeShow; // 0x1B
	public bool IsNotPPTOP; // 0x1C
	public int DefaultBlood; // 0x20
	public bool IsNoLBS; // 0x24

	// Methods

	// RVA: 0x153A730 Offset: 0x153A730 VA: 0x153A730 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153A738 Offset: 0x153A738 VA: 0x153A738 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153A940 Offset: 0x153A940 VA: 0x153A940
	public void .ctor() { }
}
