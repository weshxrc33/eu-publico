// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedAvatarData : CSVBaseData, IGetId // TypeDefIndex: 11408
{

	// Fields
	public int[] recipeStrInGame; // 0x10
	public int[] recipeStrInLobby; // 0x18
	public int[] recipeFacialStrInGame; // 0x20
	public int[] recipeFacialStrInLobby; // 0x28
	public bool isSpecialCharacter; // 0x30
	public string VideoUrl; // 0x38
	public string SkillVideoUrl; // 0x40
	public ResourceID portrait; // 0x48
	public ResourceID sharePortrait; // 0x4C
	public ResourceID activityPortrait; // 0x50
	public uint[] wardrobeType; // 0x58
	public string sharePortraitName; // 0x60
	public string TagDescKey; // 0x68
	public UIModelAvatarBase.EAvatarType AvatarType; // 0x70
	public string KeyartUrl; // 0x78
	public string name; // 0x80
	public string ActivityPortrait; // 0x88
	public string introduction; // 0x90
	public string portraitName; // 0x98
	public Color defaultSkinColor; // 0xA0
	public uint bundleID; // 0xB0
	public uint iID; // 0xB4
	public uint TagPower; // 0xB8
	public int hairType; // 0xBC
	public int sortID; // 0xC0
	public ResourceID resIcon; // 0xC4
	public ResourceID inGameSpecialAnim; // 0xC8
	public uint avatarSkillSlotID; // 0xCC
	public ResourceID DecorPropIDRoot; // 0xD0
	public ResourceID DecorPropIDRight; // 0xD4
	public ResourceID DecorPropIDLeft; // 0xD8
	public ResourceID FaceAnchorConfig; // 0xDC
	public ResourceID resWalkAnimation; // 0xE0
	public int animationInterval; // 0xE4
	public uint Tag; // 0xE8
	public uint luxuryBundleID; // 0xEC
	public ResourceID AlignmentIcon; // 0xF0
	public ResourceID VFXShowPose; // 0xF4
	public int gender; // 0xF8
	public ResourceID standIdleAnimation; // 0xFC
	public ResourceID showPoseAnimation; // 0x100
	public uint pvePrimaryWeapon; // 0x104
	public ResourceID resAvatar; // 0x108
	public bool IsStoryShow; // 0x10C
	public bool NotInCDN; // 0x10D
	public bool EnableEyesLookAt; // 0x10E
	public bool canChangeSkinColor; // 0x10F
	public bool isDefault; // 0x110
	public bool IsActiveSkill; // 0x111
	public bool HeadAdditiveSwitch; // 0x112
	public bool IsSkillDetail; // 0x113
	public bool isSelected; // 0x114

	// Methods

	// RVA: 0x475C950 Offset: 0x475C950 VA: 0x475C950
	public bool IsFemale() { }

	// RVA: 0x475C9B0 Offset: 0x475C9B0 VA: 0x475C9B0 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x475CC18 Offset: 0x475CC18 VA: 0x475CC18 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x475CF0C Offset: 0x475CF0C VA: 0x475CF0C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475DDF8 Offset: 0x475DDF8 VA: 0x475DDF8
	private Color GetColor(uint[] skinColor) { }

	// RVA: 0x475DEAC Offset: 0x475DEAC VA: 0x475DEAC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475DF08 Offset: 0x475DF08 VA: 0x475DF08 Slot: 14
	public uint GetId() { }

	// RVA: 0x475DF60 Offset: 0x475DF60 VA: 0x475DF60 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x475DFB8 Offset: 0x475DFB8 VA: 0x475DFB8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x475E010 Offset: 0x475E010 VA: 0x475E010 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x475E6AC Offset: 0x475E6AC VA: 0x475E6AC
	public void .ctor() { }

	// RVA: 0x475E734 Offset: 0x475E734 VA: 0x475E734
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x475E73C Offset: 0x475E73C VA: 0x475E73C
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x475E744 Offset: 0x475E744 VA: 0x475E744
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x475E74C Offset: 0x475E74C VA: 0x475E74C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475E798 Offset: 0x475E798 VA: 0x475E798
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x475E7A0 Offset: 0x475E7A0 VA: 0x475E7A0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x475E7A8 Offset: 0x475E7A8 VA: 0x475E7A8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
