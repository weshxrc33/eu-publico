// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IChannelEventListener // TypeDefIndex: 14346
{

	// Methods

	//  Slot: 0
	public abstract void OnMemberEvent(MemberEvent memberEvent);

	//  Slot: 1
	public abstract void OnKickOff(BaseResult error);

	//  Slot: 2
	public abstract void OnStartReconnect();

	//  Slot: 3
	public abstract void OnReconnectResult(ReconnectResult result);

	//  Slot: 4
	public abstract void OnSpeakingStateChanged(bool isSpeaking);

	//  Slot: 5
	public abstract void OnChannelError(BaseResult error);

	//  Slot: 6
	public abstract void OnChannelPauseResult(BaseResult result);

	//  Slot: 7
	public abstract void OnChannelResumeResult(BaseResult result);

	//  Slot: 8
	public abstract void OnReportAudioSuccess(string reportedId);
}
