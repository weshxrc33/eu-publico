// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarProfile : IComparable<AvatarProfile> // TypeDefIndex: 24679
{

	// Fields
	public const int MAXSKILLCOUNT = 4;
	public uint AvatarID; // 0x10
	public int SortID; // 0x14
	public bool IsSelected; // 0x18
	public bool hasOwnAvatar; // 0x19
	public bool hasOwnAvatarItem; // 0x1A
	public AvatarSkill CurSkill; // 0x20
	private int unLockedSkillCount; // 0x28
	public bool IsAwakenSelect; // 0x2C
	public uint ExpireTime; // 0x30
	public bool IsMarkedAvatar; // 0x34
	private List<AvatarProfileDataOverrided> m_AvatarConfigDataList; // 0x38
	public readonly Dictionary<int, uint> EquippedSkills; // 0x40
	private readonly Dictionary<int, bool> m_EquippedSkillIsShared; // 0x48
	private List<AvatarSuit> m_SuitList; // 0x50

	// Properties
	public uint CurDebrisCount { get; }
	public bool HasOwnPermanentAvatar { get; }
	public int UnLockedSkillCount { get; set; }
	public CSSharedAvatarData BasicInfo { get; }
	public AvatarProfileDataOverrided CurProfileData { get; }
	public AvatarProfileDataOverrided NextProfileData { get; }
	public List<AvatarProfileDataOverrided> AvatarConfigDataList { get; }
	public List<AvatarSuit> SuitList { get; }

	// Methods

	// RVA: 0x44A55E0 Offset: 0x44A55E0 VA: 0x44A55E0
	public uint get_CurDebrisCount() { }

	// RVA: 0x44A5838 Offset: 0x44A5838 VA: 0x44A5838
	public bool get_HasOwnPermanentAvatar() { }

	// RVA: 0x44A58BC Offset: 0x44A58BC VA: 0x44A58BC
	public int get_UnLockedSkillCount() { }

	// RVA: 0x44A5914 Offset: 0x44A5914 VA: 0x44A5914
	public void set_UnLockedSkillCount(int value) { }

	// RVA: 0x44A597C Offset: 0x44A597C VA: 0x44A597C
	public CSSharedAvatarData get_BasicInfo() { }

	// RVA: 0x44A5788 Offset: 0x44A5788 VA: 0x44A5788
	public AvatarProfileDataOverrided get_CurProfileData() { }

	// RVA: 0x44A56D8 Offset: 0x44A56D8 VA: 0x44A56D8
	public AvatarProfileDataOverrided get_NextProfileData() { }

	// RVA: 0x44A5A34 Offset: 0x44A5A34 VA: 0x44A5A34
	public List<AvatarProfileDataOverrided> get_AvatarConfigDataList() { }

	// RVA: 0x44A5C7C Offset: 0x44A5C7C VA: 0x44A5C7C
	public uint GetSkillBySlot(int slotID) { }

	// RVA: 0x44A5F68 Offset: 0x44A5F68 VA: 0x44A5F68
	public uint GetOriAvatarSkillId() { }

	// RVA: 0x44A5FD4 Offset: 0x44A5FD4 VA: 0x44A5FD4
	public AvatarSkillData GetOriAvatarSkillData() { }

	// RVA: 0x44A61A4 Offset: 0x44A61A4 VA: 0x44A61A4
	public bool SlotSkillIsShared(int slotId) { }

	// RVA: 0x44A6260 Offset: 0x44A6260 VA: 0x44A6260
	public void SetSkillBySlot(int slotID, uint skillID, bool isSharedSkill) { }

	// RVA: 0x44A63A8 Offset: 0x44A63A8 VA: 0x44A63A8
	public void ClearEquippedSkills() { }

	// RVA: 0x44A6454 Offset: 0x44A6454 VA: 0x44A6454
	public List<AvatarSuit> get_SuitList() { }

	// RVA: 0x44A6840 Offset: 0x44A6840 VA: 0x44A6840
	public void UpdateSuitOwnStatus(uint suitID, bool hasOwnComplete) { }

	// RVA: 0x44A6970 Offset: 0x44A6970 VA: 0x44A6970 Slot: 4
	public int CompareTo(AvatarProfile other) { }

	// RVA: 0x44A6A48 Offset: 0x44A6A48 VA: 0x44A6A48
	public void .ctor() { }
}
