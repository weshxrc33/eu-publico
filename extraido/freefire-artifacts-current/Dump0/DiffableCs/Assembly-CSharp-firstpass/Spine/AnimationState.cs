// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class AnimationState // TypeDefIndex: 41863
{

	// Fields
	private static readonly Animation EmptyAnimation; // 0x0
	internal const int Subsequent = 0;
	internal const int First = 1;
	internal const int HoldSubsequent = 2;
	internal const int HoldFirst = 3;
	internal const int HoldMix = 4;
	internal const int Setup = 1;
	internal const int Current = 2;
	protected AnimationStateData data; // 0x10
	private readonly ExposedList<TrackEntry> tracks; // 0x18
	private readonly ExposedList<Event> events; // 0x20
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Start; // 0x28
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Interrupt; // 0x30
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate End; // 0x38
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Dispose; // 0x40
	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Complete; // 0x48
	[CompilerGenerated]
	private AnimationState.TrackEntryEventDelegate Event; // 0x50
	private readonly EventQueue queue; // 0x58
	private readonly HashSet<int> propertyIDs; // 0x60
	private bool animationsChanged; // 0x68
	private float timeScale; // 0x6C
	private int unkeyedState; // 0x70
	private readonly Pool<TrackEntry> trackEntryPool; // 0x78

	// Properties
	public float TimeScale { get; set; }
	public AnimationStateData Data { get; set; }
	public ExposedList<TrackEntry> Tracks { get; }

	// Methods

	// RVA: 0x140C19C Offset: 0x140C19C VA: 0x140C19C
	internal void OnStart(TrackEntry entry) { }

	// RVA: 0x140C1B8 Offset: 0x140C1B8 VA: 0x140C1B8
	internal void OnInterrupt(TrackEntry entry) { }

	// RVA: 0x140C1D4 Offset: 0x140C1D4 VA: 0x140C1D4
	internal void OnEnd(TrackEntry entry) { }

	// RVA: 0x140C1F0 Offset: 0x140C1F0 VA: 0x140C1F0
	internal void OnDispose(TrackEntry entry) { }

	// RVA: 0x140C20C Offset: 0x140C20C VA: 0x140C20C
	internal void OnComplete(TrackEntry entry) { }

	// RVA: 0x140C228 Offset: 0x140C228 VA: 0x140C228
	internal void OnEvent(TrackEntry entry, Event e) { }

	[CompilerGenerated]
	// RVA: 0x140C244 Offset: 0x140C244 VA: 0x140C244
	public void add_Start(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C2E8 Offset: 0x140C2E8 VA: 0x140C2E8
	public void remove_Start(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C38C Offset: 0x140C38C VA: 0x140C38C
	public void add_Interrupt(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C430 Offset: 0x140C430 VA: 0x140C430
	public void remove_Interrupt(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C4D4 Offset: 0x140C4D4 VA: 0x140C4D4
	public void add_End(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C578 Offset: 0x140C578 VA: 0x140C578
	public void remove_End(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C61C Offset: 0x140C61C VA: 0x140C61C
	public void add_Dispose(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C6C0 Offset: 0x140C6C0 VA: 0x140C6C0
	public void remove_Dispose(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C764 Offset: 0x140C764 VA: 0x140C764
	public void add_Complete(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C808 Offset: 0x140C808 VA: 0x140C808
	public void remove_Complete(AnimationState.TrackEntryDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C8AC Offset: 0x140C8AC VA: 0x140C8AC
	public void add_Event(AnimationState.TrackEntryEventDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x140C950 Offset: 0x140C950 VA: 0x140C950
	public void remove_Event(AnimationState.TrackEntryEventDelegate value) { }

	// RVA: 0x140C9F4 Offset: 0x140C9F4 VA: 0x140C9F4
	public void AssignEventSubscribersFrom(AnimationState src) { }

	// RVA: 0x140CA7C Offset: 0x140CA7C VA: 0x140CA7C
	public void .ctor(AnimationStateData data) { }

	// RVA: 0x140CE58 Offset: 0x140CE58 VA: 0x140CE58
	public void Update(float delta) { }

	// RVA: 0x140D520 Offset: 0x140D520 VA: 0x140D520
	private bool UpdateMixingFrom(TrackEntry to, float delta) { }

	// RVA: 0x140D92C Offset: 0x140D92C VA: 0x140D92C
	public bool Apply(Skeleton skeleton) { }

	// RVA: 0x140F2F8 Offset: 0x140F2F8 VA: 0x140F2F8
	public bool ApplyEventTimelinesOnly(Skeleton skeleton) { }

	// RVA: 0x140E188 Offset: 0x140E188 VA: 0x140E188
	private float ApplyMixingFrom(TrackEntry to, Skeleton skeleton, MixBlend blend) { }

	// RVA: 0x140F678 Offset: 0x140F678 VA: 0x140F678
	private float ApplyMixingFromEventTimelinesOnly(TrackEntry to, Skeleton skeleton) { }

	// RVA: 0x140E994 Offset: 0x140E994 VA: 0x140E994
	private void ApplyAttachmentTimeline(AttachmentTimeline timeline, Skeleton skeleton, float time, MixBlend blend, bool attachments) { }

	// RVA: 0x140F978 Offset: 0x140F978 VA: 0x140F978
	private void SetAttachment(Skeleton skeleton, Slot slot, string attachmentName, bool attachments) { }

	// RVA: 0x140EB88 Offset: 0x140EB88 VA: 0x140EB88
	private static void ApplyRotateTimeline(RotateTimeline timeline, Skeleton skeleton, float time, float alpha, MixBlend blend, float[] timelinesRotation, int i, bool firstFrame) { }

	// RVA: 0x140F15C Offset: 0x140F15C VA: 0x140F15C
	private void QueueEvents(TrackEntry entry, float animationTime) { }

	// RVA: 0x140FC20 Offset: 0x140FC20 VA: 0x140FC20
	public void ClearTracks() { }

	// RVA: 0x140FCD4 Offset: 0x140FCD4 VA: 0x140FCD4
	public void ClearTrack(int trackIndex) { }

	// RVA: 0x140D198 Offset: 0x140D198 VA: 0x140D198
	private void SetCurrent(int index, TrackEntry current, bool interrupt) { }

	// RVA: 0x14100EC Offset: 0x14100EC VA: 0x14100EC
	public TrackEntry SetAnimation(int trackIndex, string animationName, bool loop) { }

	// RVA: 0x14101B8 Offset: 0x14101B8 VA: 0x14101B8
	public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop) { }

	// RVA: 0x141050C Offset: 0x141050C VA: 0x141050C
	public TrackEntry AddAnimation(int trackIndex, string animationName, bool loop, float delay) { }

	// RVA: 0x14105E8 Offset: 0x14105E8 VA: 0x14105E8
	public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay) { }

	// RVA: 0x1410850 Offset: 0x1410850 VA: 0x1410850
	public TrackEntry SetEmptyAnimation(int trackIndex, float mixDuration) { }

	// RVA: 0x14108E8 Offset: 0x14108E8 VA: 0x14108E8
	public TrackEntry AddEmptyAnimation(int trackIndex, float mixDuration, float delay) { }

	// RVA: 0x1410994 Offset: 0x1410994 VA: 0x1410994
	public void SetEmptyAnimations(float mixDuration) { }

	// RVA: 0x140FE20 Offset: 0x140FE20 VA: 0x140FE20
	private TrackEntry ExpandToIndex(int index) { }

	// RVA: 0x14103FC Offset: 0x14103FC VA: 0x14103FC
	private TrackEntry NewTrackEntry(int trackIndex, Animation animation, bool loop, TrackEntry last) { }

	// RVA: 0x140D4C4 Offset: 0x140D4C4 VA: 0x140D4C4
	private void DisposeNext(TrackEntry entry) { }

	// RVA: 0x140E090 Offset: 0x140E090 VA: 0x140E090
	private void AnimationsChanged() { }

	// RVA: 0x1410BB4 Offset: 0x1410BB4 VA: 0x1410BB4
	private void ComputeHold(TrackEntry entry) { }

	// RVA: 0x1411254 Offset: 0x1411254 VA: 0x1411254
	public TrackEntry GetCurrent(int trackIndex) { }

	// RVA: 0x14112A8 Offset: 0x14112A8 VA: 0x14112A8
	public float get_TimeScale() { }

	// RVA: 0x14112B0 Offset: 0x14112B0 VA: 0x14112B0
	public void set_TimeScale(float value) { }

	// RVA: 0x14112B8 Offset: 0x14112B8 VA: 0x14112B8
	public AnimationStateData get_Data() { }

	// RVA: 0x14112C0 Offset: 0x14112C0 VA: 0x14112C0
	public void set_Data(AnimationStateData value) { }

	// RVA: 0x1411338 Offset: 0x1411338 VA: 0x1411338
	public ExposedList<TrackEntry> get_Tracks() { }

	// RVA: 0x1411340 Offset: 0x1411340 VA: 0x1411340 Slot: 3
	public override string ToString() { }

	// RVA: 0x14114E8 Offset: 0x14114E8 VA: 0x14114E8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x14115C8 Offset: 0x14115C8 VA: 0x14115C8
	private void <.ctor>b__44_0() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class TrackEntryDelegate : MulticastDelegate // TypeDefIndex: 41861
{

	// Methods

	// RVA: 0x141184C Offset: 0x141184C VA: 0x141184C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1411970 Offset: 0x1411970 VA: 0x1411970 Slot: 13
	public virtual void Invoke(TrackEntry trackEntry);

	// RVA: 0x1411984 Offset: 0x1411984 VA: 0x1411984 Slot: 14
	public virtual IAsyncResult BeginInvoke(TrackEntry trackEntry, AsyncCallback callback, object object);

	// RVA: 0x14119D4 Offset: 0x14119D4 VA: 0x14119D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class TrackEntryEventDelegate : MulticastDelegate // TypeDefIndex: 41862
{

	// Methods

	// RVA: 0x1411C8C Offset: 0x1411C8C VA: 0x1411C8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1411DA0 Offset: 0x1411DA0 VA: 0x1411DA0 Slot: 13
	public virtual void Invoke(TrackEntry trackEntry, Event e);

	// RVA: 0x1411DB4 Offset: 0x1411DB4 VA: 0x1411DB4 Slot: 14
	public virtual IAsyncResult BeginInvoke(TrackEntry trackEntry, Event e, AsyncCallback callback, object object);

	// RVA: 0x1411E10 Offset: 0x1411E10 VA: 0x1411E10 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
