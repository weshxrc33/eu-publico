// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NetherWorldVisualConfigData : CSVBaseData, IGetId // TypeDefIndex: 11701
{

	// Fields
	public Vector3 pos; // 0x10
	public Vector3 rot; // 0x1C
	public string WeatherName; // 0x28
	public uint MapID; // 0x30
	public ResourceID ScreenNoiseVfx; // 0x34
	public ResourceID FullScreenVfx; // 0x38
	public float ExitDuration; // 0x3C
	public float EnterDuration; // 0x40
	public ResourceID prefabResId; // 0x44

	// Methods

	// RVA: 0x4DDCCDC Offset: 0x4DDCCDC VA: 0x4DDCCDC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDCD38 Offset: 0x4DDCD38 VA: 0x4DDCD38 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDCD90 Offset: 0x4DDCD90 VA: 0x4DDCD90 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDCDE8 Offset: 0x4DDCDE8 VA: 0x4DDCDE8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDCE40 Offset: 0x4DDCE40 VA: 0x4DDCE40 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDD014 Offset: 0x4DDD014 VA: 0x4DDD014
	public void .ctor() { }

	// RVA: 0x4DDD09C Offset: 0x4DDD09C VA: 0x4DDD09C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDD0E8 Offset: 0x4DDD0E8 VA: 0x4DDD0E8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDD0F0 Offset: 0x4DDD0F0 VA: 0x4DDD0F0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDD0F8 Offset: 0x4DDD0F8 VA: 0x4DDD0F8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
