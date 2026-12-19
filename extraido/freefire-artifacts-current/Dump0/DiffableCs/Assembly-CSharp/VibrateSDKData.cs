// Dll : Assembly-CSharp.dll
// Namespace: 
public class VibrateSDKData : CSVBaseData // TypeDefIndex: 29
{

	// Fields
	public int id; // 0x10
	public string effect_name; // 0x18
	public int priority; // 0x20
	public int seting_type; // 0x24
	public bool isSettingOpen; // 0x28
	public float duration; // 0x2C
	public string vibrateContent; // 0x30
	public int setting_type_Group; // 0x38
	public int amplitude; // 0x3C

	// Methods

	// RVA: 0x153C068 Offset: 0x153C068 VA: 0x153C068 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153C074 Offset: 0x153C074 VA: 0x153C074 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153C288 Offset: 0x153C288 VA: 0x153C288
	public void .ctor() { }
}
