// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleLevelBuildConfigData : CSVBaseData, IGetId // TypeDefIndex: 11288
{

	// Fields
	public uint BuildID; // 0x10
	public uint[] AbilityID; // 0x18
	public string SelectBuildIcon; // 0x20
	public string BuildDescKey; // 0x28
	public ResourceID SelectBuildStyleBgRes; // 0x30
	public string SelectBuildAvatarIcon; // 0x38
	public string BuildNameKey; // 0x40
	public ResourceID MaxLevelVFX; // 0x48
	public ResourceID LevelUpVFX; // 0x4C
	public ResourceID PlayerStatsMaxLevelUIFX; // 0x50
	public ResourceID LevelUpAudio; // 0x54
	public ResourceID MaxLevelAudio; // 0x58

	// Methods

	// RVA: 0x4510F14 Offset: 0x4510F14 VA: 0x4510F14 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4510F70 Offset: 0x4510F70 VA: 0x4510F70 Slot: 14
	public uint GetId() { }

	// RVA: 0x4510FC8 Offset: 0x4510FC8 VA: 0x4510FC8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45113C0 Offset: 0x45113C0 VA: 0x45113C0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451162C Offset: 0x451162C VA: 0x451162C
	public void .ctor() { }

	// RVA: 0x45116B4 Offset: 0x45116B4 VA: 0x45116B4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4511700 Offset: 0x4511700 VA: 0x4511700
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4511708 Offset: 0x4511708 VA: 0x4511708
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
