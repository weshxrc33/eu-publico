// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public interface IFFMagicVoiceMgrCallback // TypeDefIndex: 1353
{

	// Methods

	//  Slot: 0
	public abstract void onEvent(FFMagicVoiceEvent evt, FFMagicVoiceErrorCode errorCode, string param);

	//  Slot: 1
	public abstract void onGetVipInfo(FFMagicVoiceErrorCode errorCode, FFMagicVoiceVipInfo vipInfo);
}
