// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InteractionPlatformConfig : CSVBaseData, IGetId // TypeDefIndex: 11593
{

	// Fields
	public ResourceID[] AvailableVFXResID; // 0x10
	public ResourceID[] ClaimVFXResID; // 0x18
	public string PreviewIconName; // 0x20
	public ResourceID[] ClaimFlyVFXResID; // 0x28
	public string MapIconName; // 0x30
	public ResourceID ColliderResID; // 0x38
	public ResourceID ModelResID; // 0x3C
	public ResourceID ClaimSFXResID; // 0x40
	public float StreamerExtraRange; // 0x44
	public ResourceID PreviewItemContainerResID; // 0x48
	public uint Type; // 0x4C
	public ResourceID InteractionRangeVFXResID; // 0x50
	public int AvailableVFXDelayMs; // 0x54
	public int ClaimDurationMs; // 0x58
	public int PreviewIconDelayMs; // 0x5C

	// Methods

	// RVA: 0x4B43C10 Offset: 0x4B43C10 VA: 0x4B43C10 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B43C6C Offset: 0x4B43C6C VA: 0x4B43C6C Slot: 14
	public uint GetId() { }

	// RVA: 0x4B43CC4 Offset: 0x4B43CC4 VA: 0x4B43CC4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4B43D1C Offset: 0x4B43D1C VA: 0x4B43D1C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4B43D74 Offset: 0x4B43D74 VA: 0x4B43D74 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4B44064 Offset: 0x4B44064 VA: 0x4B44064
	public void .ctor() { }

	// RVA: 0x4B440EC Offset: 0x4B440EC VA: 0x4B440EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B44138 Offset: 0x4B44138 VA: 0x4B44138
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4B44140 Offset: 0x4B44140 VA: 0x4B44140
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4B44148 Offset: 0x4B44148 VA: 0x4B44148
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
