// Dll : mscorlib.dll
// Namespace: System.Threading
public struct SpinWait // TypeDefIndex: 40268
{

	// Fields
	internal static readonly int SpinCountforSpinBeforeWait; // 0x0
	private int _count; // 0x0

	// Properties
	public int Count { get; }
	public bool NextSpinWillYield { get; }

	// Methods

	// RVA: 0x8BE96E8 Offset: 0x8BE96E8 VA: 0x8BE96E8
	public int get_Count() { }

	// RVA: 0x8BE96F8 Offset: 0x8BE96F8 VA: 0x8BE96F8
	public bool get_NextSpinWillYield() { }

	// RVA: 0x8BE95C4 Offset: 0x8BE95C4 VA: 0x8BE95C4
	public void SpinOnce() { }

	// RVA: 0x8BE9020 Offset: 0x8BE9020 VA: 0x8BE9020
	public void SpinOnce(int sleep1Threshold) { }

	// RVA: 0x8BE9830 Offset: 0x8BE9830 VA: 0x8BE9830
	private void SpinOnceCore(int sleep1Threshold) { }

	// RVA: 0x8BE9A98 Offset: 0x8BE9A98 VA: 0x8BE9A98
	private static void .cctor() { }
}
