// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public class LocURLData : CSVBaseData // TypeDefIndex: 38594
{

	// Fields
	private Dictionary<int, string> keyToURL; // 0x10
	private string key; // 0x18

	// Properties
	public string Key { get; }
	public string Item { get; }

	// Methods

	// RVA: 0x70E0C38 Offset: 0x70E0C38 VA: 0x70E0C38
	public string get_Key() { }

	// RVA: 0x70E0C40 Offset: 0x70E0C40 VA: 0x70E0C40
	public string get_Item(LocLang locLang) { }

	// RVA: 0x70E0D00 Offset: 0x70E0D00 VA: 0x70E0D00 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x70E0D08 Offset: 0x70E0D08 VA: 0x70E0D08 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x70E0ED8 Offset: 0x70E0ED8 VA: 0x70E0ED8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Keys // TypeDefIndex: 38593
{

	// Fields
	public const string TERMS_OF_SERVICE = "LOC_URL_TERMS_OF_SERVICE";
	public const string TERMS_OF_PRIVACY = "LOC_URL_TERMS_OF_PRIVACY";
}
