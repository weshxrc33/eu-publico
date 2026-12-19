// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class SoundInstance // TypeDefIndex: 39538
{

	// Fields
	public HashSet<ISoundInstanceOwner> Owners; // 0x10
	public ResourceID SoundID; // 0x18
	public uint PlayingID; // 0x1C
	public float PlayStartTime; // 0x20
	public bool ManuallyStopped; // 0x24
	public bool AutoUnload; // 0x25
	public AudioManager.AudioEndCallBack EndCallback; // 0x28
	[CompilerGenerated]
	private bool <IsPaused>k__BackingField; // 0x30
	[CompilerGenerated]
	private GameObject <Emitter>k__BackingField; // 0x38

	// Properties
	public abstract bool IsPlaying { get; }
	public bool IsPaused { get; set; }
	public virtual GameObject Emitter { get; set; }
	public Vector3 WorldPos { get; }

	// Methods

	//  Slot: 4
	public abstract bool get_IsPlaying();

	[CompilerGenerated]
	// RVA: 0x732C800 Offset: 0x732C800 VA: 0x732C800
	public bool get_IsPaused() { }

	[CompilerGenerated]
	// RVA: 0x732C808 Offset: 0x732C808 VA: 0x732C808
	private void set_IsPaused(bool value) { }

	[CompilerGenerated]
	// RVA: 0x732C810 Offset: 0x732C810 VA: 0x732C810 Slot: 5
	public virtual GameObject get_Emitter() { }

	[CompilerGenerated]
	// RVA: 0x732C818 Offset: 0x732C818 VA: 0x732C818 Slot: 6
	public virtual void set_Emitter(GameObject value) { }

	// RVA: 0x731EAB8 Offset: 0x731EAB8 VA: 0x731EAB8
	public Vector3 get_WorldPos() { }

	//  Slot: 7
	public abstract void SeekByTime(float time);

	//  Slot: 8
	public abstract void SeekByPercent(float percent);

	// RVA: 0x732C820 Offset: 0x732C820 VA: 0x732C820 Slot: 9
	public virtual void Pause(bool paused) { }

	//  Slot: 10
	public abstract void Break();

	// RVA: 0x732C828 Offset: 0x732C828 VA: 0x732C828 Slot: 11
	public virtual void Stop(float fadeOutTime = 0) { }

	// RVA: 0x732C834 Offset: 0x732C834 VA: 0x732C834 Slot: 12
	public virtual void OnEndedOrStopped() { }

	// RVA: 0x732C888 Offset: 0x732C888 VA: 0x732C888 Slot: 13
	public virtual void Reset() { }

	// RVA: 0x732CB00 Offset: 0x732CB00 VA: 0x732CB00
	protected void .ctor() { }
}
