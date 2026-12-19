// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AllPlayerVoiceView : MonoBehaviour // TypeDefIndex: 24377
{

	// Fields
	public UISprite NameBg; // 0x20
	public UILabel NameLabel; // 0x28
	public UIButton MuteToggleBtn; // 0x30
	public UISprite MutedSprite; // 0x38
	public UISprite NotMuteSprite; // 0x40
	public UIColor NameBgColor; // 0x48
	private TweenAlpha NoiceTween; // 0x50
	private AllPlayerVoiceView.RoomVoiceGroup m_VoiceGroup; // 0x58
	public Vector2 ViewSize; // 0x5C
	private HashSet<string> m_TeammateIDs; // 0x68
	private bool m_IsMute; // 0x70
	private static readonly Color enemyNameBG; // 0x0
	private static readonly Color teammateNameBG; // 0x10
	private static readonly Color enemyNameBGColor; // 0x20
	private static readonly Color teammateNameBGColor; // 0x30
	private HashSet<string> m_EnemyIds; // 0x78

	// Properties
	public bool IsMute { get; set; }

	// Methods

	// RVA: 0x4385610 Offset: 0x4385610 VA: 0x4385610
	public bool get_IsMute() { }

	// RVA: 0x4385668 Offset: 0x4385668 VA: 0x4385668
	public void set_IsMute(bool value) { }

	// RVA: 0x43856C8 Offset: 0x43856C8 VA: 0x43856C8
	private void Awake() { }

	// RVA: 0x4385988 Offset: 0x4385988 VA: 0x4385988
	public void UpdateTeammateIDs() { }

	// RVA: 0x4385F50 Offset: 0x4385F50 VA: 0x4385F50
	private void OnDestroy() { }

	// RVA: 0x43860DC Offset: 0x43860DC VA: 0x43860DC
	public void InitTeamVoiceView() { }

	// RVA: 0x43865E0 Offset: 0x43865E0 VA: 0x43865E0
	public void InitEnemyVoiceView() { }

	// RVA: 0x4386728 Offset: 0x4386728 VA: 0x4386728
	private void OnMuteToggle() { }

	// RVA: 0x4386224 Offset: 0x4386224 VA: 0x4386224
	private void DoMute() { }

	// RVA: 0x43867C8 Offset: 0x43867C8 VA: 0x43867C8
	private void RefreshView(bool isMute, bool isInit = false) { }

	// RVA: 0x43869AC Offset: 0x43869AC VA: 0x43869AC
	private void OnSelfJoined() { }

	// RVA: 0x4386AE4 Offset: 0x4386AE4 VA: 0x4386AE4
	private void OnPlayerJoin(string userId) { }

	// RVA: 0x43868B4 Offset: 0x43868B4 VA: 0x43868B4
	private void ResetVoice() { }

	// RVA: 0x4386A8C Offset: 0x4386A8C VA: 0x4386A8C
	public void RecoverCurrentVoice() { }

	// RVA: 0x4386D5C Offset: 0x4386D5C VA: 0x4386D5C
	public void .ctor() { }

	// RVA: 0x4386E0C Offset: 0x4386E0C VA: 0x4386E0C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RoomVoiceGroup // TypeDefIndex: 24376
{

	// Fields
	public int value__; // 0x0
	public const AllPlayerVoiceView.RoomVoiceGroup None = 0;
	public const AllPlayerVoiceView.RoomVoiceGroup Enemy = 1;
	public const AllPlayerVoiceView.RoomVoiceGroup Teammates = 2;
}
