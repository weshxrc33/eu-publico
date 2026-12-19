// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGameplayAffix : UIBaseModel // TypeDefIndex: 24878
{

	// Fields
	private const uint m_SafeGameModeMax = 429496;
	private const string m_GameplayAffixVisitedPlayerPrefsKey = "GameplayAffix_EventId{0}_GameMode{1}_MatchMode{2}_VisitedTime";
	private readonly Dictionary<uint, List<GameplayAffixEventData>> m_ModeToAffixes; // 0x20
	private readonly Dictionary<uint, GameplayAffixEventStyleDesc> m_ServerStyleDescs; // 0x28
	private const uint m_GameplayAffixEventOpenBossInvade = 1;
	public bool ShowKillDragonInMatchResult; // 0x30

	// Methods

	// RVA: 0x4540C4C Offset: 0x4540C4C VA: 0x4540C4C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4540CAC Offset: 0x4540CAC VA: 0x4540CAC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4540D84 Offset: 0x4540D84 VA: 0x4540D84
	private static uint GetModeHashCode(uint gameMode, uint matchMode) { }

	// RVA: 0x4540F5C Offset: 0x4540F5C VA: 0x4540F5C
	private static bool IsGameplayAffixDescValid(GameplayAffixDesc desc, ulong currentTimestamp) { }

	// RVA: 0x45411C8 Offset: 0x45411C8 VA: 0x45411C8
	private GameplayAffixEventData GetCurrentEventDataWithModeInternal(uint gameMode, uint matchMode) { }

	// RVA: 0x454146C Offset: 0x454146C VA: 0x454146C
	private bool GetCurrentStyleConfigDataWithMode(uint gameMode, uint matchMode, out GameplayAffixEventStyleConfigData configData) { }

	// RVA: 0x45415BC Offset: 0x45415BC VA: 0x45415BC
	private bool TryGetCurrentServerStyleDesc(uint gameMode, uint matchMode, out GameplayAffixEventStyleDesc desc) { }

	// RVA: 0x45416C0 Offset: 0x45416C0 VA: 0x45416C0
	public void ProcessServerEventStyleList(List<GameplayAffixEventStyleDesc> list) { }

	// RVA: 0x45418E8 Offset: 0x45418E8 VA: 0x45418E8
	public void ProcessGameplayAffixDesc(CSGetGameplayAffixDescRes res) { }

	// RVA: 0x4541F44 Offset: 0x4541F44 VA: 0x4541F44
	public bool IsAffixesOpenedWithMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4541FD4 Offset: 0x4541FD4 VA: 0x4541FD4
	public bool IsAffixesVisitedWithMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4542208 Offset: 0x4542208 VA: 0x4542208
	public uint[] GetLobbyDisplayAffixesWithMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4542298 Offset: 0x4542298 VA: 0x4542298
	public GameplayAffixEventData GetCurrentEventDataWithMode(uint gameMode, uint matchMode) { }

	// RVA: 0x454231C Offset: 0x454231C VA: 0x454231C
	public void SetAffixesVisitedWithMode(uint gameMode, uint matchMode) { }

	// RVA: 0x45425E8 Offset: 0x45425E8 VA: 0x45425E8
	public List<MatchResultTaskInfo> GetBossMatchResultTaskInfosList() { }

	// RVA: 0x454282C Offset: 0x454282C VA: 0x454282C
	public int GetBossProgress() { }

	// RVA: 0x454298C Offset: 0x454298C VA: 0x454298C
	public bool IsSpecialBossActivity() { }

	// RVA: 0x4542A00 Offset: 0x4542A00 VA: 0x4542A00
	public bool IsNextMatchCanSlayDragon() { }

	// RVA: 0x4542D14 Offset: 0x4542D14 VA: 0x4542D14
	public bool HasSlayDragonBuff() { }

	// RVA: 0x4542DC8 Offset: 0x4542DC8 VA: 0x4542DC8
	public void OnSlayDragonCntChange(Item it, Item originItem) { }

	// RVA: 0x4542F08 Offset: 0x4542F08 VA: 0x4542F08
	public ResourceID GetIngameAffixBottomTipsRes(GameplayAffixConfigData affixData) { }

	// RVA: 0x4543040 Offset: 0x4543040 VA: 0x4543040
	public bool IsAffixCarouselNeededOnTitle_BR_Rank() { }

	// RVA: 0x4543144 Offset: 0x4543144 VA: 0x4543144
	public bool IsProgressNeededOnTitle_BR_Rank() { }

	// RVA: 0x4543248 Offset: 0x4543248 VA: 0x4543248
	public bool IsShowProtectPointsCarousel_BRrank() { }

	// RVA: 0x454334C Offset: 0x454334C VA: 0x454334C
	public ResourceID GetGameModePreviewRes_BR_Rank() { }

	// RVA: 0x45435E0 Offset: 0x45435E0 VA: 0x45435E0
	public ResourceID GetGameModeDropdownRes_BR_Rank() { }

	// RVA: 0x4543874 Offset: 0x4543874 VA: 0x4543874
	public ResourceID GetGameModeDropdownCarouselItemRes_BR_Rank() { }

	// RVA: 0x4543B08 Offset: 0x4543B08 VA: 0x4543B08
	public ResourceID GetGameModeDetailsContentTipsBtnRes(uint gameMode, uint matchMode) { }

	// RVA: 0x4543D94 Offset: 0x4543D94 VA: 0x4543D94
	public ResourceID GetGameModeDetailsContentPopupRes(uint gameMode, uint matchMode) { }

	// RVA: 0x4544020 Offset: 0x4544020 VA: 0x4544020
	public uint GetModePageLiveEffectsID_BR_Rank() { }

	// RVA: 0x454420C Offset: 0x454420C VA: 0x454420C
	public string GetCoverNetworkTexture_BR_Rank() { }

	// RVA: 0x454437C Offset: 0x454437C VA: 0x454437C
	public string GetCoverNetworkTexture_CS_Rank() { }

	// RVA: 0x4544468 Offset: 0x4544468 VA: 0x4544468
	public uint GetCDNLiveEffectsID_BR_Rank() { }

	// RVA: 0x45444F8 Offset: 0x45444F8 VA: 0x45444F8
	public uint GetCDNLiveEffectsID_CS_Rank() { }

	// RVA: 0x4544588 Offset: 0x4544588 VA: 0x4544588
	public string GetGameModeDropdownCollapseTitleKey_BR_Rank() { }

	// RVA: 0x45446B8 Offset: 0x45446B8 VA: 0x45446B8
	public string GetGameModeDropdownExpandTitleKey_BR_Rank() { }

	// RVA: 0x45447E8 Offset: 0x45447E8 VA: 0x45447E8
	public void .ctor() { }

	// RVA: 0x45448C8 Offset: 0x45448C8 VA: 0x45448C8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
