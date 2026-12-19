// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerGuideData : CSVBaseData // TypeDefIndex: 11707
{

	// Fields
	public int Precdt1; // 0x10
	public int Precdt_value1; // 0x14
	public int Precdt2; // 0x18
	public int Precdt_value2; // 0x1C
	public int Precdt3; // 0x20
	public int Precdt_value3; // 0x24
	public int Precdt4; // 0x28
	public int Precdt_value4; // 0x2C
	public int GuideId; // 0x30
	public string GuideIntroKey; // 0x38
	public string GuideTitleKey; // 0x40
	public bool OpenToNewbie; // 0x48
	public bool IsOpen; // 0x49
	public bool IsForceClickFinish; // 0x4A
	public bool IsShowWithMask; // 0x4B
	public bool IsUseBackendFlag; // 0x4C
	public uint[] NextGuideIds; // 0x50
	public int LobbyEntranceShowPrority; // 0x58
	public bool UncloseIfShowNewGuide; // 0x5C
	public bool DefaultShowedIfNotGetData; // 0x5D
	public bool IsShowWhenTakePhotoState; // 0x5E

	// Methods

	// RVA: 0x4DDE54C Offset: 0x4DDE54C VA: 0x4DDE54C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDE5A8 Offset: 0x4DDE5A8 VA: 0x4DDE5A8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DDEA9C Offset: 0x4DDEA9C VA: 0x4DDEA9C
	public void .ctor() { }

	// RVA: 0x4DDEB24 Offset: 0x4DDEB24 VA: 0x4DDEB24
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDEB70 Offset: 0x4DDEB70 VA: 0x4DDEB70
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
