// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
internal class EventQueue // TypeDefIndex: 41867
{

	// Fields
	private readonly List<EventQueue.EventQueueEntry> eventQueueEntries; // 0x10
	internal bool drainDisabled; // 0x18
	private readonly AnimationState state; // 0x20
	private readonly Pool<TrackEntry> trackEntryPool; // 0x28
	[CompilerGenerated]
	private Action AnimationsChanged; // 0x30

	// Methods

	[CompilerGenerated]
	// RVA: 0x1412AC0 Offset: 0x1412AC0 VA: 0x1412AC0
	internal void add_AnimationsChanged(Action value) { }

	[CompilerGenerated]
	// RVA: 0x1412B64 Offset: 0x1412B64 VA: 0x1412B64
	internal void remove_AnimationsChanged(Action value) { }

	// RVA: 0x140CD10 Offset: 0x140CD10 VA: 0x140CD10
	internal void .ctor(AnimationState state, Action HandleAnimationsChanged, Pool<TrackEntry> trackEntryPool) { }

	// RVA: 0x140FFC8 Offset: 0x140FFC8 VA: 0x140FFC8
	internal void Start(TrackEntry entry) { }

	// RVA: 0x140FEC8 Offset: 0x140FEC8 VA: 0x140FEC8
	internal void Interrupt(TrackEntry entry) { }

	// RVA: 0x140D3A0 Offset: 0x140D3A0 VA: 0x140D3A0
	internal void End(TrackEntry entry) { }

	// RVA: 0x1410AB4 Offset: 0x1410AB4 VA: 0x1410AB4
	internal void Dispose(TrackEntry entry) { }

	// RVA: 0x140FB20 Offset: 0x140FB20 VA: 0x140FB20
	internal void Complete(TrackEntry entry) { }

	// RVA: 0x140FA10 Offset: 0x140FA10 VA: 0x140FA10
	internal void Event(TrackEntry entry, Event e) { }

	// RVA: 0x140D64C Offset: 0x140D64C VA: 0x140D64C
	internal void Drain() { }

	// RVA: 0x1412C08 Offset: 0x1412C08 VA: 0x1412C08
	internal void Clear() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class EventQueueEntry // TypeDefIndex: 41865
{

	// Fields
	public EventQueue.EventType type; // 0x10
	public TrackEntry entry; // 0x18
	public Event e; // 0x20

	// Methods

	// RVA: 0x1412C7C Offset: 0x1412C7C VA: 0x1412C7C
	public void .ctor(EventQueue.EventType eventType, TrackEntry trackEntry, Event e) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private enum EventType // TypeDefIndex: 41866
{

	// Fields
	public int value__; // 0x0
	public const EventQueue.EventType Start = 0;
	public const EventQueue.EventType Interrupt = 1;
	public const EventQueue.EventType End = 2;
	public const EventQueue.EventType Dispose = 3;
	public const EventQueue.EventType Complete = 4;
	public const EventQueue.EventType Event = 5;
}
