// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudVoiceToTextController : UIVoiceToTextBaseController // TypeDefIndex: 22266
{

	// Fields
	public const int WIDGET_WIDTH = 400;
	public const int WIDGET_HEIGHT = 200;
	private UIHudVoiceToTextView m_View; // 0xB8
	private UIModelChat m_ModelChat; // 0xC0
	private string m_RecognizedText; // 0xC8
	private EVoiceToTextUIState m_UIState; // 0xD0

	// Methods

	// RVA: 0x39FE0B8 Offset: 0x39FE0B8 VA: 0x39FE0B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39FEA88 Offset: 0x39FEA88 VA: 0x39FEA88 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39FEB88 Offset: 0x39FEB88 VA: 0x39FEB88
	public static ResourceID GetResourceID() { }

	// RVA: 0x39FE5C4 Offset: 0x39FE5C4 VA: 0x39FE5C4
	private void SetUIState(EVoiceToTextUIState state, string errorKey = "") { }

	// RVA: 0x39FE4F8 Offset: 0x39FE4F8 VA: 0x39FE4F8
	private void ConfigureVoiceToText() { }

	// RVA: 0x39FE978 Offset: 0x39FE978 VA: 0x39FE978
	private void StartRecording() { }

	// RVA: 0x39FEC3C Offset: 0x39FEC3C VA: 0x39FEC3C
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x39FED3C Offset: 0x39FED3C VA: 0x39FED3C
	private void OnCloseBtnClick() { }

	// RVA: 0x39FEE28 Offset: 0x39FEE28 VA: 0x39FEE28
	private void OnSendBtnClick() { }

	// RVA: 0x39FF060 Offset: 0x39FF060 VA: 0x39FF060
	private bool TrySendMsgToSocialChannel(string msg) { }

	// RVA: 0x39FF1E0 Offset: 0x39FF1E0 VA: 0x39FF1E0
	private void StartMsgCDCheck() { }

	// RVA: 0x39FF2F4 Offset: 0x39FF2F4 VA: 0x39FF2F4
	private void StartTextChatCDCheck() { }

	// RVA: 0x39FF360 Offset: 0x39FF360 VA: 0x39FF360
	private void OnRerecordBtnClick() { }

	// RVA: 0x39FF43C Offset: 0x39FF43C VA: 0x39FF43C
	private void OnFinishRecordBtnClick() { }

	// RVA: 0x39FF538 Offset: 0x39FF538 VA: 0x39FF538 Slot: 65
	public override void OnVoiceRecordingStart() { }

	// RVA: 0x39FF5C8 Offset: 0x39FF5C8 VA: 0x39FF5C8 Slot: 66
	public override void OnVoiceRecordingProgress(float progress, float totalTime) { }

	// RVA: 0x39FF6E4 Offset: 0x39FF6E4 VA: 0x39FF6E4 Slot: 67
	public override void OnVoiceRecordingFinish() { }

	// RVA: 0x39FF774 Offset: 0x39FF774 VA: 0x39FF774 Slot: 68
	public override void OnVoiceTextResult(string recognizedText) { }

	// RVA: 0x39FF888 Offset: 0x39FF888 VA: 0x39FF888 Slot: 69
	public override void OnVoiceContentWarning(string recognizedText, string errorKey) { }

	// RVA: 0x39FF964 Offset: 0x39FF964 VA: 0x39FF964 Slot: 70
	public override void OnVoiceNoTextDetected(string errorKey) { }

	// RVA: 0x39FFA34 Offset: 0x39FFA34 VA: 0x39FFA34 Slot: 71
	public override void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error) { }

	// RVA: 0x39FFB58 Offset: 0x39FFB58 VA: 0x39FFB58
	public void .ctor() { }

	// RVA: 0x39FFBC4 Offset: 0x39FFBC4 VA: 0x39FFBC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39FFBCC Offset: 0x39FFBCC VA: 0x39FFBCC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
