// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarWardrobeData : CSVBaseData, IComparable<AvatarWardrobeData>, IGetId // TypeDefIndex: 11266
{

	// Fields
	public int recipeHashInLobby; // 0x10
	public int recipeHashInGame; // 0x14
	public int recipeHashInLobby_F; // 0x18
	public int recipeHashInGame_F; // 0x1C
	public ushort ClothesExt_EffectIndex; // 0x20
	public ushort ClothesExtIndex; // 0x22
	public const byte HeadAdditiveSlotId = 14;
	public bool HasSpecialData; // 0x24
	public static Dictionary<uint, List<ClothesSpecialData>> avatarSpetialRecipes; // 0x0
	public uint avatarID; // 0x28
	public uint setID; // 0x2C
	public uint iID; // 0x30
	public byte wardrobeType; // 0x34
	public bool BackpackSwitch; // 0x35

	// Properties
	public ResourceID EffectID_3P_M { get; }
	public ResourceID EffectID_3P_F { get; }
	public ResourceID EffectID_M { get; }
	public ResourceID EffectID_F { get; }
	public ResourceID idleAnimResID_M { get; }
	public bool isSpecialIdle { get; }
	public ResourceID showPoseEffectResID { get; }
	public ResourceID DecorPropIDRight { get; }
	public ResourceID FootHaloResId { get; }
	public ResourceID DecorPropIDRoot { get; }
	public ResourceID DecorPropIDLeft { get; }
	public ResourceID idleAnimResID_F { get; }
	public ResourceID showPoseAnimResID_M { get; }
	public ResourceID showPoseAnimResID_F { get; }
	public bool EffectForceShow { get; }
	public byte NewMatType { get; }
	public byte TeamID { get; }
	public ResourceID VFXPoseAnimIDMale { get; }
	public uint IfSpecialBackground { get; }
	public int ConditionRecipeType { get; }
	public ResourceID VFXPoseAnimIDFemale { get; }
	public bool isDefault { get; }
	public bool InvalidRes { get; }
	public bool IsFaceMask { get; }
	public bool Asynchronousloading { get; }
	public bool FrameAnim { get; }
	public bool VFXMandatoryDisplay { get; }
	public bool IsHeadAdditiveSlot { get; }

	// Methods

	// RVA: 0x43F0EB8 Offset: 0x43F0EB8 VA: 0x43F0EB8
	public ResourceID get_EffectID_3P_M() { }

	// RVA: 0x43F1118 Offset: 0x43F1118 VA: 0x43F1118
	public ResourceID get_EffectID_3P_F() { }

	// RVA: 0x43F107C Offset: 0x43F107C VA: 0x43F107C
	public ResourceID get_EffectID_M() { }

	// RVA: 0x43F1240 Offset: 0x43F1240 VA: 0x43F1240
	public ResourceID get_EffectID_F() { }

	// RVA: 0x43F12DC Offset: 0x43F12DC VA: 0x43F12DC
	public ResourceID get_idleAnimResID_M() { }

	// RVA: 0x43F1378 Offset: 0x43F1378 VA: 0x43F1378
	public bool get_isSpecialIdle() { }

	// RVA: 0x43F1414 Offset: 0x43F1414 VA: 0x43F1414
	public ResourceID get_showPoseEffectResID() { }

	// RVA: 0x43F14B0 Offset: 0x43F14B0 VA: 0x43F14B0
	public ResourceID get_DecorPropIDRight() { }

	// RVA: 0x43F154C Offset: 0x43F154C VA: 0x43F154C
	public ResourceID get_FootHaloResId() { }

	// RVA: 0x43F15E8 Offset: 0x43F15E8 VA: 0x43F15E8
	public ResourceID get_DecorPropIDRoot() { }

	// RVA: 0x43F1684 Offset: 0x43F1684 VA: 0x43F1684
	public ResourceID get_DecorPropIDLeft() { }

	// RVA: 0x43F1720 Offset: 0x43F1720 VA: 0x43F1720
	public ResourceID get_idleAnimResID_F() { }

	// RVA: 0x43F17BC Offset: 0x43F17BC VA: 0x43F17BC
	public ResourceID get_showPoseAnimResID_M() { }

	// RVA: 0x43F1858 Offset: 0x43F1858 VA: 0x43F1858
	public ResourceID get_showPoseAnimResID_F() { }

	// RVA: 0x43F18F4 Offset: 0x43F18F4 VA: 0x43F18F4
	public bool get_EffectForceShow() { }

	// RVA: 0x43F1990 Offset: 0x43F1990 VA: 0x43F1990
	public byte get_NewMatType() { }

	// RVA: 0x43F1A2C Offset: 0x43F1A2C VA: 0x43F1A2C
	public byte get_TeamID() { }

	// RVA: 0x43F1AC8 Offset: 0x43F1AC8 VA: 0x43F1AC8
	public ResourceID get_VFXPoseAnimIDMale() { }

	// RVA: 0x43F1B64 Offset: 0x43F1B64 VA: 0x43F1B64
	public uint get_IfSpecialBackground() { }

	// RVA: 0x43F1C00 Offset: 0x43F1C00 VA: 0x43F1C00
	public int get_ConditionRecipeType() { }

	// RVA: 0x43F1C9C Offset: 0x43F1C9C VA: 0x43F1C9C
	public ResourceID get_VFXPoseAnimIDFemale() { }

	// RVA: 0x43F1D38 Offset: 0x43F1D38 VA: 0x43F1D38
	public bool get_isDefault() { }

	// RVA: 0x43F0FE0 Offset: 0x43F0FE0 VA: 0x43F0FE0
	public bool get_InvalidRes() { }

	// RVA: 0x43F1DD4 Offset: 0x43F1DD4 VA: 0x43F1DD4
	public bool get_IsFaceMask() { }

	// RVA: 0x43F1E70 Offset: 0x43F1E70 VA: 0x43F1E70
	public bool get_Asynchronousloading() { }

	// RVA: 0x43F1F0C Offset: 0x43F1F0C VA: 0x43F1F0C
	public bool get_FrameAnim() { }

	// RVA: 0x43F1FA8 Offset: 0x43F1FA8 VA: 0x43F1FA8
	public bool get_VFXMandatoryDisplay() { }

	// RVA: 0x43F2044 Offset: 0x43F2044 VA: 0x43F2044 Slot: 15
	public uint GetId() { }

	// RVA: 0x43F209C Offset: 0x43F209C VA: 0x43F209C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F20F8 Offset: 0x43F20F8 VA: 0x43F20F8
	public static void ClearAvatarSpecialData() { }

	// RVA: 0x43F21C4 Offset: 0x43F21C4 VA: 0x43F21C4
	public void AddAvatarSpecialData(ClothesSpecialData c) { }

	// RVA: 0x43F23B8 Offset: 0x43F23B8 VA: 0x43F23B8
	private ClothesSpecialData GetAvatarData(uint avatarID) { }

	// RVA: 0x43F2600 Offset: 0x43F2600 VA: 0x43F2600
	public bool get_IsHeadAdditiveSlot() { }

	// RVA: 0x43F2660 Offset: 0x43F2660 VA: 0x43F2660
	public bool HasLobbyRecipeForAvatar(uint avatarID, bool female) { }

	// RVA: 0x43F2748 Offset: 0x43F2748 VA: 0x43F2748
	public int GetLobbyRecipeForAvatar(uint avatarID, bool female) { }

	// RVA: 0x43F290C Offset: 0x43F290C VA: 0x43F290C
	public int GetGameRecipeForAvatar(uint avatarID, bool female) { }

	// RVA: 0x43F298C Offset: 0x43F298C VA: 0x43F298C
	public uint GetMappedItemID(uint avatarID) { }

	// RVA: 0x43F27C8 Offset: 0x43F27C8 VA: 0x43F27C8
	private int GetRecipeForAvatar(bool lobby, uint avatarID, bool female) { }

	// RVA: 0x43F29FC Offset: 0x43F29FC VA: 0x43F29FC
	private int GetRecipeForAvatarRaw(bool lobby, uint avatarID, bool female) { }

	// RVA: 0x43F2AC0 Offset: 0x43F2AC0 VA: 0x43F2AC0
	public int GetArbitraryLobbyRecipe() { }

	// RVA: 0x43F2CB8 Offset: 0x43F2CB8 VA: 0x43F2CB8 Slot: 14
	public int CompareTo(AvatarWardrobeData other) { }

	// RVA: 0x43F2E10 Offset: 0x43F2E10 VA: 0x43F2E10
	public ResourceID GetEffectResID(bool is1P, bool isFemale) { }

	// RVA: 0x43F2EC0 Offset: 0x43F2EC0 VA: 0x43F2EC0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43F3068 Offset: 0x43F3068 VA: 0x43F3068
	public void .ctor() { }

	// RVA: 0x43F30F0 Offset: 0x43F30F0 VA: 0x43F30F0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F313C Offset: 0x43F313C VA: 0x43F313C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
