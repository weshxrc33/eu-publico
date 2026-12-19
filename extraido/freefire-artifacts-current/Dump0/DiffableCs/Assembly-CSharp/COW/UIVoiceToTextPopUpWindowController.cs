// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIVoiceToTextPopUpWindowController : UIPopupWindowController, IVoiceToText // TypeDefIndex: 14357
{

	// Fields
	private VoiceToTextComponent m_VoiceToTextComponent; // 0xF0

	// Properties
	protected VoiceToTextComponent VoiceToText { get; }

	// Methods

	// RVA: 0x15B8D80 Offset: 0x15B8D80 VA: 0x15B8D80
	protected VoiceToTextComponent get_VoiceToText() { }

	// RVA: 0x15B8DD8 Offset: 0x15B8DD8 VA: 0x15B8DD8
	protected void InitVoiceToText() { }

	// RVA: 0x15B910C Offset: 0x15B910C VA: 0x15B910C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x15B8F64 Offset: 0x15B8F64 VA: 0x15B8F64
	private void RegisterVoiceToTextEvents() { }

	// RVA: 0x15B9190 Offset: 0x15B9190 VA: 0x15B9190
	private void UnregisterVoiceToTextEvents() { }

	// RVA: 0x15B9338 Offset: 0x15B9338 VA: 0x15B9338
	private void OnGameVoiceChannelPausedEvent(bool isSuccess) { }

	// RVA: 0x15B93AC Offset: 0x15B93AC VA: 0x15B93AC
	private void OnApplicationPauseEvent(bool isPause) { }

	//  Slot: 87
	public abstract void OnVoiceRecordingStart();

	//  Slot: 88
	public abstract void OnVoiceRecordingProgress(float currentLength, float maxLength);

	//  Slot: 89
	public abstract void OnVoiceRecordingFinish();

	//  Slot: 90
	public abstract void OnVoiceTextResult(string recognizedText);

	//  Slot: 91
	public abstract void OnVoiceContentWarning(string recognizedText, string errorKey);

	//  Slot: 92
	public abstract void OnVoiceNoTextDetected(string errorKey);

	//  Slot: 93
	public abstract void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error);

	// RVA: 0x15B9420 Offset: 0x15B9420 VA: 0x15B9420 Slot: 85
	private Coroutine COW.IVoiceToText.StartCoroutine(IEnumerator routine) { }

	// RVA: 0x15B9488 Offset: 0x15B9488 VA: 0x15B9488 Slot: 86
	private void COW.IVoiceToText.StopCoroutine(Coroutine routine) { }

	// RVA: 0x15B9500 Offset: 0x15B9500 VA: 0x15B9500
	protected void .ctor() { }

	// RVA: 0x15B9508 Offset: 0x15B9508 VA: 0x15B9508
	public void <>iFixBaseProxy_OnUIClose() { }
}
