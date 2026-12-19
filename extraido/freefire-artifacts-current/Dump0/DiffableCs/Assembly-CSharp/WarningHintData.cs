// Dll : Assembly-CSharp.dll
// Namespace: 
public class WarningHintData : CSVBaseData // TypeDefIndex: 33
{

	// Fields
	public int ID; // 0x10
	public float MaxDistance; // 0x14
	public float MinDistance; // 0x18
	public float Duration; // 0x1C
	public int Priority; // 0x20
	public ResourceID EffectRes; // 0x24
	public float MinTransparency; // 0x28
	public int CountLimit; // 0x2C
	public bool IsOpen; // 0x30

	// Methods

	// RVA: 0x153CCA8 Offset: 0x153CCA8 VA: 0x153CCA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153CCB4 Offset: 0x153CCB4 VA: 0x153CCB4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153CF7C Offset: 0x153CF7C VA: 0x153CF7C
	public void .ctor() { }
}
