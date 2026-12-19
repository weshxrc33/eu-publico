// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TechAirDropSkin : CSVBaseData, IGetId // TypeDefIndex: 11934
{

	// Fields
	public string TechPointInactiveIconName; // 0x10
	public string actSys; // 0x18
	public string LaserOffPos; // 0x20
	public string TechPointActiveGlowColor; // 0x28
	public string TechPointActiveIcon; // 0x30
	public string CreateTipsKey; // 0x38
	public string UnlockTipsKey; // 0x40
	public string EnemyUnlockTipsKey; // 0x48
	public string IconName; // 0x50
	public string TechPointActiveIconName; // 0x58
	public ResourceID TechPointActiveTrailVFX; // 0x60
	public ResourceID LootLaserResID; // 0x64
	public ResourceID EnemyUnlockTipsResID; // 0x68
	public ResourceID VFXOccupyingResID; // 0x6C
	public ResourceID UnlockTipsResID; // 0x70
	public ResourceID CreateSoundResID; // 0x74
	public ResourceID LaserResID; // 0x78
	public ResourceID CreateTipsResID; // 0x7C
	public ResourceID UnlockInstantSoundResID; // 0x80
	public ResourceID DisappearEffectResID; // 0x84
	public ResourceID AppetizerUnlockInstantEffectResID; // 0x88
	public ResourceID UnlockInstantEffectResID; // 0x8C
	public ResourceID VFXInteractFence; // 0x90
	public ResourceID OpenEffectResID; // 0x94
	public ResourceID UnlockCountDownLabelResID; // 0x98
	public ResourceID UnlockEffectResID; // 0x9C
	public uint SkinType; // 0xA0
	public ResourceID ModelResID; // 0xA4
	public ResourceID SFXOccupyingResID; // 0xA8

	// Methods

	// RVA: 0x50D2C80 Offset: 0x50D2C80 VA: 0x50D2C80 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D2CDC Offset: 0x50D2CDC VA: 0x50D2CDC Slot: 14
	public uint GetId() { }

	// RVA: 0x50D2D34 Offset: 0x50D2D34 VA: 0x50D2D34 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D2D8C Offset: 0x50D2D8C VA: 0x50D2D8C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D2DE4 Offset: 0x50D2DE4 VA: 0x50D2DE4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D32B4 Offset: 0x50D32B4 VA: 0x50D32B4
	public void .ctor() { }

	// RVA: 0x50D333C Offset: 0x50D333C VA: 0x50D333C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D3388 Offset: 0x50D3388 VA: 0x50D3388
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D3390 Offset: 0x50D3390 VA: 0x50D3390
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D3398 Offset: 0x50D3398 VA: 0x50D3398
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
