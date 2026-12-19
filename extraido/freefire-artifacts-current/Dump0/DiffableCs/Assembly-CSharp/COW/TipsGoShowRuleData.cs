// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TipsGoShowRuleData : CSVBaseData // TypeDefIndex: 11940
{

	// Fields
	public string StringTipType; // 0x10
	public uint LevelLimit; // 0x18

	// Properties
	public ETipsType TipType { get; }

	// Methods

	// RVA: 0x50D44E4 Offset: 0x50D44E4 VA: 0x50D44E4
	public ETipsType get_TipType() { }

	// RVA: 0x50D46A4 Offset: 0x50D46A4 VA: 0x50D46A4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50D47D0 Offset: 0x50D47D0 VA: 0x50D47D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D4840 Offset: 0x50D4840 VA: 0x50D4840 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D48EC Offset: 0x50D48EC VA: 0x50D48EC
	public void .ctor() { }

	// RVA: 0x50D4974 Offset: 0x50D4974 VA: 0x50D4974
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x50D497C Offset: 0x50D497C VA: 0x50D497C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D49C8 Offset: 0x50D49C8 VA: 0x50D49C8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
