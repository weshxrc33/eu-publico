// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2TeamInfoItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17590
{

	// Fields
	public static readonly uint QUICKCHAT_AVATAR; // 0x0
	public static readonly uint QUICKCHAT_PET; // 0x4
	public static readonly uint QUICKCHAT_LOADOUT; // 0x8
	public static readonly uint QUICKCHAT_MAPLACK; // 0xC
	public const string EMPTY_SELF = "T_40_R_NOSKILL_PLAYER";
	public const string EMPTY_OTHER = "T_40_R_NOSKILL_REMINDS";
	public const string EMPTY_KEY_AVATAR = "T_40_MF_FB_OPTION4";
	public const string EMPTY_KEY_PET = "T_38_R_TACTICS_PET_SKILL";
	public const string EMPTY_KEY_LOADOUT = "T_16_Z_ROOM_LOADOUT";
	protected UILobbyV2TeamInfoItemView m_View; // 0xB0
	private GroupMemberInfo m_Memeber; // 0xB8
	protected const int SkillCount = 5;
	protected const int PetSkill = 4;
	protected UILobbyV2SkillInfoController[] m_Skills; // 0xC0
	private List<UILobbyV2TeamInfoIconController> m_IconList; // 0xC8
	private List<uint> m_IconTypeList; // 0xD0
	protected UIModelGroup m_ModelGroup; // 0xD8
	protected List<AvatarSkillData> m_TempSkill; // 0xE0
	protected SkillComp m_Comp; // 0xE8
	protected uint m_LoadoutId; // 0xF0
	protected uint m_LoadoutV2Id; // 0xF4
	protected bool m_IsSelf; // 0xF8
	private Color m_LimitedRed; // 0xFC
	private StringBuilder m_LoadoutTips; // 0x110

	// Methods

	// RVA: 0x2369878 Offset: 0x2369878 VA: 0x2369878
	public static ResourceID GetResourceID() { }

	// RVA: 0x2369924 Offset: 0x2369924 VA: 0x2369924 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2369BE0 Offset: 0x2369BE0 VA: 0x2369BE0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2369F30 Offset: 0x2369F30 VA: 0x2369F30
	public void SetViewData(GroupMemberInfo member) { }

	// RVA: 0x236B1BC Offset: 0x236B1BC VA: 0x236B1BC
	private void RefreshMemberName() { }

	// RVA: 0x236B7F0 Offset: 0x236B7F0 VA: 0x236B7F0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x236B87C Offset: 0x236B87C VA: 0x236B87C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x236B2B4 Offset: 0x236B2B4 VA: 0x236B2B4
	private void AssembleIconGrid(List<uint> iconList) { }

	// RVA: 0x236B9AC Offset: 0x236B9AC VA: 0x236B9AC Slot: 58
	public virtual bool CanShowEmptySlotQuickChat() { }

	// RVA: 0x236BA0C Offset: 0x236BA0C VA: 0x236BA0C
	private void OnLoadoutDetailClick() { }

	// RVA: 0x236C41C Offset: 0x236C41C VA: 0x236C41C
	public void .ctor() { }

	// RVA: 0x236C5C0 Offset: 0x236C5C0 VA: 0x236C5C0
	private static void .cctor() { }

	// RVA: 0x236C614 Offset: 0x236C614 VA: 0x236C614
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x236C61C Offset: 0x236C61C VA: 0x236C61C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17589
{

	// Fields
	public static readonly UILobbyV2TeamInfoItemController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__31_0; // 0x8

	// Methods

	// RVA: 0x236C624 Offset: 0x236C624 VA: 0x236C624
	private static void .cctor() { }

	// RVA: 0x236C688 Offset: 0x236C688 VA: 0x236C688
	public void .ctor() { }

	// RVA: 0x236C690 Offset: 0x236C690 VA: 0x236C690
	internal bool <AssembleIconGrid>b__31_0(uint x) { }
}
