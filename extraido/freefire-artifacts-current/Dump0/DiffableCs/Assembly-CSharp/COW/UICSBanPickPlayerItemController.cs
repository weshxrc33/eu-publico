// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSBanPickPlayerItemController : UIBaseController // TypeDefIndex: 16317
{

	// Fields
	private UICSBanPickPlayerItemView m_View; // 0xB0
	private ECSBPPhase m_BPStatus; // 0xB8
	private ulong m_PlayerID; // 0xC0
	private uint m_SkillID; // 0xC8
	private ulong m_TeamID; // 0xD0
	private bool m_IsSelf; // 0xD8
	private bool m_IsObserver; // 0xD9
	private bool m_IsSameTeam; // 0xDA
	private bool m_IsChoosing; // 0xDB
	private bool m_IsLocked; // 0xDC
	private bool m_IsNextPick; // 0xDD
	private int m_PlayerIndex; // 0xE0
	private bool m_IsPreSelect; // 0xE4
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xE8
	private List<UICSBanPickPassiveSkillItemController> m_PassiveSkillItemList; // 0xF0
	private float m_ChatBubbleTime; // 0xF8
	private float m_ChangeSkillCoolDownTime; // 0xFC
	protected uint m_DelayHideBubbleID; // 0x100
	protected uint m_DelayAnswerExchangeSkillID; // 0x104
	protected uint m_DelayHelpPickAnswerID; // 0x108
	private float m_AnswerExchangeSkillTimeEnd; // 0x10C
	private List<uint> m_PassiveSkillIDList; // 0x110
	private uint m_PetID; // 0x118
	private uint m_LoadoutID; // 0x11C
	private UIModelBanPick m_ModelBanPick; // 0x120
	private RoomPlayerInfo m_OriginalPlayerInfo; // 0x128
	private CSBPContext m_Context; // 0x130
	private ulong m_RequestHelpPickPlayerId; // 0x138
	private ulong m_RequestExchangeSkillPlayerId; // 0x140
	protected uint m_DelayRefreshOrderTimeID; // 0x148
	private List<uint> m_AvailableSkills; // 0x150
	private Color m_OriginalSkillIconColor; // 0x158
	private bool m_PlayedLockVfx; // 0x168
	private static Color m_BlueTeamSelectColor; // 0x0
	private static Color m_SelfSelectColor; // 0x10
	private uint m_RequestBanSkillID; // 0x16C
	private const string ORDER_TIME_NORMAL_ANIMATION = "UIFX_UICSBanPickPlayerItemRightEnemy_loop";
	private const string ORDER_TIME_COUNTDOWN_ANIMATION = "UIFX_UICSBanPickPlayerItemRightEnemy_play";
	private bool m_PlayedOrderTimeAnimation; // 0x170

	// Properties
	public ulong PlayerID { get; }
	public uint SkillID { get; }

	// Methods

	// RVA: 0x1D1F970 Offset: 0x1D1F970 VA: 0x1D1F970
	public ulong get_PlayerID() { }

	// RVA: 0x1D1F9C8 Offset: 0x1D1F9C8 VA: 0x1D1F9C8
	public uint get_SkillID() { }

	// RVA: 0x1D1FA20 Offset: 0x1D1FA20 VA: 0x1D1FA20
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D1FACC Offset: 0x1D1FACC VA: 0x1D1FACC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D20438 Offset: 0x1D20438 VA: 0x1D20438 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D202C8 Offset: 0x1D202C8 VA: 0x1D202C8
	private void ResetBGUI() { }

	// RVA: 0x1D205B4 Offset: 0x1D205B4 VA: 0x1D205B4
	public void ChangeBPStatus(ECSBPPhase status) { }

	// RVA: 0x1D207F0 Offset: 0x1D207F0 VA: 0x1D207F0
	public void SetRoomPlayerInfo(RoomPlayerInfo playerInfo, int playerIndex) { }

	// RVA: 0x1D2078C Offset: 0x1D2078C VA: 0x1D2078C
	public void SetChoosing(bool isChoosing) { }

	// RVA: 0x1D21A28 Offset: 0x1D21A28 VA: 0x1D21A28
	public void SetLocked(bool isLocked) { }

	// RVA: 0x1D21AC4 Offset: 0x1D21AC4 VA: 0x1D21AC4
	public void SetNextPick(bool isNextPick) { }

	// RVA: 0x1D21B48 Offset: 0x1D21B48 VA: 0x1D21B48
	public void SetIsPreSelect(bool isPreSelect) { }

	// RVA: 0x1D21BCC Offset: 0x1D21BCC VA: 0x1D21BCC
	public void SetIsSpeaking(bool isSpeaking) { }

	// RVA: 0x1D21C40 Offset: 0x1D21C40 VA: 0x1D21C40
	private void OnBPVoiceVadStateChange(string text, bool isSpeaking) { }

	// RVA: 0x1D212EC Offset: 0x1D212EC VA: 0x1D212EC
	public void RefreshBGUI() { }

	// RVA: 0x1D21D2C Offset: 0x1D21D2C VA: 0x1D21D2C
	private void RefreshOrderTime() { }

	// RVA: 0x1D22260 Offset: 0x1D22260 VA: 0x1D22260
	private void RefreshPreSelectUI() { }

	// RVA: 0x1D20BB0 Offset: 0x1D20BB0 VA: 0x1D20BB0
	public void SetPlayerInfo(ulong playerID, ulong teamID, bool isSelf, bool isObserver, bool isSameTeam, string playerName, int playerIndex) { }

	// RVA: 0x1D22308 Offset: 0x1D22308 VA: 0x1D22308
	public string GetPlayerName() { }

	// RVA: 0x1D2238C Offset: 0x1D2238C VA: 0x1D2238C
	public void SetPlayerName(string playerName) { }

	// RVA: 0x1D2241C Offset: 0x1D2241C VA: 0x1D2241C
	public void SetSkillInfo(uint skillID) { }

	// RVA: 0x1D2281C Offset: 0x1D2281C VA: 0x1D2281C
	public void RefreshPassiveSkillInfo(List<uint> skillIDList, uint petID, uint loadoutID) { }

	// RVA: 0x1D20DEC Offset: 0x1D20DEC VA: 0x1D20DEC
	public void RefreshPassiveSkillData() { }

	// RVA: 0x1D228B0 Offset: 0x1D228B0 VA: 0x1D228B0
	public void SetPassiveSkillInfo(List<uint> skillIDList, uint PetId = 0, uint LoadouId = 0) { }

	// RVA: 0x1D22CC0 Offset: 0x1D22CC0 VA: 0x1D22CC0
	public void SetChatBubble(string chatText) { }

	// RVA: 0x1D22EFC Offset: 0x1D22EFC VA: 0x1D22EFC
	public void ChangePickRequest(bool showRequest) { }

	// RVA: 0x1D22F9C Offset: 0x1D22F9C VA: 0x1D22F9C
	public void ChangePickAnswer(bool showAnswer, ulong requestPlayerId) { }

	// RVA: 0x1D2304C Offset: 0x1D2304C VA: 0x1D2304C
	public void OnRefuseHelpPick() { }

	// RVA: 0x1D230C4 Offset: 0x1D230C4 VA: 0x1D230C4
	public void OnAcceptHelpPick() { }

	// RVA: 0x1D2313C Offset: 0x1D2313C VA: 0x1D2313C
	public void ShowChangeSkillButton(bool showButton) { }

	// RVA: 0x1D231DC Offset: 0x1D231DC VA: 0x1D231DC
	public void RefrseshChangeSkillStatus(ulong requesterId, ulong answerId) { }

	// RVA: 0x1D232D8 Offset: 0x1D232D8 VA: 0x1D232D8
	public void InitChangeSkillStatus() { }

	// RVA: 0x1D2358C Offset: 0x1D2358C VA: 0x1D2358C
	private bool IsCoatinSkill(List<uint> skillIDList, uint selectSkillID) { }

	// RVA: 0x1D23764 Offset: 0x1D23764 VA: 0x1D23764
	public void ShowExchangeSkillCountDown(ulong answerCd) { }

	// RVA: 0x1D239CC Offset: 0x1D239CC VA: 0x1D239CC
	public void RefreshRequestPlayerChangeSkillStatus(ulong requestPlayerId, ulong answerPlayerId, uint targetSkillID, uint requestSkillID) { }

	// RVA: 0x1D242C4 Offset: 0x1D242C4 VA: 0x1D242C4
	private void OnClickChangeSkill() { }

	// RVA: 0x1D2440C Offset: 0x1D2440C VA: 0x1D2440C
	public void ShowRequestChangeSkillPanel(uint skillID, ulong RequestplayerID, ulong AnswerplayerID) { }

	// RVA: 0x1D2461C Offset: 0x1D2461C VA: 0x1D2461C
	public void ExchangeSkillBubbleOepn(uint skillID, ulong RequestplayerID, ulong AnswerplayerID, ulong answerCd) { }

	// RVA: 0x1D246D8 Offset: 0x1D246D8 VA: 0x1D246D8
	public void TeammateRequestChangeSkill(uint skillID, ulong RequestplayerID, ulong AnswerplayerID, ulong answerCd) { }

	// RVA: 0x1D24A3C Offset: 0x1D24A3C VA: 0x1D24A3C
	public void OnOtherExchangeSkill() { }

	// RVA: 0x1D23E98 Offset: 0x1D23E98 VA: 0x1D23E98
	private void ShowExchangeSkillIcon(uint skillID) { }

	// RVA: 0x1D24C08 Offset: 0x1D24C08 VA: 0x1D24C08
	public void CloseExchangeSkillPanel() { }

	// RVA: 0x1D24D4C Offset: 0x1D24D4C VA: 0x1D24D4C
	public void CloseAllExchangeSkillButton() { }

	// RVA: 0x1D24E88 Offset: 0x1D24E88 VA: 0x1D24E88
	public void CloseAllHelpPickButton() { }

	// RVA: 0x1D24F28 Offset: 0x1D24F28 VA: 0x1D24F28
	private void OnClickAgreeExchangeSkill() { }

	// RVA: 0x1D25000 Offset: 0x1D25000 VA: 0x1D25000
	private void OnClickRefuseExchangeSkill() { }

	// RVA: 0x1D250D8 Offset: 0x1D250D8 VA: 0x1D250D8
	public void ShowRequestBanButton(uint skillID, bool showButton) { }

	// RVA: 0x1D206EC Offset: 0x1D206EC VA: 0x1D206EC
	public void HideRequestBanButton() { }

	// RVA: 0x1D253EC Offset: 0x1D253EC VA: 0x1D253EC
	private void OnClickHelpBan() { }

	// RVA: 0x1D25514 Offset: 0x1D25514 VA: 0x1D25514
	public void .ctor() { }

	// RVA: 0x1D25688 Offset: 0x1D25688 VA: 0x1D25688
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x1D25708 Offset: 0x1D25708 VA: 0x1D25708
	private void <SetChatBubble>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x1D2576C Offset: 0x1D2576C VA: 0x1D2576C
	private void <ShowExchangeSkillCountDown>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x1D25880 Offset: 0x1D25880 VA: 0x1D25880
	private void <TeammateRequestChangeSkill>b__79_0() { }

	// RVA: 0x1D25998 Offset: 0x1D25998 VA: 0x1D25998
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D259A0 Offset: 0x1D259A0 VA: 0x1D259A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
