// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileManager : SingletonModule<ProfileManager>, IUIModelDataChangeObserver // TypeDefIndex: 24489
{

	// Fields
	private Dictionary<ulong, BaseProfileInfo> m_ProfileInfoDic; // 0x18
	private Dictionary<ulong, uint> m_ProfileInfoSourceTypeFlagDic; // 0x20
	private UIModelFriends m_FriendModel; // 0x28
	private UIModelClan m_ClanModel; // 0x30
	private UIModelGroup m_GroupModel; // 0x38
	private UIModelCustomRoom m_CustomRoomModel; // 0x40

	// Methods

	// RVA: 0x4404EA8 Offset: 0x4404EA8 VA: 0x4404EA8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4404F88 Offset: 0x4404F88 VA: 0x4404F88 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x440513C Offset: 0x440513C VA: 0x440513C
	public BaseProfileInfo GetUserProfileInfo(ulong id) { }

	[IDTag(1)]
	// RVA: 0x440521C Offset: 0x440521C VA: 0x440521C
	public void AddUserProfileInfo(List<ClanMember> m_ClanMembers, uint profileInfoSourceTypeFlag = 0) { }

	[IDTag(0)]
	// RVA: 0x4405348 Offset: 0x4405348 VA: 0x4405348
	public void AddUserProfileInfo(ulong id, BaseProfileInfo profileinfo, uint profileInfoSourceTypeFlag = 0) { }

	// RVA: 0x44054C0 Offset: 0x44054C0 VA: 0x44054C0
	public void CleanMessageProfileInfoFromList(IEnumerable<ulong> senderIDs) { }

	// RVA: 0x44058BC Offset: 0x44058BC VA: 0x44058BC
	public void SceneChange(Type sceneType) { }

	// RVA: 0x4405920 Offset: 0x4405920 VA: 0x4405920 Slot: 12
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4406D60 Offset: 0x4406D60 VA: 0x4406D60 Slot: 13
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4406E7C Offset: 0x4406E7C VA: 0x4406E7C
	public void .ctor() { }
}
