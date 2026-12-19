// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public class FFMagicVoiceMgrApi // TypeDefIndex: 1346
{

	// Fields
	private static FFMagicVoiceMgrApi mInstance; // 0x0
	private IFFMagicVoiceMgrCallback callback; // 0x10

	// Methods

	// RVA: 0x1ECA314 Offset: 0x1ECA314 VA: 0x1ECA314
	public static FFMagicVoiceMgrApi GetInstance() { }

	// RVA: 0x1ECA3C0 Offset: 0x1ECA3C0 VA: 0x1ECA3C0
	public FFMagicVoiceErrorCode SetConfig(string strVoiceSvrDomain, string strDataReportSvrDomain) { }

	// RVA: 0x1ECA3C8 Offset: 0x1ECA3C8 VA: 0x1ECA3C8
	public void SetCallback(IFFMagicVoiceMgrCallback callback) { }

	// RVA: 0x1ECA3D0 Offset: 0x1ECA3D0 VA: 0x1ECA3D0
	public FFMagicVoiceErrorCode SetUserInfo(string strAppKey, string strAppSecret, string strUserId, string strToken, string strNickName, ulong ulTimestamp) { }

	// RVA: 0x1ECA4B8 Offset: 0x1ECA4B8 VA: 0x1ECA4B8
	public int GetSDKVersion() { }

	// RVA: 0x1ECA4C0 Offset: 0x1ECA4C0 VA: 0x1ECA4C0
	public bool IsVip() { }

	// RVA: 0x1ECA4C8 Offset: 0x1ECA4C8 VA: 0x1ECA4C8
	public FFMagicVoiceErrorCode GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x1ECA4D0 Offset: 0x1ECA4D0 VA: 0x1ECA4D0
	public FFMagicVoiceErrorCode SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x1ECA4D8 Offset: 0x1ECA4D8 VA: 0x1ECA4D8
	public FFMagicVoiceErrorCode ClearMagicVoiceInfo() { }

	// RVA: 0x1ECA4E0 Offset: 0x1ECA4E0 VA: 0x1ECA4E0
	public FFMagicVoiceErrorCode SetMagicVoiceAdjust(double dFS, double dSemitones) { }

	// RVA: 0x1ECA4E8 Offset: 0x1ECA4E8 VA: 0x1ECA4E8
	public bool GetMagicVoiceEffectEnabled() { }

	// RVA: 0x1ECA4F0 Offset: 0x1ECA4F0 VA: 0x1ECA4F0
	public FFMagicVoiceErrorCode UpdateMagicVoiceEffectInfoList() { }

	// RVA: 0x1ECA4F8 Offset: 0x1ECA4F8 VA: 0x1ECA4F8
	public FFMagicVoiceErrorCode GetPreviewEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x1ECA500 Offset: 0x1ECA500 VA: 0x1ECA500
	public FFMagicVoiceErrorCode SetPreviewMagicVoiceInfo(int effectId) { }

	// RVA: 0x1ECA508 Offset: 0x1ECA508 VA: 0x1ECA508
	public FFMagicVoiceErrorCode SetPreviewMagicVoiceAdjust(double dFS, double dSemitones) { }

	// RVA: 0x1ECA510 Offset: 0x1ECA510 VA: 0x1ECA510
	public FFMagicVoiceErrorCode StartPreviewMagicVoiceEffect() { }

	// RVA: 0x1ECA518 Offset: 0x1ECA518 VA: 0x1ECA518
	public FFMagicVoiceErrorCode StopPreviewMagicVoiceEffect() { }

	// RVA: 0x1ECA520 Offset: 0x1ECA520 VA: 0x1ECA520
	public FFMagicVoiceErrorCode SetDebug(bool isDebug) { }

	// RVA: 0x1ECA3B8 Offset: 0x1ECA3B8 VA: 0x1ECA3B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CallbackType // TypeDefIndex: 1345
{

	// Fields
	public int value__; // 0x0
	public const FFMagicVoiceMgrApi.CallbackType CALLBACK_TYPE_EVENT = 0;
	public const FFMagicVoiceMgrApi.CallbackType CALLBACK_TYPE_VIPINFO = 1;
}
