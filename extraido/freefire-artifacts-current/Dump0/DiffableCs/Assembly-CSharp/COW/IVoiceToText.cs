// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IVoiceToText // TypeDefIndex: 14349
{

	// Methods

	//  Slot: 0
	public abstract void OnVoiceRecordingStart();

	//  Slot: 1
	public abstract void OnVoiceRecordingProgress(float currentLength, float maxLength);

	//  Slot: 2
	public abstract void OnVoiceRecordingFinish();

	//  Slot: 3
	public abstract void OnVoiceTextResult(string recognizedText);

	//  Slot: 4
	public abstract void OnVoiceContentWarning(string recognizedText, string errorKey);

	//  Slot: 5
	public abstract void OnVoiceNoTextDetected(string errorKey);

	//  Slot: 6
	public abstract void OnVoiceError(VoiceToTextComponent.EVoiceToTextError error);

	//  Slot: 7
	public abstract Coroutine StartCoroutine(IEnumerator routine);

	//  Slot: 8
	public abstract void StopCoroutine(Coroutine routine);
}
