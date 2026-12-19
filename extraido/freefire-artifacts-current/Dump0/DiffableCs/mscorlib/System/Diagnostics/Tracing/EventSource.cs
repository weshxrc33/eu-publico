// Dll : mscorlib.dll
// Namespace: System.Diagnostics.Tracing
public class EventSource : IDisposable // TypeDefIndex: 41300
{

	// Fields
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x10

	// Properties
	private string Name { set; }

	// Methods

	// RVA: 0x8B2AA10 Offset: 0x8B2AA10 VA: 0x8B2AA10
	protected void .ctor() { }

	// RVA: 0x8B2AA78 Offset: 0x8B2AA78 VA: 0x8B2AA78
	public void .ctor(string eventSourceName) { }

	// RVA: 0x8B2AAAC Offset: 0x8B2AAAC VA: 0x8B2AAAC
	internal void .ctor(Guid eventSourceGuid, string eventSourceName) { }

	// RVA: 0x8B2AAE0 Offset: 0x8B2AAE0 VA: 0x8B2AAE0 Slot: 1
	protected override void Finalize() { }

	[CompilerGenerated]
	// RVA: 0x8B2AB8C Offset: 0x8B2AB8C VA: 0x8B2AB8C
	private void set_Name(string value) { }

	// RVA: 0x8B2AB94 Offset: 0x8B2AB94 VA: 0x8B2AB94
	public bool IsEnabled() { }

	// RVA: 0x8B2AB9C Offset: 0x8B2AB9C VA: 0x8B2AB9C
	public bool IsEnabled(EventLevel level, EventKeywords keywords) { }

	// RVA: 0x8B2ABA4 Offset: 0x8B2ABA4 VA: 0x8B2ABA4 Slot: 4
	public void Dispose() { }

	// RVA: 0x8B2AC3C Offset: 0x8B2AC3C VA: 0x8B2AC3C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8B2AC40 Offset: 0x8B2AC40 VA: 0x8B2AC40
	protected void WriteEvent(int eventId, int arg1) { }

	// RVA: 0x8B2AD18 Offset: 0x8B2AD18 VA: 0x8B2AD18
	protected void WriteEvent(int eventId, int arg1, int arg2) { }

	// RVA: 0x8B2AE40 Offset: 0x8B2AE40 VA: 0x8B2AE40
	protected void WriteEvent(int eventId, int arg1, int arg2, int arg3) { }

	// RVA: 0x8B2AD14 Offset: 0x8B2AD14 VA: 0x8B2AD14
	protected void WriteEvent(int eventId, object[] args) { }

	[CLSCompliant(false)]
	// RVA: 0x8B2AFB4 Offset: 0x8B2AFB4 VA: 0x8B2AFB4
	protected void WriteEventCore(int eventId, int eventDataCount, EventSource.EventData* data) { }
}

// Dll : mscorlib.dll
// Namespace: 
protected internal struct EventData // TypeDefIndex: 41299
{

	// Fields
	[CompilerGenerated]
	private IntPtr <DataPointer>k__BackingField; // 0x0
	[CompilerGenerated]
	private int <Size>k__BackingField; // 0x8
	[CompilerGenerated]
	private int <Reserved>k__BackingField; // 0xC

	// Properties
	public IntPtr DataPointer { set; }
	public int Size { set; }
	internal int Reserved { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8B2AFB8 Offset: 0x8B2AFB8 VA: 0x8B2AFB8
	public void set_DataPointer(IntPtr value) { }

	[CompilerGenerated]
	// RVA: 0x8B2AFC8 Offset: 0x8B2AFC8 VA: 0x8B2AFC8
	public void set_Size(int value) { }

	[CompilerGenerated]
	// RVA: 0x8B2AFD8 Offset: 0x8B2AFD8 VA: 0x8B2AFD8
	internal void set_Reserved(int value) { }
}
