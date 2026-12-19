// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelPet : UIBaseModel // TypeDefIndex: 26773
{

	// Fields
	public const uint PropID_UpdatePetExp = 2;
	public const uint PropID_UpdatePetCarry = 4;
	public const uint PropID_UpdatePetInfo = 8;
	public const uint PropID_RenameSuccess = 16;
	public const uint PropID_RenameError = 32;
	public const uint PropID_UpdatePetFeed = 64;
	public const uint PropID_PetInfoLevelUp = 128;
	public const uint PropID_PetActionListGet = 256;
	public const uint PropID_PetSkinListGet = 512;
	public const uint PropID_PetSkinSelected = 1024;
	public const uint PropID_PetSkillListGet = 2048;
	public const uint PropID_PetNewTagChange = 4096;
	public const uint PropID_PetSkillSelected = 8192;
	public const uint PropID_UpdatePetCarryFailed = 16384;
	public const uint PropID_PetSkillSelectedFailed = 32768;
	public const uint PropID_UpdatePetInfoFailed = 65536;
	public const uint PropID_UpdatePetMark = 131072;
	public const uint PropID_LimitPetExpire = 262144;
	private const uint PETS_LIMIT_CARD = 281155269;
	[CompilerGenerated]
	private bool <PetNewFlagUpdate>k__BackingField; // 0x1C
	private PetInfo m_CarryPetInfo; // 0x20
	private PetLevelUpNtf last_exp_data; // 0x28
	private PetInfo m_CurrentSelectedPetInfo; // 0x30
	private uint m_CurrentSelectedPetSkinID; // 0x38
	private Dictionary<int, PetSkillInfoData> m_PetSourceSkill; // 0x40
	private Dictionary<int, PetSkillInfoData> m_PetSourcePet; // 0x48
	private bool isShowPetPanel; // 0x50
	[CompilerGenerated]
	private List<PetInfo> <OwnPetList>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<PetInfo> <AllPetList>k__BackingField; // 0x60
	private List<uint> m_newTagList; // 0x68
	[CompilerGenerated]
	private List<PetActionInfo> <OwnActionList>k__BackingField; // 0x70
	[CompilerGenerated]
	private List<PetSkinInfo> <OwnSkinList>k__BackingField; // 0x78
	[CompilerGenerated]
	private List<PetSkillInfo> <OwnSkillList>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <HasExpirePet>k__BackingField; // 0x88

	// Properties
	public bool PetNewFlagUpdate { get; set; }
	public List<PetInfo> OwnPetList { get; set; }
	public List<PetInfo> AllPetList { get; set; }
	public List<PetActionInfo> OwnActionList { get; set; }
	public List<PetSkinInfo> OwnSkinList { get; set; }
	public List<PetSkillInfo> OwnSkillList { get; set; }
	public bool HasExpirePet { get; set; }

	// Methods

	// RVA: 0x4BCD1FC Offset: 0x4BCD1FC VA: 0x4BCD1FC Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x4BCD25C Offset: 0x4BCD25C VA: 0x4BCD25C
	public bool get_PetNewFlagUpdate() { }

	[CompilerGenerated]
	// RVA: 0x4BCD264 Offset: 0x4BCD264 VA: 0x4BCD264
	public void set_PetNewFlagUpdate(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD26C Offset: 0x4BCD26C VA: 0x4BCD26C
	public List<PetInfo> get_OwnPetList() { }

	[CompilerGenerated]
	// RVA: 0x4BCD274 Offset: 0x4BCD274 VA: 0x4BCD274
	private void set_OwnPetList(List<PetInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD27C Offset: 0x4BCD27C VA: 0x4BCD27C
	public List<PetInfo> get_AllPetList() { }

	[CompilerGenerated]
	// RVA: 0x4BCD284 Offset: 0x4BCD284 VA: 0x4BCD284
	private void set_AllPetList(List<PetInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD28C Offset: 0x4BCD28C VA: 0x4BCD28C
	public List<PetActionInfo> get_OwnActionList() { }

	[CompilerGenerated]
	// RVA: 0x4BCD294 Offset: 0x4BCD294 VA: 0x4BCD294
	private void set_OwnActionList(List<PetActionInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD29C Offset: 0x4BCD29C VA: 0x4BCD29C
	public List<PetSkinInfo> get_OwnSkinList() { }

	[CompilerGenerated]
	// RVA: 0x4BCD2A4 Offset: 0x4BCD2A4 VA: 0x4BCD2A4
	private void set_OwnSkinList(List<PetSkinInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD2AC Offset: 0x4BCD2AC VA: 0x4BCD2AC
	public List<PetSkillInfo> get_OwnSkillList() { }

	[CompilerGenerated]
	// RVA: 0x4BCD2B4 Offset: 0x4BCD2B4 VA: 0x4BCD2B4
	private void set_OwnSkillList(List<PetSkillInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4BCD2BC Offset: 0x4BCD2BC VA: 0x4BCD2BC
	public bool get_HasExpirePet() { }

	[CompilerGenerated]
	// RVA: 0x4BCD2C4 Offset: 0x4BCD2C4 VA: 0x4BCD2C4
	private void set_HasExpirePet(bool value) { }

	// RVA: 0x4BCD2CC Offset: 0x4BCD2CC VA: 0x4BCD2CC Slot: 4
	public override void Init() { }

	// RVA: 0x4BCD4C8 Offset: 0x4BCD4C8 VA: 0x4BCD4C8
	public void UpdatePetCarryInfo(PetInfo data) { }

	// RVA: 0x4BCD784 Offset: 0x4BCD784 VA: 0x4BCD784
	public void UpdatePetInfoList(List<PetInfo> list) { }

	// RVA: 0x4BCDDE8 Offset: 0x4BCDDE8 VA: 0x4BCDDE8
	public void SetShowingPetPanel(bool show_state) { }

	// RVA: 0x4BCDE50 Offset: 0x4BCDE50 VA: 0x4BCDE50
	public bool CheckNeedShowPetLevelUp() { }

	// RVA: 0x4BCDED8 Offset: 0x4BCDED8 VA: 0x4BCDED8
	public void ClearLastExpData() { }

	// RVA: 0x4BCDF40 Offset: 0x4BCDF40 VA: 0x4BCDF40
	public PetLevelUpNtf GetLevelUpData() { }

	// RVA: 0x4BCDF98 Offset: 0x4BCDF98 VA: 0x4BCDF98
	public void SetShowNewTag(uint item_id) { }

	// RVA: 0x4BCE0C8 Offset: 0x4BCE0C8 VA: 0x4BCE0C8
	public bool IsHideShowNewTag(uint item_id) { }

	// RVA: 0x4BCE170 Offset: 0x4BCE170 VA: 0x4BCE170
	public void RemoveNewTag(uint item_id) { }

	// RVA: 0x4BCE254 Offset: 0x4BCE254 VA: 0x4BCE254
	public void UpdatePetSelectedInfo(PetInfo info) { }

	// RVA: 0x4BCE2D4 Offset: 0x4BCE2D4 VA: 0x4BCE2D4
	public void UpdatePetSkinIDSelected(uint skinID) { }

	// RVA: 0x4BCE33C Offset: 0x4BCE33C VA: 0x4BCE33C
	public uint GetSelectedPetSkinID() { }

	// RVA: 0x4BCE39C Offset: 0x4BCE39C VA: 0x4BCE39C
	public PetInfo GetSelectedPetInfo() { }

	// RVA: 0x4BCD918 Offset: 0x4BCD918 VA: 0x4BCD918
	private List<PetInfo> GetAllPetList() { }

	// RVA: 0x4BCE3FC Offset: 0x4BCE3FC VA: 0x4BCE3FC
	public void CheckPetNewFlag() { }

	// RVA: 0x4BCEBC8 Offset: 0x4BCEBC8 VA: 0x4BCEBC8
	public bool CheckPetSkinNewFlag(int id, bool add_tip) { }

	// RVA: 0x4BCF4F8 Offset: 0x4BCF4F8 VA: 0x4BCF4F8
	public bool CheckPetSkillFlag(int id, bool add_tip) { }

	// RVA: 0x4BCF060 Offset: 0x4BCF060 VA: 0x4BCF060
	public bool CheckPetActionFlag(int id, bool add_tip) { }

	// RVA: 0x4BCFAF0 Offset: 0x4BCFAF0 VA: 0x4BCFAF0
	public List<PetInfo> GetPetInfoCanShow() { }

	// RVA: 0x4BCFF0C Offset: 0x4BCFF0C VA: 0x4BCFF0C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BD0030 Offset: 0x4BD0030 VA: 0x4BD0030
	public void GetMyPetInfoData(bool force = false, uint httpOption = 2, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4BD0258 Offset: 0x4BD0258 VA: 0x4BD0258
	public void NotifyPetDataRefresh() { }

	// RVA: 0x4BD0394 Offset: 0x4BD0394 VA: 0x4BD0394
	public void RequsetChangePetLove(uint pet_id, bool mark) { }

	// RVA: 0x4BD05E8 Offset: 0x4BD05E8 VA: 0x4BD05E8
	public void SelectPet(uint pet_id, bool carry_state, bool resetPetSkill = true) { }

	// RVA: 0x4BD07D8 Offset: 0x4BD07D8 VA: 0x4BD07D8
	public void FeedPet(uint pet_id, uint food_id, uint food_count) { }

	// RVA: 0x4BD0B20 Offset: 0x4BD0B20 VA: 0x4BD0B20
	public uint GetPetExpMaxLevel(int pet_id) { }

	// RVA: 0x4BD0C10 Offset: 0x4BD0C10 VA: 0x4BD0C10
	public void OnReceivedFeedData(PetLevelUpNtf data) { }

	// RVA: 0x4BD177C Offset: 0x4BD177C VA: 0x4BD177C
	public void RenamePet(uint pet_id, string name) { }

	// RVA: 0x4BD1AC0 Offset: 0x4BD1AC0 VA: 0x4BD1AC0
	public uint GetFoodItemByPetID(uint pet_id) { }

	// RVA: 0x4BD1DC8 Offset: 0x4BD1DC8 VA: 0x4BD1DC8
	public int GetFoodItemExpByPetID(uint pet_id) { }

	// RVA: 0x4BD20D0 Offset: 0x4BD20D0 VA: 0x4BD20D0
	public uint GetSourcePetIDBySkillID(uint skillId) { }

	// RVA: 0x4BD23B4 Offset: 0x4BD23B4 VA: 0x4BD23B4
	public uint GetSourceSkillIDByPetID(uint petId) { }

	// RVA: 0x4BD2698 Offset: 0x4BD2698 VA: 0x4BD2698
	public uint GetCurrentCarryPetID() { }

	// RVA: 0x4BD2708 Offset: 0x4BD2708 VA: 0x4BD2708
	public uint GetCurrentCarryPetSkinID() { }

	// RVA: 0x4BD2780 Offset: 0x4BD2780 VA: 0x4BD2780
	public PetInfo GetCurrentCarryPetInfo() { }

	// RVA: 0x4BCEA18 Offset: 0x4BCEA18 VA: 0x4BCEA18
	public PetInfo GetPetInfoById(uint m_id) { }

	// RVA: 0x4BD27D8 Offset: 0x4BD27D8 VA: 0x4BD27D8
	public PetInfo GetOwnedPetInfoById(uint id) { }

	// RVA: 0x4BD2988 Offset: 0x4BD2988 VA: 0x4BD2988
	public PetSkillInfo GetOwnedPetSkillInfoBySkillId(uint id) { }

	// RVA: 0x4BD2B38 Offset: 0x4BD2B38 VA: 0x4BD2B38
	public ResourceID GetPetResourceID(uint pet_id) { }

	// RVA: 0x4BD2C64 Offset: 0x4BD2C64 VA: 0x4BD2C64
	public ResourceID GetSkinResourceID(uint skin_id) { }

	// RVA: 0x4BD2D90 Offset: 0x4BD2D90 VA: 0x4BD2D90
	public PetConfigInfo GetNextPetConfigByID(uint pet_id, uint Lv) { }

	// RVA: 0x4BD2E30 Offset: 0x4BD2E30 VA: 0x4BD2E30
	public PetConfigInfo GetCurrentPetConfigByID(uint pet_id, uint Lv) { }

	// RVA: 0x4BCE69C Offset: 0x4BCE69C VA: 0x4BCE69C
	public List<PetData> GetPetConfigList() { }

	// RVA: 0x4BD2ED0 Offset: 0x4BD2ED0 VA: 0x4BD2ED0
	public PetData GetPetDataByID(uint pet_id) { }

	// RVA: 0x4BD2FB8 Offset: 0x4BD2FB8 VA: 0x4BD2FB8
	public List<PetActionData> GetUnlockPetAnims(uint petid) { }

	// RVA: 0x4BD3358 Offset: 0x4BD3358 VA: 0x4BD3358
	public string GetDefaultNameByID(uint pet_id) { }

	// RVA: 0x4BD3498 Offset: 0x4BD3498 VA: 0x4BD3498
	public void SelectPetSkin(uint skin_id, uint pet_id, bool notifyCommonReward = false) { }

	// RVA: 0x4BD3AA0 Offset: 0x4BD3AA0 VA: 0x4BD3AA0
	public void SelectPetSkill(uint pet_id, uint pet_skill_id) { }

	// RVA: 0x4BD3C3C Offset: 0x4BD3C3C VA: 0x4BD3C3C
	public void UpdateNewItem(Item[] newInventories) { }

	// RVA: 0x4BD40B8 Offset: 0x4BD40B8 VA: 0x4BD40B8
	public List<ResourceID> GetCurrentCarryPetResourceIds() { }

	// RVA: 0x4BD4C40 Offset: 0x4BD4C40 VA: 0x4BD4C40
	public List<ResourceID> GetAllOwnedPetRelativeResource() { }

	// RVA: 0x4BD5C48 Offset: 0x4BD5C48 VA: 0x4BD5C48
	public bool CheckHasPetExpire() { }

	// RVA: 0x4BD5E90 Offset: 0x4BD5E90 VA: 0x4BD5E90
	public Item GetPetLimitCard() { }

	// RVA: 0x4BD6030 Offset: 0x4BD6030 VA: 0x4BD6030
	public void OnLimitPetExpire(List<Item> expireItems) { }

	// RVA: 0x4BD6134 Offset: 0x4BD6134 VA: 0x4BD6134
	public bool IsOwnPet(uint petId) { }

	// RVA: 0x4BD6234 Offset: 0x4BD6234 VA: 0x4BD6234
	public bool IsPermanentPet(uint petId) { }

	// RVA: 0x4BD6358 Offset: 0x4BD6358 VA: 0x4BD6358
	public uint GetOnePermanentPetID() { }

	// RVA: 0x4BD6458 Offset: 0x4BD6458 VA: 0x4BD6458
	public void NotiDataChangedFromExternal(uint propID, object[] param) { }

	// RVA: 0x4BD64E4 Offset: 0x4BD64E4 VA: 0x4BD64E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4BD6570 Offset: 0x4BD6570 VA: 0x4BD6570
	private void <GetMyPetInfoData>b__77_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BD66A0 Offset: 0x4BD66A0 VA: 0x4BD66A0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4BD66A8 Offset: 0x4BD66A8 VA: 0x4BD66A8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26765
{

	// Fields
	public static readonly UIModelPet.<>c <>9; // 0x0
	public static Predicate<PetInfo> <>9__58_0; // 0x8
	public static Predicate<Item> <>9__109_0; // 0x10

	// Methods

	// RVA: 0x4BD66B0 Offset: 0x4BD66B0 VA: 0x4BD66B0
	private static void .cctor() { }

	// RVA: 0x4BD6714 Offset: 0x4BD6714 VA: 0x4BD6714
	public void .ctor() { }

	// RVA: 0x4BD671C Offset: 0x4BD671C VA: 0x4BD671C
	internal bool <UpdatePetInfoList>b__58_0(PetInfo temp) { }

	// RVA: 0x4BD6734 Offset: 0x4BD6734 VA: 0x4BD6734
	internal bool <GetPetLimitCard>b__109_0(Item temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 26766
{

	// Fields
	public UIModelPet <>4__this; // 0x10
	public uint pet_id; // 0x18
	public uint skin_id; // 0x1C
	public bool notifyCommonReward; // 0x20
	public Predicate<PetInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x4BD3A98 Offset: 0x4BD3A98 VA: 0x4BD3A98
	public void .ctor() { }

	// RVA: 0x4BD675C Offset: 0x4BD675C VA: 0x4BD675C
	internal void <SelectPetSkin>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BD6C20 Offset: 0x4BD6C20 VA: 0x4BD6C20
	internal bool <SelectPetSkin>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 26767
{

	// Fields
	public PetSkinData SkinData; // 0x10

	// Methods

	// RVA: 0x4BD40B0 Offset: 0x4BD40B0 VA: 0x4BD40B0
	public void .ctor() { }

	// RVA: 0x4BD6C44 Offset: 0x4BD6C44 VA: 0x4BD6C44
	internal bool <UpdateNewItem>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 26768
{

	// Fields
	public PetData petCfg; // 0x10

	// Methods

	// RVA: 0x4BCE3F4 Offset: 0x4BCE3F4 VA: 0x4BCE3F4
	public void .ctor() { }

	// RVA: 0x4BD6C74 Offset: 0x4BD6C74 VA: 0x4BD6C74
	internal bool <GetAllPetList>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 26769
{

	// Fields
	public UIModelPet <>4__this; // 0x10
	public uint pet_id; // 0x18
	public bool mark; // 0x1C

	// Methods

	// RVA: 0x4BD05E0 Offset: 0x4BD05E0 VA: 0x4BD05E0
	public void .ctor() { }

	// RVA: 0x4BD6CA4 Offset: 0x4BD6CA4 VA: 0x4BD6CA4
	internal void <RequsetChangePetLove>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 26770
{

	// Fields
	public UIModelPet <>4__this; // 0x10
	public uint pet_id; // 0x18
	public Predicate<PetInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x4BD0B18 Offset: 0x4BD0B18 VA: 0x4BD0B18
	public void .ctor() { }

	// RVA: 0x4BD6F7C Offset: 0x4BD6F7C VA: 0x4BD6F7C
	internal void <FeedPet>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BD71D0 Offset: 0x4BD71D0 VA: 0x4BD71D0
	internal bool <FeedPet>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 26771
{

	// Fields
	public PetLevelUpNtf data; // 0x10

	// Methods

	// RVA: 0x4BD1774 Offset: 0x4BD1774 VA: 0x4BD1774
	public void .ctor() { }

	// RVA: 0x4BD71F4 Offset: 0x4BD71F4 VA: 0x4BD71F4
	internal bool <OnReceivedFeedData>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass84_0 // TypeDefIndex: 26772
{

	// Fields
	public UIModelPet <>4__this; // 0x10
	public uint pet_id; // 0x18
	public Predicate<PetInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x4BD1AB8 Offset: 0x4BD1AB8 VA: 0x4BD1AB8
	public void .ctor() { }

	// RVA: 0x4BD7224 Offset: 0x4BD7224 VA: 0x4BD7224
	internal void <RenamePet>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BD75B4 Offset: 0x4BD75B4 VA: 0x4BD75B4
	internal bool <RenamePet>b__1(PetInfo temp) { }
}
