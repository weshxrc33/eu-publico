// Dll : mscorlib.dll
// Namespace: System.Buffers
internal sealed class TlsOverPerCoreLockedStacksArrayPool<T> : ArrayPool<T> // TypeDefIndex: 41420
{

	// Fields
	private readonly int[] _bucketArraySizes; // 0x0
	private readonly TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<T>[] _buckets; // 0x0
	[ThreadStatic]
	private static T[][] t_tlsBuckets; // 0xFFFFFFFF
	private int _callbackCreated; // 0x0
	private static readonly bool s_trimBuffers; // 0x0
	private static readonly ConditionalWeakTable<T[][], object> s_allTlsBuckets; // 0x0

	// Properties
	private int Id { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86143FC Offset: 0x86143FC VA: 0x86143FC
	|-TlsOverPerCoreLockedStacksArrayPool<byte>..ctor
	|
	|-RVA: 0x86162FC Offset: 0x86162FC VA: 0x86162FC
	|-TlsOverPerCoreLockedStacksArrayPool<char>..ctor
	|
	|-RVA: 0x86181FC Offset: 0x86181FC VA: 0x86181FC
	|-TlsOverPerCoreLockedStacksArrayPool<int>..ctor
	|
	|-RVA: 0x861A0FC Offset: 0x861A0FC VA: 0x861A0FC
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<T> CreatePerCoreLockedStacks(int bucketIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8614608 Offset: 0x8614608 VA: 0x8614608
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.CreatePerCoreLockedStacks
	|
	|-RVA: 0x8616508 Offset: 0x8616508 VA: 0x8616508
	|-TlsOverPerCoreLockedStacksArrayPool<char>.CreatePerCoreLockedStacks
	|
	|-RVA: 0x8618408 Offset: 0x8618408 VA: 0x8618408
	|-TlsOverPerCoreLockedStacksArrayPool<int>.CreatePerCoreLockedStacks
	|
	|-RVA: 0x861A31C Offset: 0x861A31C VA: 0x861A31C
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.CreatePerCoreLockedStacks
	*/

	// RVA: -1 Offset: -1
	private int get_Id() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86146FC Offset: 0x86146FC VA: 0x86146FC
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.get_Id
	|
	|-RVA: 0x86165FC Offset: 0x86165FC VA: 0x86165FC
	|-TlsOverPerCoreLockedStacksArrayPool<char>.get_Id
	|
	|-RVA: 0x86184FC Offset: 0x86184FC VA: 0x86184FC
	|-TlsOverPerCoreLockedStacksArrayPool<int>.get_Id
	|
	|-RVA: 0x861A42C Offset: 0x861A42C VA: 0x861A42C
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.get_Id
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override T[] Rent(int minimumLength) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8614738 Offset: 0x8614738 VA: 0x8614738
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.Rent
	|
	|-RVA: 0x8616638 Offset: 0x8616638 VA: 0x8616638
	|-TlsOverPerCoreLockedStacksArrayPool<char>.Rent
	|
	|-RVA: 0x8618538 Offset: 0x8618538 VA: 0x8618538
	|-TlsOverPerCoreLockedStacksArrayPool<int>.Rent
	|
	|-RVA: 0x861A468 Offset: 0x861A468 VA: 0x861A468
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.Rent
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override void Return(T[] array, bool clearArray = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8614C00 Offset: 0x8614C00 VA: 0x8614C00
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.Return
	|
	|-RVA: 0x8616B00 Offset: 0x8616B00 VA: 0x8616B00
	|-TlsOverPerCoreLockedStacksArrayPool<char>.Return
	|
	|-RVA: 0x8618A00 Offset: 0x8618A00 VA: 0x8618A00
	|-TlsOverPerCoreLockedStacksArrayPool<int>.Return
	|
	|-RVA: 0x861A9E4 Offset: 0x861A9E4 VA: 0x861A9E4
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.Return
	*/

	// RVA: -1 Offset: -1
	public bool Trim() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86152EC Offset: 0x86152EC VA: 0x86152EC
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.Trim
	|
	|-RVA: 0x86171EC Offset: 0x86171EC VA: 0x86171EC
	|-TlsOverPerCoreLockedStacksArrayPool<char>.Trim
	|
	|-RVA: 0x86190EC Offset: 0x86190EC VA: 0x86190EC
	|-TlsOverPerCoreLockedStacksArrayPool<int>.Trim
	|
	|-RVA: 0x861B1BC Offset: 0x861B1BC VA: 0x861B1BC
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.Trim
	*/

	// RVA: -1 Offset: -1
	private static bool Gen2GcCallbackFunc(object target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8615DE8 Offset: 0x8615DE8 VA: 0x8615DE8
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.Gen2GcCallbackFunc
	|
	|-RVA: 0x8617CE8 Offset: 0x8617CE8 VA: 0x8617CE8
	|-TlsOverPerCoreLockedStacksArrayPool<char>.Gen2GcCallbackFunc
	|
	|-RVA: 0x8619BE8 Offset: 0x8619BE8 VA: 0x8619BE8
	|-TlsOverPerCoreLockedStacksArrayPool<int>.Gen2GcCallbackFunc
	|
	|-RVA: 0x861BD68 Offset: 0x861BD68 VA: 0x861BD68
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.Gen2GcCallbackFunc
	*/

	// RVA: -1 Offset: -1
	private static TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> GetMemoryPressure() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8615F40 Offset: 0x8615F40 VA: 0x8615F40
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.GetMemoryPressure
	|
	|-RVA: 0x8617E40 Offset: 0x8617E40 VA: 0x8617E40
	|-TlsOverPerCoreLockedStacksArrayPool<char>.GetMemoryPressure
	|
	|-RVA: 0x8619D40 Offset: 0x8619D40 VA: 0x8619D40
	|-TlsOverPerCoreLockedStacksArrayPool<int>.GetMemoryPressure
	|
	|-RVA: 0x861BF1C Offset: 0x861BF1C VA: 0x861BF1C
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.GetMemoryPressure
	*/

	// RVA: -1 Offset: -1
	private static bool GetTrimBuffers() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8616004 Offset: 0x8616004 VA: 0x8616004
	|-TlsOverPerCoreLockedStacksArrayPool<byte>.GetTrimBuffers
	|
	|-RVA: 0x8617F04 Offset: 0x8617F04 VA: 0x8617F04
	|-TlsOverPerCoreLockedStacksArrayPool<char>.GetTrimBuffers
	|
	|-RVA: 0x8619E04 Offset: 0x8619E04 VA: 0x8619E04
	|-TlsOverPerCoreLockedStacksArrayPool<int>.GetTrimBuffers
	|
	|-RVA: 0x861BFE0 Offset: 0x861BFE0 VA: 0x861BFE0
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>.GetTrimBuffers
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861600C Offset: 0x861600C VA: 0x861600C
	|-TlsOverPerCoreLockedStacksArrayPool<byte>..cctor
	|
	|-RVA: 0x8617F0C Offset: 0x8617F0C VA: 0x8617F0C
	|-TlsOverPerCoreLockedStacksArrayPool<char>..cctor
	|
	|-RVA: 0x8619E0C Offset: 0x8619E0C VA: 0x8619E0C
	|-TlsOverPerCoreLockedStacksArrayPool<int>..cctor
	|
	|-RVA: 0x861BFE8 Offset: 0x861BFE8 VA: 0x861BFE8
	|-TlsOverPerCoreLockedStacksArrayPool<__Il2CppFullySharedGenericType>..cctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private enum MemoryPressure<T> // TypeDefIndex: 41417
{

	// Fields
	public int value__; // 0x0
	public const TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> Low = 0;
	public const TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> Medium = 1;
	public const TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> High = 2;
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class PerCoreLockedStacks<T> // TypeDefIndex: 41418
{

	// Fields
	private readonly TlsOverPerCoreLockedStacksArrayPool.LockedStack<T>[] _perCoreStacks; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B1C68 Offset: 0x84B1C68 VA: 0x84B1C68
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<byte>..ctor
	|
	|-RVA: 0x84B21E0 Offset: 0x84B21E0 VA: 0x84B21E0
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<char>..ctor
	|
	|-RVA: 0x84B2758 Offset: 0x84B2758 VA: 0x84B2758
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<int>..ctor
	|
	|-RVA: 0x84B2CD0 Offset: 0x84B2CD0 VA: 0x84B2CD0
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void TryPush(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B1E54 Offset: 0x84B1E54 VA: 0x84B1E54
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<byte>.TryPush
	|
	|-RVA: 0x84B23CC Offset: 0x84B23CC VA: 0x84B23CC
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<char>.TryPush
	|
	|-RVA: 0x84B2944 Offset: 0x84B2944 VA: 0x84B2944
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<int>.TryPush
	|
	|-RVA: 0x84B2ED0 Offset: 0x84B2ED0 VA: 0x84B2ED0
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<__Il2CppFullySharedGenericType>.TryPush
	*/

	// RVA: -1 Offset: -1
	public T[] TryPop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B1F74 Offset: 0x84B1F74 VA: 0x84B1F74
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<byte>.TryPop
	|
	|-RVA: 0x84B24EC Offset: 0x84B24EC VA: 0x84B24EC
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<char>.TryPop
	|
	|-RVA: 0x84B2A64 Offset: 0x84B2A64 VA: 0x84B2A64
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<int>.TryPop
	|
	|-RVA: 0x84B301C Offset: 0x84B301C VA: 0x84B301C
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<__Il2CppFullySharedGenericType>.TryPop
	*/

	// RVA: -1 Offset: -1
	public bool Trim(uint tickCount, int id, TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> pressure, int[] bucketSizes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B20F0 Offset: 0x84B20F0 VA: 0x84B20F0
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<byte>.Trim
	|
	|-RVA: 0x84B2668 Offset: 0x84B2668 VA: 0x84B2668
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<char>.Trim
	|
	|-RVA: 0x84B2BE0 Offset: 0x84B2BE0 VA: 0x84B2BE0
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<int>.Trim
	|
	|-RVA: 0x84B3164 Offset: 0x84B3164 VA: 0x84B3164
	|-TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<__Il2CppFullySharedGenericType>.Trim
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class LockedStack<T> // TypeDefIndex: 41419
{

	// Fields
	private readonly T[][] _arrays; // 0x0
	private int _count; // 0x0
	private uint _firstStackItemMS; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public bool TryPush(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411698 Offset: 0x8411698 VA: 0x8411698
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<byte>.TryPush
	|
	|-RVA: 0x8411B9C Offset: 0x8411B9C VA: 0x8411B9C
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<char>.TryPush
	|
	|-RVA: 0x84120A0 Offset: 0x84120A0 VA: 0x84120A0
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<int>.TryPush
	|
	|-RVA: 0x84125A4 Offset: 0x84125A4 VA: 0x84125A4
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<__Il2CppFullySharedGenericType>.TryPush
	*/

	// RVA: -1 Offset: -1
	public T[] TryPop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411814 Offset: 0x8411814 VA: 0x8411814
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<byte>.TryPop
	|
	|-RVA: 0x8411D18 Offset: 0x8411D18 VA: 0x8411D18
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<char>.TryPop
	|
	|-RVA: 0x841221C Offset: 0x841221C VA: 0x841221C
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<int>.TryPop
	|
	|-RVA: 0x8412744 Offset: 0x8412744 VA: 0x8412744
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<__Il2CppFullySharedGenericType>.TryPop
	*/

	// RVA: -1 Offset: -1
	public void Trim(uint tickCount, int id, TlsOverPerCoreLockedStacksArrayPool.MemoryPressure<T> pressure, int bucketSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411890 Offset: 0x8411890 VA: 0x8411890
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<byte>.Trim
	|
	|-RVA: 0x8411D94 Offset: 0x8411D94 VA: 0x8411D94
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<char>.Trim
	|
	|-RVA: 0x8412298 Offset: 0x8412298 VA: 0x8412298
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<int>.Trim
	|
	|-RVA: 0x84127C0 Offset: 0x84127C0 VA: 0x84127C0
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<__Il2CppFullySharedGenericType>.Trim
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411B30 Offset: 0x8411B30 VA: 0x8411B30
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<byte>..ctor
	|
	|-RVA: 0x8412034 Offset: 0x8412034 VA: 0x8412034
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<char>..ctor
	|
	|-RVA: 0x8412538 Offset: 0x8412538 VA: 0x8412538
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<int>..ctor
	|
	|-RVA: 0x8412B18 Offset: 0x8412B18 VA: 0x8412B18
	|-TlsOverPerCoreLockedStacksArrayPool.LockedStack<__Il2CppFullySharedGenericType>..ctor
	*/
}
