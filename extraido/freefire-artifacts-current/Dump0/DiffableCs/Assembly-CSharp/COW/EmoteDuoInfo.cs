// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EmoteDuoInfo : CSVBaseData // TypeDefIndex: 11354
{

	// Fields
	public uint EmoteId; // 0x10
	public ResourceID PreviewDuoAnimationMale; // 0x14
	public ResourceID VFXPreviewDuoMale; // 0x18
	public ResourceID PreviewDuoAnimationIdleMale; // 0x1C
	public ResourceID PreviewDuoAnimationFeMale; // 0x20
	public ResourceID VFXPreviewDuoFemale; // 0x24
	public ResourceID PreviewDuoAnimationIdleFeMale; // 0x28
	public PIHHNDFLIFC LocationType; // 0x2C
	public ResourceID DuoInviterMaleID; // 0x30
	public ResourceID VFXDuoMaleInviteID; // 0x34
	public ResourceID DuoInviterMaleIdleID; // 0x38
	public ResourceID VFXDuoMaleInviteIdleID; // 0x3C
	public ResourceID DuoInviteeMaleID; // 0x40
	public ResourceID DuoInviteeMaleIdleID; // 0x44
	public ResourceID DuoInviterFemaleID; // 0x48
	public ResourceID VFXDuoFemaleInviteID; // 0x4C
	public ResourceID DuoInviterFemaleIdleID; // 0x50
	public ResourceID VFXDuoFemaleInviteIdleID; // 0x54
	public ResourceID DuoInviteeFemaleID; // 0x58
	public ResourceID DuoInviteeFemaleIdleID; // 0x5C
	public float DistanceValue; // 0x60
	public ResourceID DuoMaleInviteID; // 0x64
	public ResourceID DuoMaleInviteIdleID; // 0x68
	public ResourceID DuoFemaleInviteID; // 0x6C
	public ResourceID DuoFemaleInviteIdleID; // 0x70
	public ResourceID SFXResourceID; // 0x74
	public ResourceID FreezeLoopSFXResourceID; // 0x78
	public uint IsFollowEmote; // 0x7C
	public Vector3 LobbyPositionOffsetParam; // 0x80
	public Vector3 PreviewPositionParam; // 0x8C
	public Vector3 LobbyPreviewPositionParam; // 0x98

	// Methods

	// RVA: 0x46328C8 Offset: 0x46328C8 VA: 0x46328C8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4632924 Offset: 0x4632924 VA: 0x4632924 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4633330 Offset: 0x4633330 VA: 0x4633330
	public static bool IsDuoEmote(uint emoteId) { }

	// RVA: 0x46333D4 Offset: 0x46333D4 VA: 0x46333D4
	public void .ctor() { }

	// RVA: 0x46334CC Offset: 0x46334CC VA: 0x46334CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4633518 Offset: 0x4633518 VA: 0x4633518
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
