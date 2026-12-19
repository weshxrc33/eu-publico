// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigItemInteractDropConfigData : CSVBaseData, IGetId // TypeDefIndex: 11293
{

	// Fields
	public string ingame_model_res; // 0x10
	public string map_icon_res; // 0x18
	public ResourceID VfxLightPrompt; // 0x20
	public ResourceID VfxSmoke; // 0x24
	public ResourceID SoundUnlockExplode; // 0x28
	public ResourceID SoundUnlock; // 0x2C
	public ResourceID SoundAudioSource3D; // 0x30
	public uint type; // 0x34
	public ResourceID VfxOccupyRadiusInactive; // 0x38
	public ResourceID VfxOccupyRadiusActive; // 0x3C
	public ResourceID VfxOccupyBreath; // 0x40
	public ResourceID VfxSmallSmoke; // 0x44

	// Methods

	// RVA: 0x4512DF4 Offset: 0x4512DF4 VA: 0x4512DF4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4512E50 Offset: 0x4512E50 VA: 0x4512E50 Slot: 14
	public uint GetId() { }

	// RVA: 0x4512EA8 Offset: 0x4512EA8 VA: 0x4512EA8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4512F00 Offset: 0x4512F00 VA: 0x4512F00 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4512F58 Offset: 0x4512F58 VA: 0x4512F58 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x45131AC Offset: 0x45131AC VA: 0x45131AC
	public void .ctor() { }

	// RVA: 0x4513234 Offset: 0x4513234 VA: 0x4513234
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4513280 Offset: 0x4513280 VA: 0x4513280
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4513288 Offset: 0x4513288 VA: 0x4513288
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4513290 Offset: 0x4513290 VA: 0x4513290
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
