// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NBGP2BigItemsConfig : CSVBaseData, IGetId // TypeDefIndex: 11700
{

	// Fields
	public uint BigItemType; // 0x10
	public ResourceID AcquiredBannerIconStart; // 0x14
	public ResourceID AcquiredBannerIconEnd; // 0x18
	public ResourceID AcquiredBannerVFX; // 0x1C
	public ResourceID AcquiredBannerSFX; // 0x20
	public string AcquiredBannerTitle; // 0x28
	public string AcquiredBannerDesc; // 0x30
	public string IngameModelRes; // 0x38
	public string MapIconRes; // 0x40

	// Methods

	// RVA: 0x4DDC884 Offset: 0x4DDC884 VA: 0x4DDC884 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDC8E0 Offset: 0x4DDC8E0 VA: 0x4DDC8E0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDC938 Offset: 0x4DDC938 VA: 0x4DDC938 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDC990 Offset: 0x4DDC990 VA: 0x4DDC990 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDC9E8 Offset: 0x4DDC9E8 VA: 0x4DDC9E8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDCBF0 Offset: 0x4DDCBF0 VA: 0x4DDCBF0
	public void .ctor() { }

	// RVA: 0x4DDCC78 Offset: 0x4DDCC78 VA: 0x4DDCC78
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDCCC4 Offset: 0x4DDCCC4 VA: 0x4DDCCC4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDCCCC Offset: 0x4DDCCCC VA: 0x4DDCCCC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDCCD4 Offset: 0x4DDCCD4 VA: 0x4DDCCD4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
