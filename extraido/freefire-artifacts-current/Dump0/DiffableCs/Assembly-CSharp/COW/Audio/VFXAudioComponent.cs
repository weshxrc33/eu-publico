// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[AddComponentMenu("GAudio/VFXAudioComponent")]
public class VFXAudioComponent : GAudioEmitterBase // TypeDefIndex: 32680
{

	// Fields
	public VFXAudioComponent.PlaySoundType PlayType; // 0x38
	public VFXAudioComponent.PlaySoundScene PlayScene; // 0x3C
	[Header("***SourceResID be written into when 3DShot and 3DLoop***")]
	public string SourceResID; // 0x40
	[Obsolete]
	public string ClipResID; // 0x48
	public bool IsAsyncPlay; // 0x50
	[Tooltip("If set to false, sound will not move along with VFX game object")]
	public bool stopOnDisable; // 0x51
	private ResourceID m_SourceResID; // 0x54
	private uint m_LoopPlayingID; // 0x58
	private AudioPlaybackParams_Unity m_PlayParam; // 0x60
	private uint m_EmoteSoundPlayingID; // 0x68

	// Methods

	// RVA: 0x56D32E4 Offset: 0x56D32E4 VA: 0x56D32E4 Slot: 4
	protected override void Awake() { }

	// RVA: 0x56D34F8 Offset: 0x56D34F8 VA: 0x56D34F8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x56D36DC Offset: 0x56D36DC VA: 0x56D36DC Slot: 6
	public override void PlaySound() { }

	// RVA: 0x56D3C00 Offset: 0x56D3C00 VA: 0x56D3C00
	private uint PlaySound3D() { }

	// RVA: 0x56D3A50 Offset: 0x56D3A50 VA: 0x56D3A50
	private bool CanPlaySoundByScene() { }

	// RVA: 0x56D35D4 Offset: 0x56D35D4 VA: 0x56D35D4
	private void StopSound() { }

	// RVA: 0x56D3D44 Offset: 0x56D3D44 VA: 0x56D3D44
	public void .ctor() { }

	// RVA: 0x56D3D54 Offset: 0x56D3D54 VA: 0x56D3D54
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x56D3D58 Offset: 0x56D3D58 VA: 0x56D3D58
	public void <>iFixBaseProxy_OnDisable() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PlaySoundType // TypeDefIndex: 32678
{

	// Fields
	public int value__; // 0x0
	public const VFXAudioComponent.PlaySoundType SoundType_OneShot = 0;
	public const VFXAudioComponent.PlaySoundType SoundType_3DShot = 1;
	public const VFXAudioComponent.PlaySoundType SoundType_2DLoop = 2;
	public const VFXAudioComponent.PlaySoundType SoundType_3DLoop = 3;
	public const VFXAudioComponent.PlaySoundType SoundType_Emote = 4;
	public const VFXAudioComponent.PlaySoundType SoundType_EmoteLoop = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PlaySoundScene // TypeDefIndex: 32679
{

	// Fields
	public int value__; // 0x0
	public const VFXAudioComponent.PlaySoundScene SoundScene_All = 0;
	public const VFXAudioComponent.PlaySoundScene SoundScene_FrontEnd = 1;
	public const VFXAudioComponent.PlaySoundScene SoundScene_Ingame = 2;
}
