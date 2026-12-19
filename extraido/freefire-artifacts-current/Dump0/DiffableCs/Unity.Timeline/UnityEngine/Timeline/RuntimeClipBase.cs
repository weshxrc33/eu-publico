// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal abstract class RuntimeClipBase : RuntimeElement // TypeDefIndex: 43633
{

	// Properties
	public abstract double start { get; }
	public abstract double duration { get; }
	public override long intervalStart { get; }
	public override long intervalEnd { get; }

	// Methods

	//  Slot: 11
	public abstract double get_start();

	//  Slot: 12
	public abstract double get_duration();

	// RVA: 0x8CF942C Offset: 0x8CF942C VA: 0x8CF942C Slot: 6
	public override long get_intervalStart() { }

	// RVA: 0x8CF94C4 Offset: 0x8CF94C4 VA: 0x8CF94C4 Slot: 7
	public override long get_intervalEnd() { }

	// RVA: 0x8CF8BEC Offset: 0x8CF8BEC VA: 0x8CF8BEC
	protected void .ctor() { }
}
