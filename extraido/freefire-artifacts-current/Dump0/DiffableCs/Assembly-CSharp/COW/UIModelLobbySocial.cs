// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLobbySocial : UIBaseModel // TypeDefIndex: 26438
{

	// Fields
	private const uint TITLE_NOT_CLAIMED = 0;
	private const uint TITLE_CLAIMED = 1;
	private uint m_DanceTime; // 0x1C
	private uint m_DanceTitleLevel; // 0x20
	private uint m_LobbyLWTitleLevel; // 0x24
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x28
	private readonly Dictionary<uint, UIModelLobbySocial.PendingSocialHallChosenTitle> m_PendingSocialHallChosenTitles; // 0x30
	private MatchmakingSussNtf m_CacheRoomReconnectInfo; // 0x38
	private string m_CacheRoomReconnectAddr; // 0x40
	private int m_CacheRoomReconnectPort; // 0x48

	// Properties
	public uint DanceTime { get; }
	public uint LocalLobbyLWTitleWinStreak { get; }
	public uint TitleMinTime { get; }
	public UIModelLobbySocial.EInteractTitleState DanceTitleState { get; }
	public bool HasClaimedDanceTitle { get; }
	public uint TitleWinStreak { get; }
	public UIModelLobbySocial.EInteractTitleState LobbyLWTitleState { get; }
	public bool HasClaimedLobbyLWTitle { get; }

	// Methods

	// RVA: 0x4A0E3F0 Offset: 0x4A0E3F0 VA: 0x4A0E3F0
	public uint get_DanceTime() { }

	// RVA: 0x4A0E450 Offset: 0x4A0E450 VA: 0x4A0E450
	public uint get_LocalLobbyLWTitleWinStreak() { }

	// RVA: 0x4A0E668 Offset: 0x4A0E668 VA: 0x4A0E668
	public uint get_TitleMinTime() { }

	// RVA: 0x4A0E6FC Offset: 0x4A0E6FC VA: 0x4A0E6FC
	public UIModelLobbySocial.EInteractTitleState get_DanceTitleState() { }

	// RVA: 0x4A0E7D8 Offset: 0x4A0E7D8 VA: 0x4A0E7D8
	public bool get_HasClaimedDanceTitle() { }

	// RVA: 0x4A0E838 Offset: 0x4A0E838 VA: 0x4A0E838
	public uint get_TitleWinStreak() { }

	// RVA: 0x4A0E8CC Offset: 0x4A0E8CC VA: 0x4A0E8CC
	public UIModelLobbySocial.EInteractTitleState get_LobbyLWTitleState() { }

	// RVA: 0x4A0E9B0 Offset: 0x4A0E9B0 VA: 0x4A0E9B0
	public bool get_HasClaimedLobbyLWTitle() { }

	// RVA: 0x4A0EA10 Offset: 0x4A0EA10 VA: 0x4A0EA10
	public ResourceID GetLobbyLWWinStreakVFXResourceID(uint maxWinStreak) { }

	// RVA: 0x4A0ECC0 Offset: 0x4A0ECC0 VA: 0x4A0ECC0 Slot: 4
	public override void Init() { }

	// RVA: 0x4A0EDAC Offset: 0x4A0EDAC VA: 0x4A0EDAC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A0EE0C Offset: 0x4A0EE0C VA: 0x4A0EE0C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A0EF90 Offset: 0x4A0EF90 VA: 0x4A0EF90
	public void SetSocialHallInfo(CNOPEOPDMJI info) { }

	// RVA: 0x4A0F450 Offset: 0x4A0F450 VA: 0x4A0F450
	public void RequestClaimArenaTitle(Action<bool> callback) { }

	// RVA: 0x4A0F808 Offset: 0x4A0F808 VA: 0x4A0F808
	public void RequestClaimDanceTitle(Action<bool> callback) { }

	// RVA: 0x4A0FD58 Offset: 0x4A0FD58 VA: 0x4A0FD58
	public bool RequestChooseTitle(ESocialHall.TitleType chosenTitleType, Action<bool> callback) { }

	// RVA: 0x4A10260 Offset: 0x4A10260 VA: 0x4A10260
	public void OnSocialHallChooseTitleNtf(ulong userId, uint playerId, ESocialHall.TitleType chosenTitleType) { }

	// RVA: 0x4A10BD8 Offset: 0x4A10BD8 VA: 0x4A10BD8
	public void ApplyPendingSocialHallChosenTitle(ulong userId, uint playerId) { }

	// RVA: 0x4A10CF0 Offset: 0x4A10CF0 VA: 0x4A10CF0
	public void RemovePendingSocialHallChosenTitle(uint playerId) { }

	// RVA: 0x4A10D90 Offset: 0x4A10D90 VA: 0x4A10D90
	public void ClearPendingSocialHallChosenTitles() { }

	// RVA: 0x4A105A4 Offset: 0x4A105A4 VA: 0x4A105A4
	private bool TryApplySocialHallChosenTitle(ulong userId, uint playerId, ESocialHall.TitleType chosenTitleType) { }

	// RVA: 0x4A0F248 Offset: 0x4A0F248 VA: 0x4A0F248
	public void OnSocialHallUpdateDanceInfoNtf(uint danceTime) { }

	// RVA: 0x4A10E18 Offset: 0x4A10E18 VA: 0x4A10E18
	public void CacheRoomReconnectInfo(MatchmakingSussNtf info, string addr, int port) { }

	// RVA: 0x4A10EB4 Offset: 0x4A10EB4 VA: 0x4A10EB4
	public bool HasRoomReconnectInfo() { }

	// RVA: 0x4A10F1C Offset: 0x4A10F1C VA: 0x4A10F1C
	public void TryRoomReconnect() { }

	// RVA: 0x4A0EEE0 Offset: 0x4A0EEE0 VA: 0x4A0EEE0
	private void ClearCacheRoomInfo() { }

	// RVA: 0x4A10FE0 Offset: 0x4A10FE0 VA: 0x4A10FE0
	public void .ctor() { }

	// RVA: 0x4A1106C Offset: 0x4A1106C VA: 0x4A1106C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A11074 Offset: 0x4A11074 VA: 0x4A11074
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PendingSocialHallChosenTitle // TypeDefIndex: 26433
{

	// Fields
	public ulong UserID; // 0x10
	public ESocialHall.TitleType ChosenTitleType; // 0x18

	// Methods

	// RVA: 0x4A10B9C Offset: 0x4A10B9C VA: 0x4A10B9C
	public void .ctor(ulong userID, ESocialHall.TitleType chosenTitleType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EInteractTitleState // TypeDefIndex: 26434
{

	// Fields
	public int value__; // 0x0
	public const UIModelLobbySocial.EInteractTitleState None = 0;
	public const UIModelLobbySocial.EInteractTitleState UnReach = 1;
	public const UIModelLobbySocial.EInteractTitleState ReachUnClaim = 2;
	public const UIModelLobbySocial.EInteractTitleState Claimed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 26435
{

	// Fields
	public UIModelLobbySocial <>4__this; // 0x10
	public string cmd; // 0x18
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x4A0F800 Offset: 0x4A0F800 VA: 0x4A0F800
	public void .ctor() { }

	// RVA: 0x4A1107C Offset: 0x4A1107C VA: 0x4A1107C
	internal void <RequestClaimArenaTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 26436
{

	// Fields
	public UIModelLobbySocial <>4__this; // 0x10
	public string cmd; // 0x18
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x4A0FD50 Offset: 0x4A0FD50 VA: 0x4A0FD50
	public void .ctor() { }

	// RVA: 0x4A11528 Offset: 0x4A11528 VA: 0x4A11528
	internal void <RequestClaimDanceTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 26437
{

	// Fields
	public ESocialHall.TitleType chosenTitleType; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4A10258 Offset: 0x4A10258 VA: 0x4A10258
	public void .ctor() { }

	// RVA: 0x4A11B88 Offset: 0x4A11B88 VA: 0x4A11B88
	internal void <RequestChooseTitle>b__0(HttpErrorCode errorCode, object res) { }
}
