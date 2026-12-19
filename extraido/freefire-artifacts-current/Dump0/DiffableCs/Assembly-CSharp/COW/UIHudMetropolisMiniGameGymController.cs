// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMiniGameGymController : UIBaseController // TypeDefIndex: 17972
{

	// Fields
	private UIHudMetropolisMiniGameGymView m_View; // 0xB0
	private uint m_AreaID; // 0xB8
	private uint m_GameID; // 0xBC
	private uint m_Index; // 0xC0
	private UIHudMetropolisMiniGameGymController.EGymSelect m_Select; // 0xC4
	private HMGPJFPFGNN m_SelectPlayerID; // 0xC8
	private Player m_LeftPlayer; // 0xE0
	private Player m_RightPlayer; // 0xE8
	private ResourceID DefaultWeaponIcon; // 0xF0
	private List<int> m_GuessingList; // 0xF8
	private List<int> m_RewardList; // 0x100
	private int m_WinReward; // 0x108
	private bool m_HasInitFromConfig; // 0x10C
	private UITimeLabelHelper m_TimeHelper; // 0x110
	private UITimeLabelHelper m_SimpleTimeHelper; // 0x118
	private string WIN_REWARD_TXT; // 0x120
	private UIModelMetropolis m_ModelMetropolis; // 0x128
	private bool m_IsSignUp; // 0x130

	// Methods

	// RVA: 0x2530DB4 Offset: 0x2530DB4 VA: 0x2530DB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2530E60 Offset: 0x2530E60 VA: 0x2530E60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2531860 Offset: 0x2531860 VA: 0x2531860
	public void Update() { }

	// RVA: 0x25318D8 Offset: 0x25318D8 VA: 0x25318D8
	public void UpdateMiniGameInfo(uint areaID, uint gameID, UDPClientMessageBase msgInfo) { }

	// RVA: 0x2533824 Offset: 0x2533824 VA: 0x2533824
	private void updatePlayerInfo() { }

	// RVA: 0x253440C Offset: 0x253440C VA: 0x253440C
	private void OnClickGuessReward1Btn() { }

	// RVA: 0x25348B0 Offset: 0x25348B0 VA: 0x25348B0
	private void OnClickGuessReward2Btn() { }

	// RVA: 0x2534914 Offset: 0x2534914 VA: 0x2534914
	private void OnClickRightReward3Btn() { }

	// RVA: 0x2534978 Offset: 0x2534978 VA: 0x2534978
	private void OnClickLeftSelectBtn() { }

	// RVA: 0x2534AD8 Offset: 0x2534AD8 VA: 0x2534AD8
	private void OnClickRightSelectBtn() { }

	// RVA: 0x2534C38 Offset: 0x2534C38 VA: 0x2534C38
	private void OnClickCloseGuessBtn() { }

	// RVA: 0x2533C40 Offset: 0x2533C40 VA: 0x2533C40
	private void RefreshGuessContent() { }

	// RVA: 0x2534470 Offset: 0x2534470 VA: 0x2534470
	private void HandleDoGuessing(uint guessIndex) { }

	// RVA: 0x2531458 Offset: 0x2531458 VA: 0x2531458
	private void HideAllElement() { }

	// RVA: 0x2533370 Offset: 0x2533370 VA: 0x2533370
	private void InitFromConfig(uint gameID) { }

	// RVA: 0x2534D40 Offset: 0x2534D40 VA: 0x2534D40
	public void HandlePlayerHPChange(HMGPJFPFGNN id, int oldHP, int curHP, int maxHP) { }

	// RVA: 0x25340BC Offset: 0x25340BC VA: 0x25340BC
	private void OnUpdateLeftPlayerHP(int oldHP, int curHP, int maxHP) { }

	// RVA: 0x2534264 Offset: 0x2534264 VA: 0x2534264
	private void OnUpdateRightPlayerHP(int oldHP, int curHP, int maxHP) { }

	// RVA: 0x2534FA4 Offset: 0x2534FA4 VA: 0x2534FA4
	public void .ctor() { }

	// RVA: 0x2535120 Offset: 0x2535120 VA: 0x2535120
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGymSelect // TypeDefIndex: 17971
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisMiniGameGymController.EGymSelect None = 0;
	public const UIHudMetropolisMiniGameGymController.EGymSelect Left = 1;
	public const UIHudMetropolisMiniGameGymController.EGymSelect Right = 2;
}
