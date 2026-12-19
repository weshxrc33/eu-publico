// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal abstract class RuntimeElement : IInterval // TypeDefIndex: 43634
{

	// Fields
	[CompilerGenerated]
	private int <intervalBit>k__BackingField; // 0x10

	// Properties
	public abstract long intervalStart { get; }
	public abstract long intervalEnd { get; }
	public int intervalBit { get; set; }
	public abstract bool enable { set; }

	// Methods

	//  Slot: 6
	public abstract long get_intervalStart();

	//  Slot: 7
	public abstract long get_intervalEnd();

	[CompilerGenerated]
	// RVA: 0x8CF957C Offset: 0x8CF957C VA: 0x8CF957C
	public int get_intervalBit() { }

	[CompilerGenerated]
	// RVA: 0x8CF9584 Offset: 0x8CF9584 VA: 0x8CF9584
	public void set_intervalBit(int value) { }

	//  Slot: 8
	public abstract void set_enable(bool value);

	//  Slot: 9
	public abstract void EvaluateAt(double localTime, FrameData frameData);

	//  Slot: 10
	public abstract void DisableAt(double localTime, double rootDuration, FrameData frameData);

	// RVA: 0x8CF8904 Offset: 0x8CF8904 VA: 0x8CF8904
	protected void .ctor() { }
}
