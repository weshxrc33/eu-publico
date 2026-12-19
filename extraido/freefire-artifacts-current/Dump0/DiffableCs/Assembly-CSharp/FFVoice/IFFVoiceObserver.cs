// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public interface IFFVoiceObserver // TypeDefIndex: 1369
{

	// Methods

	//  Slot: 0
	public abstract void OnEvent(int event_id, int errorCode, string channelID, string param);

	//  Slot: 1
	public abstract void OnMemberChange(string strParam);

	//  Slot: 2
	public abstract bool GetEnableGameVoiceEngineCallbackMessageV2();
}
