// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelEntranceData : CSVBaseData // TypeDefIndex: 11619
{

	// Fields
	public uint[] GoposV1; // 0x10
	public uint[] GoposV2; // 0x18
	public string EntranceNameKey; // 0x20
	public string IconResId; // 0x28
	public string IconShow; // 0x30
	public string DetailTips; // 0x38
	public uint EntranceId; // 0x40
	public uint AnnounceSort; // 0x44
	public uint UnlockNum; // 0x48
	public uint UnlockNumGuest; // 0x4C
	public uint AnnounceLevel; // 0x50
	public uint LockStatus; // 0x54
	public uint UnlockType; // 0x58
	public bool IsShowInNewBieCorner; // 0x5C
	public bool ExcludeVeteran; // 0x5D
	public bool IsShowInAnnounce; // 0x5E

	// Methods

	// RVA: 0x4CABA50 Offset: 0x4CABA50 VA: 0x4CABA50 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CABCD0 Offset: 0x4CABCD0 VA: 0x4CABCD0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CABD2C Offset: 0x4CABD2C VA: 0x4CABD2C
	public void .ctor() { }

	// RVA: 0x4CABDB4 Offset: 0x4CABDB4 VA: 0x4CABDB4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x4CABDBC Offset: 0x4CABDBC VA: 0x4CABDBC
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
