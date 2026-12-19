// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class TrackEntry : Pool.IPoolable<TrackEntry> // TypeDefIndex: 41864
{

	// Fields
	internal Animation animation; // 0x10
	internal TrackEntry next; // 0x18
	internal TrackEntry mixingFrom; // 0x20
	internal TrackEntry mixingTo; // 0x28
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Start; // 0x30
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Interrupt; // 0x38
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate End; // 0x40
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Dispose; // 0x48
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Complete; // 0x50
	[CompilerGenerated]
	private AnimationState.TrackEntryEventDelegate Event; // 0x58
	internal int trackIndex; // 0x60
	internal bool loop; // 0x64
	internal bool holdPrevious; // 0x65
	internal float eventThreshold; // 0x68
	internal float attachmentThreshold; // 0x6C
	internal float drawOrderThreshold; // 0x70
	internal float animationStart; // 0x74
	internal float animationEnd; // 0x78
	internal float animationLast; // 0x7C
	internal float nextAnimationLast; // 0x80
	internal float delay; // 0x84
	internal float trackTime; // 0x88
	internal float trackLast; // 0x8C
	internal float nextTrackLast; // 0x90
	internal float trackEnd; // 0x94
	internal float timeScale; // 0x98
	internal float alpha; // 0x9C
	internal float mixTime; // 0xA0
	internal float mixDuration; // 0xA4
	internal float interruptAlpha; // 0xA8
	internal float totalAlpha; // 0xAC
	internal MixBlend mixBlend; // 0xB0
	internal readonly ExposedList<int> timelineMode; // 0xB8
	internal readonly ExposedList<TrackEntry> timelineHoldMix; // 0xC0
	internal readonly ExposedList<float> timelinesRotation; // 0xC8

	// Properties
	public int TrackIndex { get; }
	public Animation Animation { get; }
	public bool Loop { get; set; }
	public float Delay { get; set; }
	public float TrackTime { get; set; }
	public float TrackEnd { get; set; }
	public float AnimationStart { get; set; }
	public float AnimationEnd { get; set; }
	public float AnimationLast { get; set; }
	public float AnimationTime { get; }
	public float TimeScale { get; set; }
	public float Alpha { get; set; }
	public float EventThreshold { get; set; }
	public float AttachmentThreshold { get; set; }
	public float DrawOrderThreshold { get; set; }
	public TrackEntry Next { get; }
	public bool IsComplete { get; }
	public float MixTime { get; set; }
	public float MixDuration { get; set; }
	public MixBlend MixBlend { get; set; }
	public TrackEntry MixingFrom { get; }
	public TrackEntry MixingTo { get; }
	public bool HoldPrevious { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1411E1C Offset: 0x1411E1C VA: 0x1411E1C
	public void add_Start(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1411EC0 Offset: 0x1411EC0 VA: 0x1411EC0
	public void remove_Start(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1411F64 Offset: 0x1411F64 VA: 0x1411F64
	public void add_Interrupt(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1412008 Offset: 0x1412008 VA: 0x1412008
	public void remove_Interrupt(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x14120AC Offset: 0x14120AC VA: 0x14120AC
	public void add_End(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1412150 Offset: 0x1412150 VA: 0x1412150
	public void remove_End(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x14121F4 Offset: 0x14121F4 VA: 0x14121F4
	public void add_Dispose(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1412298 Offset: 0x1412298 VA: 0x1412298
	public void remove_Dispose(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x141233C Offset: 0x141233C VA: 0x141233C
	public void add_Complete(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x14123E0 Offset: 0x14123E0 VA: 0x14123E0
	public void remove_Complete(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1412484 Offset: 0x1412484 VA: 0x1412484
	public void add_Event(AnimationState.TrackEntryEventDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1412528 Offset: 0x1412528 VA: 0x1412528
	public void remove_Event(AnimationState.TrackEntryEventDelegate value) { }

	// RVA: 0x14125CC Offset: 0x14125CC VA: 0x14125CC
	internal void OnStart() { }

	// RVA: 0x14125EC Offset: 0x14125EC VA: 0x14125EC
	internal void OnInterrupt() { }

	// RVA: 0x141260C Offset: 0x141260C VA: 0x141260C
	internal void OnEnd() { }

	// RVA: 0x141262C Offset: 0x141262C VA: 0x141262C
	internal void OnDispose() { }

	// RVA: 0x141264C Offset: 0x141264C VA: 0x141264C
	internal void OnComplete() { }

	// RVA: 0x141266C Offset: 0x141266C VA: 0x141266C
	internal void OnEvent(Event e) { }

	// RVA: 0x1412690 Offset: 0x1412690 VA: 0x1412690 Slot: 4
	public void Reset() { }

	// RVA: 0x14127DC Offset: 0x14127DC VA: 0x14127DC
	public int get_TrackIndex() { }

	// RVA: 0x14127E4 Offset: 0x14127E4 VA: 0x14127E4
	public Animation get_Animation() { }

	// RVA: 0x14127EC Offset: 0x14127EC VA: 0x14127EC
	public bool get_Loop() { }

	// RVA: 0x14127F4 Offset: 0x14127F4 VA: 0x14127F4
	public void set_Loop(bool value) { }

	// RVA: 0x14127FC Offset: 0x14127FC VA: 0x14127FC
	public float get_Delay() { }

	// RVA: 0x1412804 Offset: 0x1412804 VA: 0x1412804
	public void set_Delay(float value) { }

	// RVA: 0x141280C Offset: 0x141280C VA: 0x141280C
	public float get_TrackTime() { }

	// RVA: 0x1412814 Offset: 0x1412814 VA: 0x1412814
	public void set_TrackTime(float value) { }

	// RVA: 0x141281C Offset: 0x141281C VA: 0x141281C
	public float get_TrackEnd() { }

	// RVA: 0x1412824 Offset: 0x1412824 VA: 0x1412824
	public void set_TrackEnd(float value) { }

	// RVA: 0x141282C Offset: 0x141282C VA: 0x141282C
	public float get_AnimationStart() { }

	// RVA: 0x1412834 Offset: 0x1412834 VA: 0x1412834
	public void set_AnimationStart(float value) { }

	// RVA: 0x141283C Offset: 0x141283C VA: 0x141283C
	public float get_AnimationEnd() { }

	// RVA: 0x1412844 Offset: 0x1412844 VA: 0x1412844
	public void set_AnimationEnd(float value) { }

	// RVA: 0x141284C Offset: 0x141284C VA: 0x141284C
	public float get_AnimationLast() { }

	// RVA: 0x1412854 Offset: 0x1412854 VA: 0x1412854
	public void set_AnimationLast(float value) { }

	// RVA: 0x140E8C0 Offset: 0x140E8C0 VA: 0x140E8C0
	public float get_AnimationTime() { }

	// RVA: 0x141285C Offset: 0x141285C VA: 0x141285C
	public float get_TimeScale() { }

	// RVA: 0x1412864 Offset: 0x1412864 VA: 0x1412864
	public void set_TimeScale(float value) { }

	// RVA: 0x141286C Offset: 0x141286C VA: 0x141286C
	public float get_Alpha() { }

	// RVA: 0x1412874 Offset: 0x1412874 VA: 0x1412874
	public void set_Alpha(float value) { }

	// RVA: 0x141287C Offset: 0x141287C VA: 0x141287C
	public float get_EventThreshold() { }

	// RVA: 0x1412884 Offset: 0x1412884 VA: 0x1412884
	public void set_EventThreshold(float value) { }

	// RVA: 0x141288C Offset: 0x141288C VA: 0x141288C
	public float get_AttachmentThreshold() { }

	// RVA: 0x1412894 Offset: 0x1412894 VA: 0x1412894
	public void set_AttachmentThreshold(float value) { }

	// RVA: 0x141289C Offset: 0x141289C VA: 0x141289C
	public float get_DrawOrderThreshold() { }

	// RVA: 0x14128A4 Offset: 0x14128A4 VA: 0x14128A4
	public void set_DrawOrderThreshold(float value) { }

	// RVA: 0x14128AC Offset: 0x14128AC VA: 0x14128AC
	public TrackEntry get_Next() { }

	// RVA: 0x14128B4 Offset: 0x14128B4 VA: 0x14128B4
	public bool get_IsComplete() { }

	// RVA: 0x14128CC Offset: 0x14128CC VA: 0x14128CC
	public float get_MixTime() { }

	// RVA: 0x14128D4 Offset: 0x14128D4 VA: 0x14128D4
	public void set_MixTime(float value) { }

	// RVA: 0x14128DC Offset: 0x14128DC VA: 0x14128DC
	public float get_MixDuration() { }

	// RVA: 0x14128E4 Offset: 0x14128E4 VA: 0x14128E4
	public void set_MixDuration(float value) { }

	// RVA: 0x14128EC Offset: 0x14128EC VA: 0x14128EC
	public MixBlend get_MixBlend() { }

	// RVA: 0x14128F4 Offset: 0x14128F4 VA: 0x14128F4
	public void set_MixBlend(MixBlend value) { }

	// RVA: 0x14128FC Offset: 0x14128FC VA: 0x14128FC
	public TrackEntry get_MixingFrom() { }

	// RVA: 0x1412904 Offset: 0x1412904 VA: 0x1412904
	public TrackEntry get_MixingTo() { }

	// RVA: 0x141290C Offset: 0x141290C VA: 0x141290C
	public bool get_HoldPrevious() { }

	// RVA: 0x1412914 Offset: 0x1412914 VA: 0x1412914
	public void set_HoldPrevious(bool value) { }

	// RVA: 0x141291C Offset: 0x141291C VA: 0x141291C Slot: 3
	public override string ToString() { }

	// RVA: 0x141297C Offset: 0x141297C VA: 0x141297C
	public void .ctor() { }
}
