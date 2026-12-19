// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyLWScoreboardController : UIBaseController // TypeDefIndex: 17439
{

	// Fields
	private UIHudLobbyLWScoreboardView m_View; // 0xB0
	private uint m_LeftPlayerID; // 0xB8
	private uint m_RightPlayerID; // 0xBC
	private uint m_WinnerPlayerID; // 0xC0
	private UIHudLobbyLWScoreboardController.ScoreboardState m_CurrentState; // 0xC4
	private AudioPlaybackParams_Unity m_PlayParam; // 0xC8

	// Methods

	// RVA: 0x2259448 Offset: 0x2259448 VA: 0x2259448
	public static ResourceID GetResourceID() { }

	// RVA: 0x22594FC Offset: 0x22594FC VA: 0x22594FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22598AC Offset: 0x22598AC VA: 0x22598AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22599CC Offset: 0x22599CC VA: 0x22599CC
	private void OnDisable() { }

	// RVA: 0x2259738 Offset: 0x2259738 VA: 0x2259738
	private void SetState(UIHudLobbyLWScoreboardController.ScoreboardState state) { }

	// RVA: 0x2259AE0 Offset: 0x2259AE0 VA: 0x2259AE0
	public void ShowEmpty(byte zoneIndex) { }

	// RVA: 0x2259B44 Offset: 0x2259B44 VA: 0x2259B44
	public void ShowDefender(byte zoneIndex, uint defenderPlayerID) { }

	// RVA: 0x2259DA4 Offset: 0x2259DA4 VA: 0x2259DA4
	public void ShowBattle(byte zoneIndex, uint player1ID, uint player2ID) { }

	// RVA: 0x225A280 Offset: 0x225A280 VA: 0x225A280
	public void ShowResult(byte zoneIndex, uint player1ID, uint player2ID, uint winnerPlayerID) { }

	// RVA: 0x2259E34 Offset: 0x2259E34 VA: 0x2259E34
	private void RefreshBattleInfo() { }

	// RVA: 0x225A748 Offset: 0x225A748 VA: 0x225A748
	private void RefreshBooyah() { }

	// RVA: 0x225A324 Offset: 0x225A324 VA: 0x225A324
	private void SetPlayerHead(UIEffectSprite headSprite, UINetworkTexture headIcon, GameObject fakeSprite, Player player) { }

	// RVA: 0x225A528 Offset: 0x225A528 VA: 0x225A528
	private void RefreshStreak(GameObject container, UILabel label, uint playerID) { }

	// RVA: 0x225AA14 Offset: 0x225AA14 VA: 0x225AA14
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x225AAC0 Offset: 0x225AAC0 VA: 0x225AAC0
	private void ApplyScoreFromPlayer(uint sourcePlayerID, int score) { }

	// RVA: 0x225AB90 Offset: 0x225AB90 VA: 0x225AB90
	private void ApplyScore(byte leftWins, byte rightWins) { }

	// RVA: 0x225AD08 Offset: 0x225AD08 VA: 0x225AD08
	private void PlayScoreUIFX() { }

	// RVA: 0x2259BC8 Offset: 0x2259BC8 VA: 0x2259BC8
	private void RefreshDefenderInfo(uint defenderPlayerID) { }

	// RVA: 0x225AE38 Offset: 0x225AE38 VA: 0x225AE38
	public void .ctor() { }

	// RVA: 0x225AEC0 Offset: 0x225AEC0 VA: 0x225AEC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225AEC8 Offset: 0x225AEC8 VA: 0x225AEC8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ScoreboardState // TypeDefIndex: 17438
{

	// Fields
	public int value__; // 0x0
	public const UIHudLobbyLWScoreboardController.ScoreboardState Empty = 0;
	public const UIHudLobbyLWScoreboardController.ScoreboardState Defender = 1;
	public const UIHudLobbyLWScoreboardController.ScoreboardState Battle = 2;
	public const UIHudLobbyLWScoreboardController.ScoreboardState Result = 3;
}
