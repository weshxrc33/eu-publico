// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AchievementsRankConfig : CSVBaseData, IGetId // TypeDefIndex: 11211
{

	// Fields
	public uint RankLevel; // 0x10
	public uint Percentage; // 0x14
	public string BaseColor; // 0x18

	// Methods

	// RVA: 0x42E369C Offset: 0x42E369C VA: 0x42E369C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E36F8 Offset: 0x42E36F8 VA: 0x42E36F8 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E3750 Offset: 0x42E3750 VA: 0x42E3750 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E3818 Offset: 0x42E3818 VA: 0x42E3818
	public void .ctor() { }

	// RVA: 0x42E38A0 Offset: 0x42E38A0 VA: 0x42E38A0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E38EC Offset: 0x42E38EC VA: 0x42E38EC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
