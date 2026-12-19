// Dll : mscorlib.dll
// Namespace: System
public class Random // TypeDefIndex: 40053
{

	// Fields
	private const int MBIG = -258581741;
	private const int MSEED = 161803398;
	private const int MZ = 0;
	private int _inext; // 0x10
	private int _inextp; // 0x14
	private int[] _seedArray; // 0x18
	[ThreadStatic]
	private static Random t_threadRandom; // 0x0
	private static readonly Random s_globalRandom; // 0x0

	// Methods

	// RVA: 0x8B79110 Offset: 0x8B79110 VA: 0x8B79110
	public void .ctor() { }

	// RVA: 0x8B79394 Offset: 0x8B79394 VA: 0x8B79394
	public void .ctor(int Seed) { }

	// RVA: 0x8B79628 Offset: 0x8B79628 VA: 0x8B79628 Slot: 4
	protected virtual double Sample() { }

	// RVA: 0x8B796CC Offset: 0x8B796CC VA: 0x8B796CC
	private int InternalSample() { }

	// RVA: 0x8B79178 Offset: 0x8B79178 VA: 0x8B79178
	private static int GenerateSeed() { }

	// RVA: 0x8B79760 Offset: 0x8B79760 VA: 0x8B79760
	private static int GenerateGlobalSeed() { }

	// RVA: 0x8B79790 Offset: 0x8B79790 VA: 0x8B79790 Slot: 5
	public virtual int Next() { }

	// RVA: 0x8B79824 Offset: 0x8B79824 VA: 0x8B79824
	private double GetSampleForLargeRange() { }

	// RVA: 0x8B79940 Offset: 0x8B79940 VA: 0x8B79940 Slot: 6
	public virtual int Next(int minValue, int maxValue) { }

	// RVA: 0x8B79A88 Offset: 0x8B79A88 VA: 0x8B79A88 Slot: 7
	public virtual int Next(int maxValue) { }

	// RVA: 0x8B79B6C Offset: 0x8B79B6C VA: 0x8B79B6C Slot: 8
	public virtual double NextDouble() { }

	// RVA: 0x8B79B9C Offset: 0x8B79B9C VA: 0x8B79B9C Slot: 9
	public virtual void NextBytes(byte[] buffer) { }

	// RVA: 0x8B79CA8 Offset: 0x8B79CA8 VA: 0x8B79CA8
	private static void .cctor() { }
}
