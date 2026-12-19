// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIGachaFeatureAnimSoundChanger : MonoBehaviour // TypeDefIndex: 488
{

	// Fields
	public string SoundResName; // 0x20
	public const string OldResName = "SOUND_UI_MOTION_GACHAFEATURE";
	public const string NewResName = "SOUND_UI_GACHA_REWARD_BIG";
	public const string NewRedResName = "SOUND_UI_GACHA_REWARD_BIG_RED";
	private int m_PlayingTicket; // 0x28

	// Methods

	// RVA: 0x3F9DE14 Offset: 0x3F9DE14 VA: 0x3F9DE14
	public void SetNewFeature(bool isGacha, bool isRed) { }

	// RVA: 0x3F9DEB8 Offset: 0x3F9DEB8 VA: 0x3F9DEB8
	public void SetPlayingTicket(int ticket) { }

	// RVA: 0x3F9DEC0 Offset: 0x3F9DEC0 VA: 0x3F9DEC0
	public void StopSound() { }

	// RVA: 0x3F9DF40 Offset: 0x3F9DF40 VA: 0x3F9DF40
	public void .ctor() { }
}
