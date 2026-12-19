// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SFRoleplayPlayerAbilityConfig : CSVBaseData, IGetId // TypeDefIndex: 11880
{

	// Fields
	public Color32 RoleLabelColor; // 0x10
	public string RoleIcon; // 0x18
	public string NotificationIcon; // 0x20
	public string NotificationBG; // 0x28
	public string NotificationAnimation; // 0x30
	public string EnergyNormalIcon; // 0x38
	public string EnergyActivatedIcon; // 0x40
	public string EnergyProfessionIcon; // 0x48
	public string TeamRoleIcon; // 0x50
	public ResourceID ChangeRoleVFX; // 0x58
	public ResourceID ChangeRoleSound; // 0x5C
	public string ChangeRoleUIFXAnimation; // 0x60
	public string Params; // 0x68
	public string RoleName; // 0x70
	public string RoleDesc; // 0x78
	public string RoleSummary; // 0x80
	public string LabelColor; // 0x88
	public string NotificationDesc; // 0x90
	public string RoleIcones; // 0x98
	public uint[] GroupMode; // 0xA0
	public uint[] GameMode; // 0xA8
	public ResourceID CabinProjectionRes; // 0xB0
	public uint MaxEnergy; // 0xB4
	public uint Id; // 0xB8
	public uint EnergyConsumption; // 0xBC
	public uint Type; // 0xC0
	public uint MaxCount; // 0xC4
	public ResourceID GhostCircleVFX; // 0xC8

	// Methods

	// RVA: 0x5013F00 Offset: 0x5013F00 VA: 0x5013F00 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x5014598 Offset: 0x5014598 VA: 0x5014598 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50145F4 Offset: 0x50145F4 VA: 0x50145F4 Slot: 14
	public uint GetId() { }

	// RVA: 0x501464C Offset: 0x501464C VA: 0x501464C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50146A4 Offset: 0x50146A4 VA: 0x50146A4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50146FC Offset: 0x50146FC VA: 0x50146FC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5014A0C Offset: 0x5014A0C VA: 0x5014A0C
	public void .ctor() { }

	// RVA: 0x5014AE8 Offset: 0x5014AE8 VA: 0x5014AE8
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x5014AF0 Offset: 0x5014AF0 VA: 0x5014AF0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5014B3C Offset: 0x5014B3C VA: 0x5014B3C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5014B44 Offset: 0x5014B44 VA: 0x5014B44
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5014B4C Offset: 0x5014B4C VA: 0x5014B4C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
