// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ServiceConnectionManager : SingletonModule<ServiceConnectionManager> // TypeDefIndex: 14423
{

	// Fields
	private AccessValidInfo m_AccessValidInfo; // 0x18
	private LobbyServiceConnectionHandler m_LobbyServiceConnection; // 0x20
	private ChatServiceConnectionHandler m_ChatServiceConnection; // 0x28
	private bool m_WatermarkEnabled; // 0x30
	private string m_WatermarkKey; // 0x38
	public bool HighReleaseVersionLogin; // 0x40
	private bool m_MatchGameNeedLogout; // 0x41

	// Properties
	public bool MatchGameNeedLogout { get; set; }

	// Methods

	// RVA: 0x1628F0C Offset: 0x1628F0C VA: 0x1628F0C
	public bool get_MatchGameNeedLogout() { }

	// RVA: 0x16273F4 Offset: 0x16273F4 VA: 0x16273F4
	public void set_MatchGameNeedLogout(bool value) { }

	// RVA: 0x1628F64 Offset: 0x1628F64 VA: 0x1628F64 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1628FB8 Offset: 0x1628FB8 VA: 0x1628FB8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1629168 Offset: 0x1629168 VA: 0x1629168
	public void SetInitWatermarkConfig(bool enabled, string key) { }

	// RVA: 0x16291E8 Offset: 0x16291E8 VA: 0x16291E8
	public void UpdateAccessValidInfo(uint kts, byte[] ak, byte[] aiv, ulong accountD) { }

	// RVA: 0x1629590 Offset: 0x1629590 VA: 0x1629590
	public bool ConnectToLobbyService(string url) { }

	// RVA: 0x16297C0 Offset: 0x16297C0 VA: 0x16297C0
	public bool ConnectToChatService(string url) { }

	// RVA: 0x1629990 Offset: 0x1629990 VA: 0x1629990
	public bool IsServiceConnected() { }

	// RVA: 0x16299F8 Offset: 0x16299F8 VA: 0x16299F8
	public bool IsChatServiceConnected() { }

	// RVA: 0x16275DC Offset: 0x16275DC VA: 0x16275DC
	public bool SendMessageToLobby(EProtocol.Proto cmdType, uint subCmdType, object message, byte regionID = 0, bool ignoreDisconnetWnd = true) { }

	// RVA: 0x1629A60 Offset: 0x1629A60 VA: 0x1629A60
	public bool SendMessageToChatChannel(EProtocol.Proto cmdType, uint subCmdType, object message, byte regionID = 0) { }

	// RVA: 0x1629B84 Offset: 0x1629B84 VA: 0x1629B84
	public void SendAntiAddictionInfoToLobby(EAntiAddiction.Proto proto) { }

	// RVA: 0x1628024 Offset: 0x1628024 VA: 0x1628024
	public string CheckProtoType(EProtocol.Proto cmd, uint res_cmd) { }

	// RVA: 0x1629BF8 Offset: 0x1629BF8 VA: 0x1629BF8
	public void Update(float gameTime) { }

	// RVA: 0x1629C8C Offset: 0x1629C8C VA: 0x1629C8C
	public bool NeedLogout() { }

	// RVA: 0x1629D24 Offset: 0x1629D24 VA: 0x1629D24
	public EAccount.Proto GetDisconnectionReason() { }

	// RVA: 0x1629020 Offset: 0x1629020 VA: 0x1629020
	public void Close() { }

	// RVA: 0x1629DB4 Offset: 0x1629DB4 VA: 0x1629DB4
	public void DebugDisconnect(DisconnectedReason reason) { }

	// RVA: 0x1629E60 Offset: 0x1629E60 VA: 0x1629E60
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x1629F64 Offset: 0x1629F64 VA: 0x1629F64
	public void SceneChange(Type m_PendingGameType) { }

	// RVA: 0x162A05C Offset: 0x162A05C VA: 0x162A05C
	private void SetServiceClientMsgHandleMode(EMsgHandleMode mode) { }

	// RVA: 0x162A0FC Offset: 0x162A0FC VA: 0x162A0FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x162A188 Offset: 0x162A188 VA: 0x162A188
	private void <SendMessageToLobby>b__18_0() { }
}
