// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankingTipsShowRules : CSVBaseData, IGetId // TypeDefIndex: 11820
{

	// Fields
	public uint IndexId; // 0x10
	public uint ShowRulesId; // 0x14
	public uint IntervalTime; // 0x18
	public uint DurationTime; // 0x1C
	public uint ChangeTime; // 0x20

	// Methods

	// RVA: 0x4F323A4 Offset: 0x4F323A4 VA: 0x4F323A4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F32400 Offset: 0x4F32400 VA: 0x4F32400 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F32458 Offset: 0x4F32458 VA: 0x4F32458 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F324B0 Offset: 0x4F324B0 VA: 0x4F324B0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F32508 Offset: 0x4F32508 VA: 0x4F32508 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F32608 Offset: 0x4F32608 VA: 0x4F32608
	public void .ctor() { }

	// RVA: 0x4F32690 Offset: 0x4F32690 VA: 0x4F32690
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F326DC Offset: 0x4F326DC VA: 0x4F326DC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F326E4 Offset: 0x4F326E4 VA: 0x4F326E4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F326EC Offset: 0x4F326EC VA: 0x4F326EC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
