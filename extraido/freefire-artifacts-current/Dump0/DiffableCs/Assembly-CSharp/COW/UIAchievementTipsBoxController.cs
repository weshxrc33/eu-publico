// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAchievementTipsBoxController : UIBaseController // TypeDefIndex: 14738
{

	// Fields
	private UIAchievementTipsBoxView m_View; // 0xB0
	private UIModelAchievement m_ModelAchievement; // 0xB8
	private float m_CurrentExpireTime; // 0xC0
	private bool m_HasExpired; // 0xC4
	private uint m_AchievementID; // 0xC8
	private List<uint> m_CompletedAndUnpopedEntryIDList; // 0xD0
	private Queue<AchievementInfo> m_AchievementInfosQueue; // 0xD8
	private float m_AnimTime; // 0xE0
	private float m_RankAnimTime; // 0xE4
	private int m_PopupNum; // 0xE8
	private bool m_IsBlockTipBoxUpdate; // 0xEC
	private UIAchievementTipsBoxController.ETipsBoxType m_BoxType; // 0xF0
	private bool m_AchievementTipsHasDone; // 0xF4
	private bool m_HasData; // 0xF5
	private UIBaseProfileInfoController m_FriendInfoCtrl; // 0xF8
	private List<Type> m_PopupWindowType; // 0x100
	private List<Type> m_NavigationType; // 0x108
	private GameObject m_GlowEffect; // 0x110
	private uint m_UIFXType; // 0x118

	// Methods

	// RVA: 0x16FD6A4 Offset: 0x16FD6A4 VA: 0x16FD6A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x16FD748 Offset: 0x16FD748 VA: 0x16FD748 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16FDA74 Offset: 0x16FDA74 VA: 0x16FDA74
	public void AddInfoToQueue(UIAchievementTipsBoxController.ETipsBoxType type, int preRank = 0, int curRank = 0, JAOINJHFCPM matchMode = 0) { }

	// RVA: 0x16FDBCC Offset: 0x16FDBCC VA: 0x16FDBCC
	private int CompareFriendListCsRankInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x16FDC64 Offset: 0x16FDC64 VA: 0x16FDC64
	private int CompareFriendListRankInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x16FDCFC Offset: 0x16FDCFC VA: 0x16FDCFC
	public void SetRankInfo(int preRank, int curRank, JAOINJHFCPM matchMode) { }

	// RVA: 0x16FE550 Offset: 0x16FE550 VA: 0x16FE550
	private bool CheckShowAchievement() { }

	// RVA: 0x16FE5B0 Offset: 0x16FE5B0 VA: 0x16FE5B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16FE6E8 Offset: 0x16FE6E8 VA: 0x16FE6E8
	private void CheckClose() { }

	// RVA: 0x16FE88C Offset: 0x16FE88C VA: 0x16FE88C
	private void Update() { }

	// RVA: 0x16FE9D4 Offset: 0x16FE9D4 VA: 0x16FE9D4
	private void InitInfoByTipsType(AchievementInfo info) { }

	// RVA: 0x16FEAD0 Offset: 0x16FEAD0 VA: 0x16FEAD0
	private void UpdateAchievement() { }

	// RVA: 0x16FEB38 Offset: 0x16FEB38 VA: 0x16FEB38
	private void CheckCanPopup() { }

	// RVA: 0x16FEF50 Offset: 0x16FEF50 VA: 0x16FEF50
	public void CheckAchievementList() { }

	// RVA: 0x16FF214 Offset: 0x16FF214 VA: 0x16FF214
	public void SetUIData(AchievementEntryDesc desc, ulong time) { }

	// RVA: 0x16FE810 Offset: 0x16FE810 VA: 0x16FE810
	public void OnTipsBoxClose() { }

	// RVA: 0x16FFBB4 Offset: 0x16FFBB4 VA: 0x16FFBB4
	private void GotoAchievementMainPage() { }

	// RVA: 0x16FF7FC Offset: 0x16FF7FC VA: 0x16FF7FC
	private void SetAchievementUIFX(AchievementEntryDesc desc) { }

	// RVA: 0x1700014 Offset: 0x1700014 VA: 0x1700014
	public void .ctor() { }

	// RVA: 0x17003A4 Offset: 0x17003A4 VA: 0x17003A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17003AC Offset: 0x17003AC VA: 0x17003AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETipsBoxType // TypeDefIndex: 14737
{

	// Fields
	public int value__; // 0x0
	public const UIAchievementTipsBoxController.ETipsBoxType None = 0;
	public const UIAchievementTipsBoxController.ETipsBoxType Achievement = 1;
	public const UIAchievementTipsBoxController.ETipsBoxType RankUp = 2;
}
