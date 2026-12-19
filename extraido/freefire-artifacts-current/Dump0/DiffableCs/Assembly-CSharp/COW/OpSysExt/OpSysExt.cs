// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public abstract class OpSysExt // TypeDefIndex: 32408
{

	// Fields
	public Action<string, object[]> OnLog; // 0x10
	public int LogLevel; // 0x18

	// Methods

	// RVA: 0x55ED834 Offset: 0x55ED834 VA: 0x55ED834
	protected void Log(int level, string format, object[] args) { }

	// RVA: 0x55F4520 Offset: 0x55F4520 VA: 0x55F4520
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class Pool<K, V> // TypeDefIndex: 32400
{

	// Fields
	protected K _Key; // 0x0
	protected Dictionary<K, V> _Pool; // 0x0
	protected Func<Dictionary<K, V>, K, V, K> _KeyGen; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Func<Dictionary<K, V>, K, V, K> keyGen) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3CB8 Offset: 0x84B3CB8 VA: 0x84B3CB8
	|-OpSysExt.Pool<long, object>..ctor
	|
	|-RVA: 0x84B45B0 Offset: 0x84B45B0 VA: 0x84B45B0
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public K Save(V value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3D90 Offset: 0x84B3D90 VA: 0x84B3D90
	|-OpSysExt.Pool<long, object>.Save
	|
	|-RVA: 0x84B4738 Offset: 0x84B4738 VA: 0x84B4738
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Save
	*/

	// RVA: -1 Offset: -1
	public bool Has(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3F0C Offset: 0x84B3F0C VA: 0x84B3F0C
	|-OpSysExt.Pool<long, object>.Has
	|
	|-RVA: 0x84B4CD4 Offset: 0x84B4CD4 VA: 0x84B4CD4
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Has
	*/

	// RVA: -1 Offset: -1
	public V Get(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B4034 Offset: 0x84B4034 VA: 0x84B4034
	|-OpSysExt.Pool<long, object>.Get
	|
	|-RVA: 0x84B4F9C Offset: 0x84B4F9C VA: 0x84B4F9C
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Get
	*/

	// RVA: -1 Offset: -1
	public bool TryGet(K id, out V result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B4164 Offset: 0x84B4164 VA: 0x84B4164
	|-OpSysExt.Pool<long, object>.TryGet
	|
	|-RVA: 0x84B5328 Offset: 0x84B5328 VA: 0x84B5328
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGet
	*/

	// RVA: -1 Offset: -1
	public V Take(K id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B4294 Offset: 0x84B4294 VA: 0x84B4294
	|-OpSysExt.Pool<long, object>.Take
	|
	|-RVA: 0x84B5600 Offset: 0x84B5600 VA: 0x84B5600
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Take
	*/

	// RVA: -1 Offset: -1
	public bool TryTake(K id, out V result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B441C Offset: 0x84B441C VA: 0x84B441C
	|-OpSysExt.Pool<long, object>.TryTake
	|
	|-RVA: 0x84B5AD4 Offset: 0x84B5AD4 VA: 0x84B5AD4
	|-OpSysExt.Pool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryTake
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class LongSeqPool<T> : OpSysExt.Pool<long, T> // TypeDefIndex: 32402
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8413104 Offset: 0x8413104 VA: 0x8413104
	|-OpSysExt.LongSeqPool<object>..ctor
	|
	|-RVA: 0x8413438 Offset: 0x8413438 VA: 0x8413438
	|-OpSysExt.LongSeqPool<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<T> // TypeDefIndex: 32401
{

	// Fields
	public static readonly OpSysExt.LongSeqPool.<>c<T> <>9; // 0x0
	public static Func<Dictionary<long, T>, long, T, long> <>9__0_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2EE5C Offset: 0x7B2EE5C VA: 0x7B2EE5C
	|-OpSysExt.LongSeqPool.<>c<object>..cctor
	|
	|-RVA: 0x7B3073C Offset: 0x7B3073C VA: 0x7B3073C
	|-OpSysExt.LongSeqPool.<>c<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2F02C Offset: 0x7B2F02C VA: 0x7B2F02C
	|-OpSysExt.LongSeqPool.<>c<object>..ctor
	|
	|-RVA: 0x7B30970 Offset: 0x7B30970 VA: 0x7B30970
	|-OpSysExt.LongSeqPool.<>c<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal long <.ctor>b__0_0(Dictionary<long, T> dict, long key, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2F034 Offset: 0x7B2F034 VA: 0x7B2F034
	|-OpSysExt.LongSeqPool.<>c<object>.<.ctor>b__0_0
	|
	|-RVA: 0x7B30978 Offset: 0x7B30978 VA: 0x7B30978
	|-OpSysExt.LongSeqPool.<>c<__Il2CppFullySharedGenericType>.<.ctor>b__0_0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class GuidPool<T> : OpSysExt.Pool<string, T> // TypeDefIndex: 32404
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB950 Offset: 0x80CB950 VA: 0x80CB950
	|-OpSysExt.GuidPool<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<T> // TypeDefIndex: 32403
{

	// Fields
	public static readonly OpSysExt.GuidPool.<>c<T> <>9; // 0x0
	public static Func<Dictionary<string, T>, string, T, string> <>9__0_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30114 Offset: 0x7B30114 VA: 0x7B30114
	|-OpSysExt.GuidPool.<>c<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30348 Offset: 0x7B30348 VA: 0x7B30348
	|-OpSysExt.GuidPool.<>c<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal string <.ctor>b__0_0(Dictionary<string, T> dict, string key, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30350 Offset: 0x7B30350 VA: 0x7B30350
	|-OpSysExt.GuidPool.<>c<__Il2CppFullySharedGenericType>.<.ctor>b__0_0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class HashCodePool<T> : OpSysExt.Pool<int, T> // TypeDefIndex: 32406
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CC378 Offset: 0x80CC378 VA: 0x80CC378
	|-OpSysExt.HashCodePool<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<T> // TypeDefIndex: 32405
{

	// Fields
	public static readonly OpSysExt.HashCodePool.<>c<T> <>9; // 0x0
	public static Func<Dictionary<int, T>, int, T, int> <>9__0_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30380 Offset: 0x7B30380 VA: 0x7B30380
	|-OpSysExt.HashCodePool.<>c<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B305B4 Offset: 0x7B305B4 VA: 0x7B305B4
	|-OpSysExt.HashCodePool.<>c<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int <.ctor>b__0_0(Dictionary<int, T> dict, int key, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B305BC Offset: 0x7B305BC VA: 0x7B305BC
	|-OpSysExt.HashCodePool.<>c<__Il2CppFullySharedGenericType>.<.ctor>b__0_0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LogLevels // TypeDefIndex: 32407
{

	// Fields
	public const int NONE = 0;
	public const int ERROR = 1;
	public const int WARNING = 2;
	public const int INFO = 3;
	public const int DEBUG = 5;

	// Methods

	// RVA: 0x55F4530 Offset: 0x55F4530 VA: 0x55F4530
	public void .ctor() { }
}
