// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerInGameGuideData : CSVBaseData // TypeDefIndex: 11708
{

	// Fields
	public TutorialUIType DisplayType; // 0x10
	public uint[] LinkBotagentECAId; // 0x18
	public uint[] MatchMode; // 0x20
	public string StringDisplayType; // 0x28
	public uint[] GameMode; // 0x30
	public uint[] GroupMode; // 0x38
	public uint[] ShowToNewbieChoice; // 0x40
	public string HintText; // 0x48
	public int IntEventType; // 0x50
	public float Shrink; // 0x54
	public int DisplaySubType; // 0x58
	public int DepthType; // 0x5C
	public float HideDelay; // 0x60
	public bool CanShowInWaitingRoom; // 0x64
	public bool OpenToNewBie; // 0x65
	public bool IsOpen; // 0x66
	public bool AboveBigMap; // 0x67
	public bool ShowEveryLauncher; // 0x68
	public bool AbovePopup; // 0x69
	public bool TapOnEmptyClose; // 0x6A

	// Properties
	public TutorialEventEnum EventType { get; }

	// Methods

	// RVA: 0x4DDEB78 Offset: 0x4DDEB78 VA: 0x4DDEB78
	public TutorialEventEnum get_EventType() { }

	// RVA: 0x4DDEBD0 Offset: 0x4DDEBD0 VA: 0x4DDEBD0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDEC2C Offset: 0x4DDEC2C VA: 0x4DDEC2C
	public uint GetId() { }

	// RVA: 0x4DDEC84 Offset: 0x4DDEC84 VA: 0x4DDEC84 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4DDEE64 Offset: 0x4DDEE64 VA: 0x4DDEE64 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DDF3F0 Offset: 0x4DDF3F0 VA: 0x4DDF3F0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDF6A8 Offset: 0x4DDF6A8 VA: 0x4DDF6A8
	public void .ctor() { }

	// RVA: 0x4DDF730 Offset: 0x4DDF730 VA: 0x4DDF730
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDF77C Offset: 0x4DDF77C VA: 0x4DDF77C
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x4DDF784 Offset: 0x4DDF784 VA: 0x4DDF784
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4DDF78C Offset: 0x4DDF78C VA: 0x4DDF78C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
