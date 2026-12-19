// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkDialogueConfig : CSVBaseData, IGetId // TypeDefIndex: 11905
{

	// Fields
	public string TriggerWorlds; // 0x10
	public string Condition; // 0x18
	public uint StageID; // 0x20
	public ResourceID AnimSound; // 0x24
	public uint UniqueID; // 0x28
	public uint TemperID; // 0x2C
	public uint SurvivalStatus; // 0x30

	// Methods

	// RVA: 0x501AB4C Offset: 0x501AB4C VA: 0x501AB4C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501ABA8 Offset: 0x501ABA8 VA: 0x501ABA8 Slot: 14
	public uint GetId() { }

	// RVA: 0x501AC00 Offset: 0x501AC00 VA: 0x501AC00 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501AC58 Offset: 0x501AC58 VA: 0x501AC58 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501ACB0 Offset: 0x501ACB0 VA: 0x501ACB0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501AE68 Offset: 0x501AE68 VA: 0x501AE68
	public void .ctor() { }

	// RVA: 0x501AEF0 Offset: 0x501AEF0 VA: 0x501AEF0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501AF3C Offset: 0x501AF3C VA: 0x501AF3C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501AF44 Offset: 0x501AF44 VA: 0x501AF44
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501AF4C Offset: 0x501AF4C VA: 0x501AF4C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
