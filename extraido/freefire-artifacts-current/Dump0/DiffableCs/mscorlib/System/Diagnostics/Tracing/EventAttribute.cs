// Dll : mscorlib.dll
// Namespace: System.Diagnostics.Tracing
[Usage]
public sealed class EventAttribute : Attribute // TypeDefIndex: 41298
{

	// Fields
	[CompilerGenerated]
	private int <EventId>k__BackingField; // 0x10
	[CompilerGenerated]
	private EventLevel <Level>k__BackingField; // 0x14

	// Properties
	private int EventId { set; }
	public EventLevel Level { set; }

	// Methods

	// RVA: 0x8B2A9D4 Offset: 0x8B2A9D4 VA: 0x8B2A9D4
	public void .ctor(int eventId) { }

	[CompilerGenerated]
	// RVA: 0x8B2AA00 Offset: 0x8B2AA00 VA: 0x8B2AA00
	private void set_EventId(int value) { }

	[CompilerGenerated]
	// RVA: 0x8B2AA08 Offset: 0x8B2AA08 VA: 0x8B2AA08
	public void set_Level(EventLevel value) { }
}
