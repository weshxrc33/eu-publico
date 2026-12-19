// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDWereWolvesMatchResultController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 24037
{

	// Fields
	private const int CONST_LEFTCOUNT = 5;
	private UIHUDWereWolvesMatchResultView m_View; // 0xB0
	private bool m_IsLocalPlayerWolf; // 0xB8
	private bool m_IsQuited; // 0xB9
	protected UIModelMatch m_ModelMatch; // 0xC0
	protected MatchStats m_MatchStats; // 0xC8
	protected MatchIncome m_MatchIncome; // 0xD0
	private Dictionary<ulong, UIHUDWereWolvesPlayerResultItem> m_PlayerItemList; // 0xD8
	private float m_EndTime; // 0xE0

	// Methods

	// RVA: 0x4246200 Offset: 0x4246200 VA: 0x4246200
	public static ResourceID GetResourceID() { }

	// RVA: 0x42462AC Offset: 0x42462AC VA: 0x42462AC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x424638C Offset: 0x424638C VA: 0x424638C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4246D38 Offset: 0x4246D38 VA: 0x4246D38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4247038 Offset: 0x4247038 VA: 0x4247038 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x42474F8 Offset: 0x42474F8 VA: 0x42474F8
	public void InitDataShow() { }

	// RVA: 0x42477D4 Offset: 0x42477D4 VA: 0x42477D4
	private void InitPlayersInfo(List<GMDMJCJMBKN> PlayerList) { }

	// RVA: 0x4247AF4 Offset: 0x4247AF4 VA: 0x4247AF4
	private void OnRefreshChatInfo() { }

	// RVA: 0x4247CBC Offset: 0x4247CBC VA: 0x4247CBC
	private void OnSendChat() { }

	// RVA: 0x4247F44 Offset: 0x4247F44 VA: 0x4247F44
	public void OnEndTimeCome(float phaseEndTime) { }

	// RVA: 0x4247FD8 Offset: 0x4247FD8 VA: 0x4247FD8
	private void OnVoice() { }

	// RVA: 0x42481D4 Offset: 0x42481D4 VA: 0x42481D4
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x42470A4 Offset: 0x42470A4 VA: 0x42470A4
	public void RefreshVoiceButtonState() { }

	// RVA: 0x424823C Offset: 0x424823C VA: 0x424823C
	private void Update() { }

	// RVA: 0x424829C Offset: 0x424829C VA: 0x424829C
	private void UpdateLeftTimeShow() { }

	// RVA: 0x4248C80 Offset: 0x4248C80 VA: 0x4248C80
	private void OpenSharePage() { }

	// RVA: 0x4248EA8 Offset: 0x4248EA8 VA: 0x4248EA8
	private void FromSharePage() { }

	// RVA: 0x4248FC4 Offset: 0x4248FC4 VA: 0x4248FC4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4248404 Offset: 0x4248404 VA: 0x4248404
	private void QuitGame() { }

	// RVA: 0x42490B8 Offset: 0x42490B8 VA: 0x42490B8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x42491B4 Offset: 0x42491B4 VA: 0x42491B4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4249224 Offset: 0x4249224 VA: 0x4249224
	private void OnPlayerVoiceStateChange(string accountID_str, bool vad_flag) { }

	// RVA: 0x4249318 Offset: 0x4249318 VA: 0x4249318
	private void OnLocalPlayerVoiceStateChange(bool vad_flag) { }

	// RVA: 0x4246C3C Offset: 0x4246C3C VA: 0x4246C3C
	private void InitReward() { }

	// RVA: 0x42496C4 Offset: 0x42496C4 VA: 0x42496C4 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x424977C Offset: 0x424977C VA: 0x424977C Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4249420 Offset: 0x4249420 VA: 0x4249420
	private void ShowReward(MatchIncome income) { }

	// RVA: 0x424998C Offset: 0x424998C VA: 0x424998C
	public void .ctor() { }

	// RVA: 0x4249A44 Offset: 0x4249A44 VA: 0x4249A44
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x4249A4C Offset: 0x4249A4C VA: 0x4249A4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4249A54 Offset: 0x4249A54 VA: 0x4249A54
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4249A5C Offset: 0x4249A5C VA: 0x4249A5C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4249A64 Offset: 0x4249A64 VA: 0x4249A64
	public void <>iFixBaseProxy_BeforeScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24036
{

	// Fields
	public static readonly UIHUDWereWolvesMatchResultController.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__27_0; // 0x8

	// Methods

	// RVA: 0x4249A6C Offset: 0x4249A6C VA: 0x4249A6C
	private static void .cctor() { }

	// RVA: 0x4249AD0 Offset: 0x4249AD0 VA: 0x4249AD0
	public void .ctor() { }

	// RVA: 0x4249AD8 Offset: 0x4249AD8 VA: 0x4249AD8
	internal void <QuitGame>b__27_0(HttpErrorCode errorCode, object res) { }
}
