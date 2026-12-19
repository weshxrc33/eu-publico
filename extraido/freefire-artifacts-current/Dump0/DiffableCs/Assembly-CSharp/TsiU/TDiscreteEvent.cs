// Dll : Assembly-CSharp.dll
// Namespace: TsiU
internal class TDiscreteEvent // TypeDefIndex: 2586
{

	// Fields
	[CompilerGenerated]
	private TTimeAbs <TriggeredTime>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Priority>k__BackingField; // 0x18
	[CompilerGenerated]
	private TDiscreteEvent.DiscreteEventAction <EventAction>k__BackingField; // 0x20

	// Properties
	internal TTimeAbs TriggeredTime { get; set; }
	internal int Priority { get; set; }
	internal TDiscreteEvent.DiscreteEventAction EventAction { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x241CA00 Offset: 0x241CA00 VA: 0x241CA00
	internal TTimeAbs get_TriggeredTime() { }

	[CompilerGenerated]
	// RVA: 0x241CA08 Offset: 0x241CA08 VA: 0x241CA08
	internal void set_TriggeredTime(TTimeAbs value) { }

	[CompilerGenerated]
	// RVA: 0x241CA10 Offset: 0x241CA10 VA: 0x241CA10
	internal int get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x241CA18 Offset: 0x241CA18 VA: 0x241CA18
	internal void set_Priority(int value) { }

	[CompilerGenerated]
	// RVA: 0x241CA20 Offset: 0x241CA20 VA: 0x241CA20
	internal TDiscreteEvent.DiscreteEventAction get_EventAction() { }

	[CompilerGenerated]
	// RVA: 0x241CA28 Offset: 0x241CA28 VA: 0x241CA28
	internal void set_EventAction(TDiscreteEvent.DiscreteEventAction value) { }

	// RVA: 0x241CA30 Offset: 0x241CA30 VA: 0x241CA30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class DiscreteEventAction : MulticastDelegate // TypeDefIndex: 2585
{

	// Methods

	// RVA: 0x241CCC4 Offset: 0x241CCC4 VA: 0x241CCC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x241CDE8 Offset: 0x241CDE8 VA: 0x241CDE8 Slot: 13
	public virtual int Invoke(TAny workingData);

	// RVA: 0x241CDFC Offset: 0x241CDFC VA: 0x241CDFC Slot: 14
	public virtual IAsyncResult BeginInvoke(TAny workingData, AsyncCallback callback, object object);

	// RVA: 0x241CE4C Offset: 0x241CE4C VA: 0x241CE4C Slot: 15
	public virtual int EndInvoke(IAsyncResult result);
}
