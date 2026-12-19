// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameChatVoiceToTextController : UIVoiceToTextBaseController // TypeDefIndex: 19533
{

	// Fields
	public const int WIDGET_WIDTH = 400;
	public const int WIDGET_HEIGHT = 200;
	public static readonly Color TIME_NOT_ENOUGH_COLOR; // 0x0
	public static readonly Color TIME_NORMAL_COLOR; // 0x10
	private UIInGameChatVoiceToTextView m_View; // 0xB8
	private UIModelChat m_ModelChat; // 0xC0
	private string m_RecognizedText; // 0xC8
	private Action<string> m_OnRecognizedText; // 0xD0
	private EVoiceToTextUIState m_UIState; // 0xD8

	// Methods

	// RVA: 0x2C19D4C Offset: 0x2C19D4C VA: 0x2C19D4C
	public void SetOnRecognizedText(Action<string> onRecognizedText) { }

	// RVA: 0x2C1E180 Offset: 0x2C1E180 VA: 0x2C1E180 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C1EA70 Offset: 0x2C1EA70 VA: 0x2C1EA70 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C1EB70 Offset: 0x2C1EB70 VA: 0x2C1EB70
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C1E578 Offset: 0x2C1E578 VA: 0x2C1E578
	private void SetUIState(EVoiceToTextUIState state, string errorKey = "") { }

	// RVA: 0x2C1E4AC Offset: 0x2C1E4AC VA: 0x2C1E4AC
	private void ConfigureVoiceToText() { }

	// RVA: 0x2C1E960 Offset: 0x2C1E960 VA: 0x2C1E960
	private void StartRecording() { }

	// RVA: 0x2C1EC24 Offset: 0x2C1EC24 VA: 0x2C1EC24
	private void OnCloseBtnClick() { }

	// RVA: 0x2C1ED10 Offset: 0x2C1ED10 VA: 0x2C1ED10
	private void OnFinishRecordBtnClick() { }

	// RVA: 0x2C1EDB8 Offset: 0x2C1EDB8 VA: 0x2C1EDB8 Slot: 65
	public override void OnVoiceRecordingStart() { }

	// RVA: 0x2C1EE48 Offset: 0x2C1EE48 VA: 0x2C1EE48 Slot: 66
	public override void OnVoiceRecordingProgress(float progress, float totalTime) { }

	// RVA: 0x2C1F0F4 Offset: 0x2C1F0F4 VA: 0x2C1F0F4 Slot: 67
	public override void OnVoiceRecordingFinish() { }

	// RVA: 0x2C1F184 Offset: 0x2C1F184 VA: 0x2C1F184 Slot: 68
	public override void OnVoiceTextResult(string recognizedText) { }

	// RVA: 0x2C1F2E8 Offset: 0x2C1F2E8 VA: 0x2C1F2E8 Slot: 69
	public override void OnVoiceContentWarning(string recognizedText, string errorKey) { }

	// RVA: 0x2C1F454 Offset: 0x2C1F454 VA: 0x2C1F454 Slot: 70
	public override void OnVoiceNoTextDetected(string errorKey) { }

	// RVA: 0x2C1F5D4 Offset: 0x2C1F5D4 VA: 0x2C1F5D4 Slot: 71
	public override void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error) { }

	// RVA: 0x2C1F6F8 Offset: 0x2C1F6F8 VA: 0x2C1F6F8
	public void .ctor() { }

	// RVA: 0x2C1F764 Offset: 0x2C1F764 VA: 0x2C1F764
	private static void .cctor() { }

	// RVA: 0x2C1F7E4 Offset: 0x2C1F7E4 VA: 0x2C1F7E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C1F7EC Offset: 0x2C1F7EC VA: 0x2C1F7EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
