// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChestChangeSkinData : CSVBaseData, IGetId // TypeDefIndex: 11313
{

	// Fields
	public Vector3 OneButtonPosOffset; // 0x10
	public Vector3 MultiButtonPosOffset; // 0x1C
	public Vector3 OneDiscountPosOffset; // 0x28
	public Vector3 MultiDiscountPosOffset; // 0x34
	public string LobbyEntranceAnimClip; // 0x40
	public ResourceID BackgroundVFX; // 0x48
	public uint DiscountVFXType; // 0x4C
	public ResourceID TTVFX; // 0x50
	public ResourceID TokenWheelPoolBGVFX; // 0x54
	public ResourceID TitleVFX; // 0x58
	public uint ChangeSkinType; // 0x5C
	public ResourceID MultiButtonVFX; // 0x60
	public ResourceID LobbyEntranceVFX; // 0x64
	public ResourceID OneButtonVFX; // 0x68

	// Methods

	// RVA: 0x45183A4 Offset: 0x45183A4 VA: 0x45183A4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4518400 Offset: 0x4518400 VA: 0x4518400 Slot: 14
	public uint GetId() { }

	// RVA: 0x4518458 Offset: 0x4518458 VA: 0x4518458 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x45184B0 Offset: 0x45184B0 VA: 0x45184B0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4518508 Offset: 0x4518508 VA: 0x4518508 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4518760 Offset: 0x4518760 VA: 0x4518760
	public void .ctor() { }

	// RVA: 0x45187E8 Offset: 0x45187E8 VA: 0x45187E8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4518834 Offset: 0x4518834 VA: 0x4518834
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451883C Offset: 0x451883C VA: 0x451883C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4518844 Offset: 0x4518844 VA: 0x4518844
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
