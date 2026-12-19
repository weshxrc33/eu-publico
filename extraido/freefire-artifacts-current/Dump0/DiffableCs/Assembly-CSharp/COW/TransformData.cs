// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TransformData : CSVBaseData // TypeDefIndex: 11357
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public uint TransformType; // 0x18
	public string Name; // 0x20
	public string Desc; // 0x28
	public string OutGameKey1; // 0x30
	public string OutGameKey2; // 0x38
	public ResourceID InGameIcon1; // 0x40
	public ResourceID InGameIcon2; // 0x44
	public ResourceID AnimationMaleBeforeID; // 0x48
	public ResourceID AnimationMaleAfterID; // 0x4C
	public ResourceID AnimationFemaleBeforeID; // 0x50
	public ResourceID AnimationFemaleAfterID; // 0x54
	public ResourceID AnimationMaleBeforeID2; // 0x58
	public ResourceID AnimationMaleAfterID2; // 0x5C
	public ResourceID AnimationFemaleBeforeID2; // 0x60
	public ResourceID AnimationFemaleAfterID2; // 0x64
	public ResourceID AnimationMaleBeforeID3; // 0x68
	public ResourceID AnimationMaleAfterID3; // 0x6C
	public ResourceID AnimationFemaleBeforeID3; // 0x70
	public ResourceID AnimationFemaleAfterID3; // 0x74
	public ResourceID AnimationMaleBeforeID4; // 0x78
	public ResourceID AnimationMaleAfterID4; // 0x7C
	public ResourceID AnimationFemaleBeforeID4; // 0x80
	public ResourceID AnimationFemaleAfterID4; // 0x84
	public ResourceID TransformVFXLobbyMale; // 0x88
	public ResourceID TransformVFXIngameMale; // 0x8C
	public ResourceID TransformVFXLobbyFemale; // 0x90
	public ResourceID TransformVFXIngameFemale; // 0x94
	public ResourceID TransformVFXLobbyMale2; // 0x98
	public ResourceID TransformVFXIngameMale2; // 0x9C
	public ResourceID TransformVFXLobbyMale3; // 0xA0
	public ResourceID TransformVFXIngameMale3; // 0xA4
	public ResourceID TransformVFXLobbyMale4; // 0xA8
	public ResourceID TransformVFXIngameMale4; // 0xAC
	public ResourceID TransformTriggerEffectLobbyMale; // 0xB0
	public ResourceID TransformVFXLobbyFeMale2; // 0xB4
	public ResourceID TransformVFXIngameFemale2; // 0xB8
	public ResourceID TransformVFXLobbyFemale3; // 0xBC
	public ResourceID TransformVFXIngameFemale3; // 0xC0
	public ResourceID TransformVFXLobbyFemale4; // 0xC4
	public ResourceID TransformVFXIngameFemale4; // 0xC8
	public ResourceID TransformTriggerEffectLobbyFemale; // 0xCC
	public ResourceID TransformModelIdle; // 0xD0
	public ResourceID TransformModelIdle2; // 0xD4
	public uint NewMatType; // 0xD8
	public ResourceID InGameSoundEffect1; // 0xDC
	public ResourceID InGameSoundEffect2; // 0xE0
	public ResourceID InGameSoundEffect3; // 0xE4
	public ResourceID InGameSoundEffect4; // 0xE8
	public ResourceID InGameSoundEffectBackToIdle; // 0xEC
	public AvatarTransformData AvatarTransformData; // 0xF0
	private TransformData.AfterParseDataContext context; // 0xF8

	// Methods

	// RVA: 0x4633520 Offset: 0x4633520 VA: 0x4633520 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x463357C Offset: 0x463357C VA: 0x463357C Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x4633674 Offset: 0x4633674 VA: 0x4633674 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4634470 Offset: 0x4634470 VA: 0x4634470
	public CollectionPrivilegeTagType GetTransformPrivilegeType() { }

	// RVA: 0x46345BC Offset: 0x46345BC VA: 0x46345BC
	public bool IsMultipleTransform() { }

	// RVA: 0x463461C Offset: 0x463461C VA: 0x463461C
	public bool IsFreeMultipleTransform() { }

	// RVA: 0x4634680 Offset: 0x4634680 VA: 0x4634680
	public bool IsFreeMultipleV2Transform() { }

	// RVA: 0x46346E0 Offset: 0x46346E0 VA: 0x46346E0
	private int GetTransformAnimationSlot(EAvatarModelIngameType source, EAvatarModelIngameType target) { }

	// RVA: 0x46347FC Offset: 0x46347FC VA: 0x46347FC
	private ResourceID GetTransformBeforeAnim(int slot, bool isFemale) { }

	// RVA: 0x4634924 Offset: 0x4634924 VA: 0x4634924
	private ResourceID GetTransformAfterAnim(int slot, bool isFemale) { }

	// RVA: 0x4634A4C Offset: 0x4634A4C VA: 0x4634A4C
	private ResourceID GetTransformSlotSound(int slot) { }

	// RVA: 0x4634AF4 Offset: 0x4634AF4 VA: 0x4634AF4
	private ResourceID GetTransformSlotVFX(int slot, bool isLobby, bool isFemale) { }

	// RVA: 0x4634CE4 Offset: 0x4634CE4 VA: 0x4634CE4
	public ResourceID GetTransformAnimation(EAvatarModelIngameType source, EAvatarModelIngameType target, bool isBefore, bool normalModelIsFemale) { }

	// RVA: 0x4634FC0 Offset: 0x4634FC0 VA: 0x4634FC0
	public ResourceID GetTransformSound(EAvatarModelIngameType source, EAvatarModelIngameType target) { }

	// RVA: 0x4635134 Offset: 0x4635134 VA: 0x4635134
	public ResourceID GetTransformVFX(EAvatarModelIngameType source, EAvatarModelIngameType target, bool isLobby, bool isFemale) { }

	// RVA: 0x46351E0 Offset: 0x46351E0 VA: 0x46351E0
	public ResourceID GetTransformModelIdle(EAvatarModelIngameType modelType) { }

	// RVA: 0x46344DC Offset: 0x46344DC VA: 0x46344DC
	public bool IsSupportMultipleTransform() { }

	// RVA: 0x4635320 Offset: 0x4635320 VA: 0x4635320
	public void .ctor() { }

	// RVA: 0x4635470 Offset: 0x4635470 VA: 0x4635470
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x46354BC Offset: 0x46354BC VA: 0x46354BC
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x46354C4 Offset: 0x46354C4 VA: 0x46354C4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AfterParseDataContext // TypeDefIndex: 11356
{

	// Fields
	public uint AvatarTransformID; // 0x10

	// Methods

	// RVA: 0x4634468 Offset: 0x4634468 VA: 0x4634468
	public void .ctor() { }
}
