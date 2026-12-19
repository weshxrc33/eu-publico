// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class AudioEmitterManager : AudioSubSystem, ISoundInstanceOwner // TypeDefIndex: 39524
{

	// Fields
	[CompilerGenerated]
	private GameObject <GlobalEmitterRoot>k__BackingField; // 0x10
	[CompilerGenerated]
	private GameObject <MusicEmitter>k__BackingField; // 0x18
	private static uint s_PlayingID; // 0x0
	public const uint INVALID_PLAYING_ID = 0;
	protected readonly Dictionary<uint, SoundInstance> m_RunningSoundInstances; // 0x20

	// Properties
	public GameObject GlobalEmitterRoot { get; set; }
	public GameObject MusicEmitter { get; set; }

	// Methods

	// RVA: 0x7323008 Offset: 0x7323008 VA: 0x7323008 Slot: 4
	public override void OnInit() { }

	// RVA: 0x7323038 Offset: 0x7323038 VA: 0x7323038 Slot: 7
	public override void OnCleanUp() { }

	[CompilerGenerated]
	// RVA: 0x73231E0 Offset: 0x73231E0 VA: 0x73231E0
	public GameObject get_GlobalEmitterRoot() { }

	[CompilerGenerated]
	// RVA: 0x73231E8 Offset: 0x73231E8 VA: 0x73231E8
	protected void set_GlobalEmitterRoot(GameObject value) { }

	[CompilerGenerated]
	// RVA: 0x73231F0 Offset: 0x73231F0 VA: 0x73231F0
	public GameObject get_MusicEmitter() { }

	[CompilerGenerated]
	// RVA: 0x73231F8 Offset: 0x73231F8 VA: 0x73231F8
	protected void set_MusicEmitter(GameObject value) { }

	//  Slot: 9
	protected abstract void CreateGlobalEmitters();

	// RVA: 0x732310C Offset: 0x732310C VA: 0x732310C
	private void RemoveGlobalEmitters() { }

	// RVA: 0x7323200 Offset: 0x7323200 VA: 0x7323200
	public static uint GetIncrementalPlayingID() { }

	//  Slot: 10
	public abstract bool IsPlaying(uint playingID);

	// RVA: 0x7323254 Offset: 0x7323254 VA: 0x7323254
	public SoundInstance GetSoundInstance(uint playingID) { }

	// RVA: 0x73232EC Offset: 0x73232EC VA: 0x73232EC Slot: 8
	public void OnSoundInstanceStopped(SoundInstance instance) { }

	// RVA: 0x7323354 Offset: 0x7323354 VA: 0x7323354
	public GameObject GetEmitterFromPlayingID(uint playingID) { }

	//  Slot: 11
	public abstract Vector3 GetListenerPosition();

	// RVA: 0x7323410 Offset: 0x7323410 VA: 0x7323410
	public float GetSquareDistanceToListener(Vector3 worldPos) { }

	// RVA: 0x7323480 Offset: 0x7323480 VA: 0x7323480
	protected void .ctor() { }
}
