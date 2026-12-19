// Dll : Assembly-CSharp.dll
// Namespace: COW
internal interface IAvatarVoice // TypeDefIndex: 14638
{

	// Methods

	//  Slot: 0
	public abstract bool PlayAvatarVoiceShot(uint avatarID, AvatarVoice_Trigger_Type triggerType, string language = "", bool random = false, Action audioEndCB);

	//  Slot: 1
	public abstract void StopAvatarVoiceShot();
}
