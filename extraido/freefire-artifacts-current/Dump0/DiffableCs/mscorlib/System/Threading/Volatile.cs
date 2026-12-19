// Dll : mscorlib.dll
// Namespace: System.Threading
public static class Volatile // TypeDefIndex: 40336
{

	// Methods

	[Intrinsic]
	// RVA: 0x8BFC694 Offset: 0x8BFC694 VA: 0x8BFC694
	public static int Read(ref int location) { }

	[Intrinsic]
	// RVA: 0x8BFC6B8 Offset: 0x8BFC6B8 VA: 0x8BFC6B8
	public static void Write(ref int location, int value) { }

	[Intrinsic]
	// RVA: -1 Offset: -1
	public static T Read<T>(ref T location) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F895C Offset: 0x79F895C VA: 0x79F895C
	|-Volatile.Read<object>
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	public static void Write<T>(ref T location, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F8980 Offset: 0x79F8980 VA: 0x79F8980
	|-Volatile.Write<object>
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private struct VolatileInt32 // TypeDefIndex: 40334
{

	// Fields
	public int Value; // 0x0
}

// Dll : mscorlib.dll
// Namespace: 
private struct VolatileObject // TypeDefIndex: 40335
{

	// Fields
	public object Value; // 0x0
}
