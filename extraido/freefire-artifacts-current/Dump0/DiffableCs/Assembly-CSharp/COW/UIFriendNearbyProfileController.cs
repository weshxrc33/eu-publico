// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendNearbyProfileController : UIBaseController // TypeDefIndex: 20496
{

	// Fields
	private UIFriendNearbyProfileView m_View; // 0xB0
	private const float ICON_SCALE_CSPEAK = 0.2;
	private const float ICON_SCALE_STANDARD = 0.52;
	private const float ICON_SCALE_Occupation = 0.42;
	private const float ICON_SCALE_UGC = 0.39;
	private static readonly Vector3 ICON_OFFSET_Occupation; // 0x0
	private UIBaseProfileInfoController m_BaseProfile; // 0xB8
	private UIModelFriends.NearbyPlayerInfo m_PlayerData; // 0xC0
	private UIModelFriends m_ModelFriends; // 0xC8
	private UIModelGroup m_ModelGroup; // 0xD0
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xD8
	private UIModelLadderMatch m_ModelLadderBR; // 0xE0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xE8
	private UIModelProfile m_ModelProfile; // 0xF0
	private UIBRRankIconController m_BRRankIconController; // 0xF8
	private UICSRankIconController m_CSRankIconController; // 0x100
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x108
	private UIFriendNearbyProfileController.IconType[] m_IconTypes; // 0x110
	private UIButton[] m_DetailButtons; // 0x118

	// Methods

	// RVA: 0x30CC1D0 Offset: 0x30CC1D0 VA: 0x30CC1D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x30CC284 Offset: 0x30CC284 VA: 0x30CC284 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30CC904 Offset: 0x30CC904 VA: 0x30CC904 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30CC968 Offset: 0x30CC968 VA: 0x30CC968
	public void SetPlayerData(UIModelFriends.NearbyPlayerInfo playerData) { }

	// RVA: 0x30CCABC Offset: 0x30CCABC VA: 0x30CCABC
	public void ClearPlayerData() { }

	// RVA: 0x30CCB60 Offset: 0x30CCB60 VA: 0x30CCB60
	public void CloseDetailTips() { }

	// RVA: 0x30CCA28 Offset: 0x30CCA28 VA: 0x30CCA28
	private void RefreshUI() { }

	// RVA: 0x30CCBF4 Offset: 0x30CCBF4 VA: 0x30CCBF4
	private void UpdateProfileInfo() { }

	// RVA: 0x30CDAB4 Offset: 0x30CDAB4 VA: 0x30CDAB4
	private void UpdateDistanceInfo() { }

	// RVA: 0x30CCD14 Offset: 0x30CCD14 VA: 0x30CCD14
	private void UpdateButtons() { }

	// RVA: 0x30CDDAC Offset: 0x30CDDAC VA: 0x30CDDAC
	private void OnInviteBtnClick() { }

	// RVA: 0x30CEA40 Offset: 0x30CEA40 VA: 0x30CEA40
	private void ClickInviteFriend() { }

	// RVA: 0x30CF4C0 Offset: 0x30CF4C0 VA: 0x30CF4C0
	public void OnAddFriendBtnClick(bool suppressTips = false) { }

	// RVA: 0x30CF7F8 Offset: 0x30CF7F8 VA: 0x30CF7F8
	private void OnHeadBtnClick() { }

	// RVA: 0x30CDD04 Offset: 0x30CDD04 VA: 0x30CDD04
	private bool IsPlayerInGroup() { }

	// RVA: 0x30CEDA0 Offset: 0x30CEDA0 VA: 0x30CEDA0
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x30CEF1C Offset: 0x30CEF1C VA: 0x30CEF1C
	private void InviteFriend() { }

	// RVA: 0x30CE110 Offset: 0x30CE110 VA: 0x30CE110
	private void JoinPlayerGroup() { }

	// RVA: 0x30CCFB8 Offset: 0x30CCFB8 VA: 0x30CCFB8
	private void UpdatePlayerNameIcons() { }

	// RVA: 0x30D1828 Offset: 0x30D1828 VA: 0x30D1828
	private void ApplyIconOffsets() { }

	// RVA: 0x30CFA08 Offset: 0x30CFA08 VA: 0x30CFA08
	private void ClearPlayerNameIcons() { }

	// RVA: 0x30CFF78 Offset: 0x30CFF78 VA: 0x30CFF78
	private bool ShouldShowCSPeakIcon() { }

	// RVA: 0x30D0408 Offset: 0x30D0408 VA: 0x30D0408
	private bool ShouldShowBRRankIcon() { }

	// RVA: 0x30D08FC Offset: 0x30D08FC VA: 0x30D08FC
	private bool ShouldShowCSRankIcon() { }

	// RVA: 0x30D0DF0 Offset: 0x30D0DF0 VA: 0x30D0DF0
	private bool ShouldShowOccupationIcon() { }

	// RVA: 0x30D12EC Offset: 0x30D12EC VA: 0x30D12EC
	private bool ShouldShowUGCLevelIcon() { }

	// RVA: 0x30D0034 Offset: 0x30D0034 VA: 0x30D0034
	private void AddCSPeakIcon(GameObject container) { }

	// RVA: 0x30D04A0 Offset: 0x30D04A0 VA: 0x30D04A0
	private void AddBRRankIcon(GameObject container) { }

	// RVA: 0x30D0994 Offset: 0x30D0994 VA: 0x30D0994
	private void AddCSRankIcon(GameObject container) { }

	// RVA: 0x30D1B90 Offset: 0x30D1B90 VA: 0x30D1B90
	private uint GetOccupationId() { }

	// RVA: 0x30D2160 Offset: 0x30D2160 VA: 0x30D2160
	private uint GetOccupationLevel(uint occupationId) { }

	// RVA: 0x30D0E74 Offset: 0x30D0E74 VA: 0x30D0E74
	private void AddOccupationIcon(GameObject container) { }

	// RVA: 0x30D2078 Offset: 0x30D2078 VA: 0x30D2078
	private uint GetUGCLevel() { }

	// RVA: 0x30D1380 Offset: 0x30D1380 VA: 0x30D1380
	private void AddUGCLevelIcon(GameObject container) { }

	// RVA: 0x30D2320 Offset: 0x30D2320 VA: 0x30D2320
	private UISprite GetIconSprite(GameObject container) { }

	// RVA: 0x30CDA20 Offset: 0x30CDA20 VA: 0x30CDA20
	private void SetupDetailButtonHoverActions() { }

	// RVA: 0x30D2520 Offset: 0x30D2520 VA: 0x30D2520
	private void SetupButtonHover(UIButton button, int index) { }

	// RVA: 0x30D26D4 Offset: 0x30D26D4 VA: 0x30D26D4
	private void OnDetailButtonClick(int index) { }

	// RVA: 0x30D283C Offset: 0x30D283C VA: 0x30D283C
	private List<IconTextData> BuildIconTextDataList() { }

	// RVA: 0x30D2DB8 Offset: 0x30D2DB8 VA: 0x30D2DB8
	private UIButton GetButtonByIndex(int index) { }

	// RVA: 0x30D2E4C Offset: 0x30D2E4C VA: 0x30D2E4C
	private string GetIconTipText(int index) { }

	// RVA: 0x30D374C Offset: 0x30D374C VA: 0x30D374C
	private string GetAllIconsTipText() { }

	// RVA: 0x30D3368 Offset: 0x30D3368 VA: 0x30D3368
	private string GetBRRankName() { }

	// RVA: 0x30D34F0 Offset: 0x30D34F0 VA: 0x30D34F0
	private string GetCSRankName() { }

	// RVA: 0x30D3678 Offset: 0x30D3678 VA: 0x30D3678
	private string GetOccupationName(uint occupationId) { }

	// RVA: 0x30D39AC Offset: 0x30D39AC VA: 0x30D39AC
	public void .ctor() { }

	// RVA: 0x30D3A58 Offset: 0x30D3A58 VA: 0x30D3A58
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x30D3AB0 Offset: 0x30D3AB0 VA: 0x30D3AB0
	private void <OnUIInit>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x30D3AB8 Offset: 0x30D3AB8 VA: 0x30D3AB8
	private void <JoinPlayerGroup>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x30D3B60 Offset: 0x30D3B60 VA: 0x30D3B60
	private void <JoinPlayerGroup>b__37_2() { }

	// RVA: 0x30D3C08 Offset: 0x30D3C08 VA: 0x30D3C08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30D3C10 Offset: 0x30D3C10 VA: 0x30D3C10
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum IconType // TypeDefIndex: 20493
{

	// Fields
	public int value__; // 0x0
	public const UIFriendNearbyProfileController.IconType None = 0;
	public const UIFriendNearbyProfileController.IconType CSPeak = 1;
	public const UIFriendNearbyProfileController.IconType BRRank = 2;
	public const UIFriendNearbyProfileController.IconType CSRank = 3;
	public const UIFriendNearbyProfileController.IconType Occupation = 4;
	public const UIFriendNearbyProfileController.IconType UGCLevel = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20494
{

	// Fields
	public static readonly UIFriendNearbyProfileController.<>c <>9; // 0x0
	public static Action <>9__37_1; // 0x8
	public static Action <>9__37_3; // 0x10

	// Methods

	// RVA: 0x30D3C18 Offset: 0x30D3C18 VA: 0x30D3C18
	private static void .cctor() { }

	// RVA: 0x30D3C7C Offset: 0x30D3C7C VA: 0x30D3C7C
	public void .ctor() { }

	// RVA: 0x30D3C84 Offset: 0x30D3C84 VA: 0x30D3C84
	internal void <JoinPlayerGroup>b__37_1() { }

	// RVA: 0x30D3C88 Offset: 0x30D3C88 VA: 0x30D3C88
	internal void <JoinPlayerGroup>b__37_3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 20495
{

	// Fields
	public UIFriendNearbyProfileController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x30D26CC Offset: 0x30D26CC VA: 0x30D26CC
	public void .ctor() { }

	// RVA: 0x30D3C8C Offset: 0x30D3C8C VA: 0x30D3C8C
	internal void <SetupButtonHover>b__0(GameObject go) { }
}
