// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SeasonYearConfig : CSVBaseData, IGetId // TypeDefIndex: 11875
{

	// Fields
	public string Year; // 0x10
	public string ExtralCDN2; // 0x18
	public string ExtralCDN1; // 0x20
	public string MainBGCDN; // 0x28
	public string SeasonYearTitle; // 0x30
	public string SeasonTripRewardBG; // 0x38
	public string SeasonKickOffSprite; // 0x40
	public string SeasonTripSprite; // 0x48
	public string MainPageUnLightUpCSIcon; // 0x50
	public string MainPageUnLightUpBRIcon; // 0x58
	public string MainPageUnOpenCSIcon; // 0x60
	public string MainPageUnOpenBRIcon; // 0x68
	public string MainPageInProgressCSIcon; // 0x70
	public string MainPageInProgressBRIcon; // 0x78
	public string EntranceVFXResId; // 0x80
	public string Icon; // 0x88
	public uint SeasonYearId; // 0x90

	// Methods

	// RVA: 0x5012F54 Offset: 0x5012F54 VA: 0x5012F54 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5012FB0 Offset: 0x5012FB0 VA: 0x5012FB0 Slot: 14
	public uint GetId() { }

	// RVA: 0x5013008 Offset: 0x5013008 VA: 0x5013008 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5013060 Offset: 0x5013060 VA: 0x5013060 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50130B8 Offset: 0x50130B8 VA: 0x50130B8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50133F4 Offset: 0x50133F4 VA: 0x50133F4
	public void .ctor() { }

	// RVA: 0x501347C Offset: 0x501347C VA: 0x501347C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50134C8 Offset: 0x50134C8 VA: 0x50134C8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50134D0 Offset: 0x50134D0 VA: 0x50134D0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50134D8 Offset: 0x50134D8 VA: 0x50134D8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
