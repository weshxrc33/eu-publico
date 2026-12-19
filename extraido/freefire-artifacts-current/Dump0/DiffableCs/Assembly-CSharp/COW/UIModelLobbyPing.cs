// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLobbyPing : UIBaseModel, PlatformUtility.INetworkCallback // TypeDefIndex: 26432
{

	// Fields
	public const uint PropID_LobbyPingBack = 2;
	public bool HighPingTipsBoxHasPopedUp; // 0x1C
	private int HIGH_PING_THRESHOLD; // 0x20
	private int MIDDLE_PING_THRESHILD; // 0x24
	private uint m_IpRegionHighPingMinValue; // 0x28
	private uint m_AutoPingDelayCallID; // 0x2C
	private string m_GroupIDC; // 0x30
	private Dictionary<string, IDCNode> m_DictIDCPing; // 0x38
	private bool m_IsSolo; // 0x40
	private bool m_IsGroupLeader; // 0x41
	private Queue<string> m_PingWork; // 0x48
	private bool m_LobbyPingHasWork; // 0x50
	private float m_LobbyPingWorkStartTime; // 0x54
	private List<string> m_PingAddress; // 0x58
	private List<string> m_PingIDCName; // 0x60
	private int PING_INTERVAL; // 0x68
	private int m_MultiplePingCount; // 0x6C
	private readonly List<int> m_UdpPingPort; // 0x70
	private readonly List<bool> m_UdpPingIsProxy; // 0x78
	private bool m_LastPingUsedUdp; // 0x80
	private bool m_UdpPingEnabled; // 0x81
	private float m_LastIngamePingTime; // 0x84

	// Properties
	private bool NeedPingAll { get; }
	public bool LobbyPingHasWorked { get; set; }

	// Methods

	// RVA: 0x4A08C3C Offset: 0x4A08C3C VA: 0x4A08C3C
	private bool get_NeedPingAll() { }

	// RVA: 0x4A08CB4 Offset: 0x4A08CB4 VA: 0x4A08CB4
	private void set_LobbyPingHasWorked(bool value) { }

	// RVA: 0x4A08D24 Offset: 0x4A08D24 VA: 0x4A08D24
	public bool get_LobbyPingHasWorked() { }

	// RVA: 0x4A08DB4 Offset: 0x4A08DB4 VA: 0x4A08DB4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A08E14 Offset: 0x4A08E14 VA: 0x4A08E14
	public void InitLobbyPing(object[] data) { }

	// RVA: 0x4A09834 Offset: 0x4A09834 VA: 0x4A09834
	public void SetFakeGSIDCPing() { }

	// RVA: 0x4A09888 Offset: 0x4A09888 VA: 0x4A09888 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A099C4 Offset: 0x4A099C4 VA: 0x4A099C4 Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x4A09C8C Offset: 0x4A09C8C VA: 0x4A09C8C
	public void ClearAutoPing() { }

	// RVA: 0x4A09D94 Offset: 0x4A09D94 VA: 0x4A09D94
	public LobbyNetworkQuality GetPingState() { }

	// RVA: 0x4A0A2F4 Offset: 0x4A0A2F4 VA: 0x4A0A2F4
	public void GroupInfoChanged(GroupInfo BeforeChangedGroupInfo, GroupInfo AfterChangedGroupInfo) { }

	// RVA: 0x4A0AAD8 Offset: 0x4A0AAD8 VA: 0x4A0AAD8
	public bool IsInHighPing() { }

	// RVA: 0x4A0AF04 Offset: 0x4A0AF04 VA: 0x4A0AF04
	public void SetIDCPing(string IDCName, int ping, bool loss = false, bool needNotify = true, bool isUdp = false) { }

	// RVA: 0x4A09604 Offset: 0x4A09604 VA: 0x4A09604
	public void StartAutoPing() { }

	// RVA: 0x4A0A268 Offset: 0x4A0A268 VA: 0x4A0A268
	public LobbyNetworkQuality GetPingStateByPing(int ping) { }

	// RVA: 0x4A0B70C Offset: 0x4A0B70C VA: 0x4A0B70C
	public List<LobbyPingDesc> GetAllDescAfterPingBack() { }

	// RVA: 0x4A0BADC Offset: 0x4A0BADC VA: 0x4A0BADC
	public string GetGroupState() { }

	// RVA: 0x4A0BC44 Offset: 0x4A0BC44 VA: 0x4A0BC44
	public void InitParam() { }

	// RVA: 0x4A0BDDC Offset: 0x4A0BDDC VA: 0x4A0BDDC
	private void InitUdpPingParam() { }

	// RVA: 0x4A0BE78 Offset: 0x4A0BE78 VA: 0x4A0BE78 Slot: 14
	public void OnNetworkCallback(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x4A0BF3C Offset: 0x4A0BF3C VA: 0x4A0BF3C
	public void InitIpRegionHighPingWarningMinValue(uint pingValue) { }

	// RVA: 0x4A0995C Offset: 0x4A0995C VA: 0x4A0995C
	private void ClearAll() { }

	// RVA: 0x4A0BF9C Offset: 0x4A0BF9C VA: 0x4A0BF9C
	private void ClearBuffer() { }

	// RVA: 0x4A0C15C Offset: 0x4A0C15C VA: 0x4A0C15C
	private void AutoPingBack(List<NetDetectionResult> results, object extra_data) { }

	// RVA: 0x4A0C66C Offset: 0x4A0C66C VA: 0x4A0C66C
	private void MultipleAutoPingBack(List<NetDetectionResult> results, object extra_data) { }

	// RVA: 0x4A0C444 Offset: 0x4A0C444 VA: 0x4A0C444
	private void TrySyncToBackend(string idcName) { }

	// RVA: 0x4A0C874 Offset: 0x4A0C874 VA: 0x4A0C874
	private void ePingAllIDC() { }

	// RVA: 0x4A0CBE8 Offset: 0x4A0CBE8 VA: 0x4A0CBE8
	private void MultiplePingAllIDC() { }

	// RVA: 0x4A0CE90 Offset: 0x4A0CE90 VA: 0x4A0CE90
	private void RefreshCurrentPingWork() { }

	// RVA: 0x4A0D29C Offset: 0x4A0D29C VA: 0x4A0D29C
	private bool IsInvalidPing(int pingValue) { }

	// RVA: 0x4A0B38C Offset: 0x4A0B38C VA: 0x4A0B38C
	private bool CheckCurrentCanPing() { }

	// RVA: 0x4A0D310 Offset: 0x4A0D310 VA: 0x4A0D310
	private void RefreshIDCNodeAddress() { }

	// RVA: 0x4A0D83C Offset: 0x4A0D83C VA: 0x4A0D83C
	private void RefreshIDCNodeName() { }

	// RVA: 0x4A0A8EC Offset: 0x4A0A8EC VA: 0x4A0A8EC
	private bool PlayerIsReady(GroupInfo groupInfo) { }

	// RVA: 0x4A0B468 Offset: 0x4A0B468 VA: 0x4A0B468
	private void TryAutoPingOnce() { }

	// RVA: 0x4A09394 Offset: 0x4A09394 VA: 0x4A09394
	private static bool ParseServerAddr(string serverIp, out string ip, out int port) { }

	// RVA: 0x4A0DCDC Offset: 0x4A0DCDC VA: 0x4A0DCDC
	private void RefreshUdpPingTargets() { }

	// RVA: 0x4A0E0A4 Offset: 0x4A0E0A4 VA: 0x4A0E0A4
	public void IngamePingOnce() { }

	// RVA: 0x4A0E134 Offset: 0x4A0E134 VA: 0x4A0E134
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4A0E36C Offset: 0x4A0E36C VA: 0x4A0E36C
	private void <ePingAllIDC>b__45_0(List<NetDetectionResult> results, object extra_data) { }

	[CompilerGenerated]
	// RVA: 0x4A0E390 Offset: 0x4A0E390 VA: 0x4A0E390
	private void <MultiplePingAllIDC>b__46_0(List<NetDetectionResult> results, object extra_data) { }

	// RVA: 0x4A0E3B4 Offset: 0x4A0E3B4 VA: 0x4A0E3B4
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4A0E3BC Offset: 0x4A0E3BC VA: 0x4A0E3BC
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 26431
{

	// Fields
	public UIFrontEndScene frontEndScene; // 0x10

	// Methods

	// RVA: 0x4A0A8E4 Offset: 0x4A0A8E4 VA: 0x4A0A8E4
	public void .ctor() { }

	// RVA: 0x4A0E3C4 Offset: 0x4A0E3C4 VA: 0x4A0E3C4
	internal void <GroupInfoChanged>b__0() { }
}
