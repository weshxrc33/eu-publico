// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeammateVoiceView : MonoBehaviour // TypeDefIndex: 24378
{

	// Fields
	public GameObject MuteQuickChatGo; // 0x20
	public GameObject UnMuteQuickChatGo; // 0x28
	public UIButton MuteQuickChatBtn; // 0x30
	public UISprite IndexBg; // 0x38
	public UILabel NameLabel; // 0x40
	public UILabel IndexLabel; // 0x48
	public UIButton MuteToggleBtn; // 0x50
	public UISprite MutedSprite; // 0x58
	public UISprite NotMuteSprite; // 0x60
	public UISprite ReportMuteSprite; // 0x68
	public UIButton ReportBtn; // 0x70
	public UISprite ReportedSprite; // 0x78
	public UISprite CanReportSprite; // 0x80
	public UISlider VolumeBar; // 0x88
	public GameObject ReportBtnGroup; // 0x90
	private TweenAlpha NoiceTween; // 0x98
	public Vector2 ViewSize; // 0xA0
	private string Bind_UserID; // 0xA8
	private ulong m_UserID; // 0xB0
	private string m_ClientVersion; // 0xB8
	private uint m_ClientType; // 0xC0
	private HMGPJFPFGNN m_PlayerID; // 0xC8
	private bool m_IsMute; // 0xE0
	private UISprite m_FillBar; // 0xE8
	private static readonly Color volumeBarGray; // 0x0
	private static readonly Color volumeBarYellow; // 0x10
	public static bool IsReportBtnOn; // 0x20
	public static bool IsVolumeControlOn; // 0x21
	private bool m_RecoverVolume; // 0xF0
	private uint m_delayID; // 0xF4
	private static readonly Dictionary<string, float> s_VolumeBarValues; // 0x28
	private bool m_IngameHud; // 0xF8

	// Properties
	public string BindID { get; }
	private bool m_IsReportedSuccess { get; }
	public bool IsMute { get; set; }

	// Methods

	// RVA: 0x4386ECC Offset: 0x4386ECC VA: 0x4386ECC
	public static void ClearVolumeBarValues() { }

	// RVA: 0x4386F78 Offset: 0x4386F78 VA: 0x4386F78
	public string get_BindID() { }

	// RVA: 0x4386FD0 Offset: 0x4386FD0 VA: 0x4386FD0
	private bool get_m_IsReportedSuccess() { }

	// RVA: 0x4387080 Offset: 0x4387080 VA: 0x4387080
	public bool get_IsMute() { }

	// RVA: 0x4387104 Offset: 0x4387104 VA: 0x4387104
	public void set_IsMute(bool value) { }

	// RVA: 0x4387164 Offset: 0x4387164 VA: 0x4387164
	private void Awake() { }

	// RVA: 0x4387540 Offset: 0x4387540 VA: 0x4387540
	private void OnDestroy() { }

	// RVA: 0x4387798 Offset: 0x4387798 VA: 0x4387798
	public void SetMute(bool isMute, bool skipBehaviorMuteChange = false) { }

	// RVA: 0x4388318 Offset: 0x4388318 VA: 0x4388318
	private void SendMuteChange() { }

	// RVA: 0x43883DC Offset: 0x43883DC VA: 0x43883DC
	public void SetMuteRoom() { }

	// RVA: 0x4388494 Offset: 0x4388494 VA: 0x4388494
	public void Init(int team_index, ulong user_id, string nick_name, HMGPJFPFGNN playerID) { }

	// RVA: 0x4388BAC Offset: 0x4388BAC VA: 0x4388BAC
	public void InitWithoutPlayer(int team_index, ulong user_id, string nick_name) { }

	// RVA: 0x43888E8 Offset: 0x43888E8 VA: 0x43888E8
	private void InitData(int team_index, ulong user_id, string nick_name, bool cur_mute_flag, bool showVolumeBar) { }

	// RVA: 0x4388FAC Offset: 0x4388FAC VA: 0x4388FAC
	private void OnMuteToggle() { }

	// RVA: 0x438976C Offset: 0x438976C VA: 0x438976C
	private void OnMuteQuickChatBtnClicked() { }

	// RVA: 0x4389860 Offset: 0x4389860 VA: 0x4389860
	private void RefreshMuteQuickChatBtn() { }

	// RVA: 0x4389960 Offset: 0x4389960 VA: 0x4389960
	private void OnReortClick() { }

	// RVA: 0x4389C20 Offset: 0x4389C20 VA: 0x4389C20
	private void TryReportToGs() { }

	// RVA: 0x4389EE0 Offset: 0x4389EE0 VA: 0x4389EE0
	public void OnMuteStateChange(object[] data) { }

	// RVA: 0x438A018 Offset: 0x438A018 VA: 0x438A018
	private void OnChannelResume() { }

	// RVA: 0x438A150 Offset: 0x438A150 VA: 0x438A150
	public void SwitchReport() { }

	// RVA: 0x4387EA8 Offset: 0x4387EA8 VA: 0x4387EA8
	private void RefreshView(bool isMute, bool isInit = false) { }

	// RVA: 0x4389618 Offset: 0x4389618 VA: 0x4389618
	private void SetTeamateVolume() { }

	// RVA: 0x4388E10 Offset: 0x4388E10 VA: 0x4388E10
	private void ResetViewOnDisableVolumeBar() { }

	// RVA: 0x438A31C Offset: 0x438A31C VA: 0x438A31C
	private void OnVoiceStateChange(string text, bool flag1) { }

	// RVA: 0x438A4EC Offset: 0x438A4EC VA: 0x438A4EC
	private void OnOwnPlayerChange(bool vad_flag) { }

	// RVA: 0x438A224 Offset: 0x438A224 VA: 0x438A224
	private void ResetVoice() { }

	// RVA: 0x438A554 Offset: 0x438A554 VA: 0x438A554
	public void SetInGame(bool value) { }

	// RVA: 0x438A5B4 Offset: 0x438A5B4 VA: 0x438A5B4
	public void .ctor() { }

	// RVA: 0x438A628 Offset: 0x438A628 VA: 0x438A628
	private static void .cctor() { }
}
