// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIVoiceToTextNavigationController : UIBaseNavigationController, IVoiceToText // TypeDefIndex: 14356
{

	// Fields
	private VoiceToTextComponent m_VoiceToTextComponent; // 0xD0

	// Properties
	protected VoiceToTextComponent VoiceToText { get; }

	// Methods

	// RVA: 0x15B85F0 Offset: 0x15B85F0 VA: 0x15B85F0
	protected VoiceToTextComponent get_VoiceToText() { }

	// RVA: 0x15B8648 Offset: 0x15B8648 VA: 0x15B8648
	protected void InitVoiceToText() { }

	// RVA: 0x15B897C Offset: 0x15B897C VA: 0x15B897C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x15B87D4 Offset: 0x15B87D4 VA: 0x15B87D4
	private void RegisterVoiceToTextEvents() { }

	// RVA: 0x15B8A00 Offset: 0x15B8A00 VA: 0x15B8A00
	private void UnregisterVoiceToTextEvents() { }

	// RVA: 0x15B8BA8 Offset: 0x15B8BA8 VA: 0x15B8BA8
	private void OnGameVoiceChannelPausedEvent(bool isSuccess) { }

	// RVA: 0x15B8C1C Offset: 0x15B8C1C VA: 0x15B8C1C
	private void OnApplicationPauseEvent(bool isPause) { }

	//  Slot: 72
	public abstract void OnVoiceRecordingStart();

	//  Slot: 73
	public abstract void OnVoiceRecordingProgress(float currentLength, float maxLength);

	//  Slot: 74
	public abstract void OnVoiceRecordingFinish();

	//  Slot: 75
	public abstract void OnVoiceTextResult(string recognizedText);

	//  Slot: 76
	public abstract void OnVoiceContentWarning(string recognizedText, string errorKey);

	//  Slot: 77
	public abstract void OnVoiceNoTextDetected(string errorKey);

	//  Slot: 78
	public abstract void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error);

	// RVA: 0x15B8C90 Offset: 0x15B8C90 VA: 0x15B8C90 Slot: 70
	private Coroutine COW.IVoiceToText.StartCoroutine(IEnumerator routine) { }

	// RVA: 0x15B8CF8 Offset: 0x15B8CF8 VA: 0x15B8CF8 Slot: 71
	private void COW.IVoiceToText.StopCoroutine(Coroutine routine) { }

	// RVA: 0x15B8D70 Offset: 0x15B8D70 VA: 0x15B8D70
	protected void .ctor() { }

	// RVA: 0x15B8D78 Offset: 0x15B8D78 VA: 0x15B8D78
	public void <>iFixBaseProxy_OnUIClose() { }
}
