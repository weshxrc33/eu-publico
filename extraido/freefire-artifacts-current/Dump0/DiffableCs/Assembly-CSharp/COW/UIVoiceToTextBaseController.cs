// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIVoiceToTextBaseController : UIBaseController, IVoiceToText // TypeDefIndex: 14355
{

	// Fields
	private VoiceToTextComponent m_VoiceToTextComponent; // 0xB0

	// Properties
	protected VoiceToTextComponent VoiceToText { get; }

	// Methods

	// RVA: 0x15B7E30 Offset: 0x15B7E30 VA: 0x15B7E30
	protected VoiceToTextComponent get_VoiceToText() { }

	// RVA: 0x15B7E88 Offset: 0x15B7E88 VA: 0x15B7E88
	protected void InitVoiceToText() { }

	// RVA: 0x15B8190 Offset: 0x15B8190 VA: 0x15B8190 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x15B8014 Offset: 0x15B8014 VA: 0x15B8014
	private void RegisterVoiceToTextEvents() { }

	// RVA: 0x15B821C Offset: 0x15B821C VA: 0x15B821C
	private void UnregisterVoiceToTextEvents() { }

	// RVA: 0x15B8398 Offset: 0x15B8398 VA: 0x15B8398
	private void OnGameVoiceChannelPausedEvent(bool isSuccess) { }

	// RVA: 0x15B840C Offset: 0x15B840C VA: 0x15B840C
	private void OnApplicationPauseEvent(bool isPause) { }

	//  Slot: 65
	public abstract void OnVoiceRecordingStart();

	//  Slot: 66
	public abstract void OnVoiceRecordingProgress(float currentLength, float maxLength);

	//  Slot: 67
	public abstract void OnVoiceRecordingFinish();

	//  Slot: 68
	public abstract void OnVoiceTextResult(string recognizedText);

	//  Slot: 69
	public abstract void OnVoiceContentWarning(string recognizedText, string errorKey);

	//  Slot: 70
	public abstract void OnVoiceNoTextDetected(string errorKey);

	//  Slot: 71
	public abstract void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error);

	// RVA: 0x15B8480 Offset: 0x15B8480 VA: 0x15B8480 Slot: 63
	private Coroutine COW.IVoiceToText.StartCoroutine(IEnumerator routine) { }

	// RVA: 0x15B84E8 Offset: 0x15B84E8 VA: 0x15B84E8 Slot: 64
	private void COW.IVoiceToText.StopCoroutine(Coroutine routine) { }

	// RVA: 0x15B8560 Offset: 0x15B8560 VA: 0x15B8560
	protected void .ctor() { }

	// RVA: 0x15B85E8 Offset: 0x15B85E8 VA: 0x15B85E8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
