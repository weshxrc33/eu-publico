// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Extension]
public static class ParellelFor // TypeDefIndex: 38892
{

	// Methods

	[Extension]
	// RVA: -1 Offset: -1
	public static void ParellelForEach<T>(IEnumerable<T> collection, Action<T> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797B658 Offset: 0x797B658 VA: 0x797B658
	|-ParellelFor.ParellelForEach<uint>
	|
	|-RVA: 0x797BB9C Offset: 0x797BB9C VA: 0x797BB9C
	|-ParellelFor.ParellelForEach<__Il2CppFullySharedGenericType>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class WorkContext<T> // TypeDefIndex: 38890
{

	// Fields
	public T Item; // 0x0
	public Action<T> Function; // 0x0
	public int[] RemainingCount; // 0x0
	public ManualResetEvent DoneEvent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87B4894 Offset: 0x87B4894 VA: 0x87B4894
	|-ParellelFor.WorkContext<uint>..ctor
	|
	|-RVA: 0x87B489C Offset: 0x87B489C VA: 0x87B489C
	|-ParellelFor.WorkContext<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c__1<T> // TypeDefIndex: 38891
{

	// Fields
	public static readonly ParellelFor.<>c__1<T> <>9; // 0x0
	public static WaitCallback <>9__1_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B310E0 Offset: 0x7B310E0 VA: 0x7B310E0
	|-ParellelFor.<>c__1<uint>..cctor
	|
	|-RVA: 0x7B31548 Offset: 0x7B31548 VA: 0x7B31548
	|-ParellelFor.<>c__1<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B312B0 Offset: 0x7B312B0 VA: 0x7B312B0
	|-ParellelFor.<>c__1<uint>..ctor
	|
	|-RVA: 0x7B3177C Offset: 0x7B3177C VA: 0x7B3177C
	|-ParellelFor.<>c__1<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <ParellelForEach>b__1_0(object state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B312B8 Offset: 0x7B312B8 VA: 0x7B312B8
	|-ParellelFor.<>c__1<uint>.<ParellelForEach>b__1_0
	|
	|-RVA: 0x7B31784 Offset: 0x7B31784 VA: 0x7B31784
	|-ParellelFor.<>c__1<__Il2CppFullySharedGenericType>.<ParellelForEach>b__1_0
	*/
}
