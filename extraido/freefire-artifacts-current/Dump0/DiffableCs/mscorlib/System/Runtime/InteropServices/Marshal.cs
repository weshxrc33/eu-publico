// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
public static class Marshal // TypeDefIndex: 40864
{

	// Fields
	public static readonly int SystemMaxDBCSCharSize; // 0x0
	public static readonly int SystemDefaultCharSize; // 0x4
	internal static Dictionary<ValueTuple<Type, string>, ICustomMarshaler> MarshalerInstanceCache; // 0x8
	internal static readonly object MarshalerInstanceCacheLock; // 0x10

	// Methods

	[ReliabilityContract]
	// RVA: 0x8A59BA0 Offset: 0x8A59BA0 VA: 0x8A59BA0
	public static IntPtr AllocHGlobal(IntPtr cb) { }

	[ReliabilityContract]
	// RVA: 0x8A59BA4 Offset: 0x8A59BA4 VA: 0x8A59BA4
	public static IntPtr AllocHGlobal(int cb) { }

	// RVA: 0x8A59C40 Offset: 0x8A59C40 VA: 0x8A59C40
	private static void copy_to_unmanaged_fixed(Array source, int startIndex, IntPtr destination, int length, void* fixed_source_element) { }

	// RVA: 0x8A59C44 Offset: 0x8A59C44 VA: 0x8A59C44
	private static bool skip_fixed(Array array, int startIndex) { }

	// RVA: 0x8A59C8C Offset: 0x8A59C8C VA: 0x8A59C8C
	internal static void copy_to_unmanaged(byte[] source, int startIndex, IntPtr destination, int length) { }

	// RVA: 0x8A59DA0 Offset: 0x8A59DA0 VA: 0x8A59DA0
	public static void Copy(byte[] source, int startIndex, IntPtr destination, int length) { }

	// RVA: 0x8A59EB0 Offset: 0x8A59EB0 VA: 0x8A59EB0
	internal static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length) { }

	// RVA: 0x8A59F34 Offset: 0x8A59F34 VA: 0x8A59F34
	private static void copy_from_unmanaged_fixed(IntPtr source, int startIndex, Array destination, int length, void* fixed_destination_element) { }

	// RVA: 0x8A59F38 Offset: 0x8A59F38 VA: 0x8A59F38
	public static void Copy(IntPtr source, byte[] destination, int startIndex, int length) { }

	// RVA: 0x8A5A098 Offset: 0x8A5A098 VA: 0x8A5A098
	public static void Copy(IntPtr source, char[] destination, int startIndex, int length) { }

	// RVA: 0x8A5A1F8 Offset: 0x8A5A1F8 VA: 0x8A5A1F8
	public static void Copy(IntPtr source, int[] destination, int startIndex, int length) { }

	// RVA: 0x8A5A358 Offset: 0x8A5A358 VA: 0x8A5A358
	public static void FreeBSTR(IntPtr ptr) { }

	[ReliabilityContract]
	// RVA: 0x8A5A35C Offset: 0x8A5A35C VA: 0x8A5A35C
	public static void FreeHGlobal(IntPtr hglobal) { }

	// RVA: 0x8A5A360 Offset: 0x8A5A360 VA: 0x8A5A360
	public static int GetHRForException(Exception e) { }

	[ReliabilityContract]
	// RVA: 0x8A5A36C Offset: 0x8A5A36C VA: 0x8A5A36C
	public static int GetLastWin32Error() { }

	// RVA: 0x8A5A370 Offset: 0x8A5A370 VA: 0x8A5A370
	public static string PtrToStringAnsi(IntPtr ptr) { }

	// RVA: 0x8A5A374 Offset: 0x8A5A374 VA: 0x8A5A374
	public static string PtrToStringAuto(IntPtr ptr) { }

	// RVA: 0x8A5A458 Offset: 0x8A5A458 VA: 0x8A5A458
	public static string PtrToStringUni(IntPtr ptr) { }

	[ComVisible(true)]
	// RVA: 0x8A5A45C Offset: 0x8A5A45C VA: 0x8A5A45C
	public static object PtrToStructure(IntPtr ptr, Type structureType) { }

	// RVA: 0x8A5A460 Offset: 0x8A5A460 VA: 0x8A5A460
	public static byte ReadByte(IntPtr ptr, int ofs) { }

	// RVA: 0x8A5A488 Offset: 0x8A5A488 VA: 0x8A5A488
	public static short ReadInt16(IntPtr ptr, int ofs) { }

	[ReliabilityContract]
	// RVA: 0x8A5A4D8 Offset: 0x8A5A4D8 VA: 0x8A5A4D8
	public static int ReadInt32(IntPtr ptr) { }

	[ReliabilityContract]
	// RVA: 0x8A5A520 Offset: 0x8A5A520 VA: 0x8A5A520
	public static int ReadInt32(IntPtr ptr, int ofs) { }

	[ReliabilityContract]
	// RVA: 0x8A5A574 Offset: 0x8A5A574 VA: 0x8A5A574
	public static long ReadInt64(IntPtr ptr) { }

	// RVA: 0x8A5A5E8 Offset: 0x8A5A5E8 VA: 0x8A5A5E8
	public static int SizeOf(Type t) { }

	// RVA: -1 Offset: -1
	public static int SizeOf<T>(T structure) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7965B90 Offset: 0x7965B90 VA: 0x7965B90
	|-Marshal.SizeOf<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A5A5EC Offset: 0x8A5A5EC VA: 0x8A5A5EC
	private static IntPtr StringToHGlobalAnsi(char* s, int length) { }

	// RVA: 0x8A5A5F0 Offset: 0x8A5A5F0 VA: 0x8A5A5F0
	public static IntPtr StringToHGlobalAnsi(string s) { }

	[ReliabilityContract]
	[ComVisible(_val = true, value__ = , )]
	// RVA: 0x8A5A690 Offset: 0x8A5A690 VA: 0x8A5A690
	public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld) { }

	// RVA: -1 Offset: -1
	public static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7965D50 Offset: 0x7965D50 VA: 0x7965D50
	|-Marshal.StructureToPtr<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A5A694 Offset: 0x8A5A694 VA: 0x8A5A694
	public static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index) { }

	// RVA: -1 Offset: -1
	public static IntPtr UnsafeAddrOfPinnedArrayElement<T>(T[] arr, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7965ED8 Offset: 0x7965ED8 VA: 0x7965ED8
	|-Marshal.UnsafeAddrOfPinnedArrayElement<byte>
	|
	|-RVA: 0x7965F44 Offset: 0x7965F44 VA: 0x7965F44
	|-Marshal.UnsafeAddrOfPinnedArrayElement<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A5A698 Offset: 0x8A5A698 VA: 0x8A5A698
	private static IntPtr GetFunctionPointerForDelegateInternal(Delegate d) { }

	// RVA: -1 Offset: -1
	public static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7965848 Offset: 0x7965848 VA: 0x7965848
	|-Marshal.GetFunctionPointerForDelegate<object>
	|
	|-RVA: 0x7965938 Offset: 0x7965938 VA: 0x7965938
	|-Marshal.GetFunctionPointerForDelegate<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A5A69C Offset: 0x8A5A69C VA: 0x8A5A69C
	internal static ICustomMarshaler GetCustomMarshalerInstance(Type type, string cookie) { }

	// RVA: 0x8A5B078 Offset: 0x8A5B078 VA: 0x8A5B078
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class MarshalerInstanceKeyComparer : IEqualityComparer<ValueTuple<Type, string>> // TypeDefIndex: 40862
{

	// Methods

	// RVA: 0x8A5B128 Offset: 0x8A5B128 VA: 0x8A5B128 Slot: 4
	public bool Equals(ValueTuple<Type, string> lhs, ValueTuple<Type, string> rhs) { }

	// RVA: 0x8A5B1A0 Offset: 0x8A5B1A0 VA: 0x8A5B1A0 Slot: 5
	public int GetHashCode(ValueTuple<Type, string> key) { }

	// RVA: 0x8A5B1F8 Offset: 0x8A5B1F8 VA: 0x8A5B1F8
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40863
{

	// Fields
	public static readonly Marshal.<>c <>9; // 0x0
	public static Func<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>> <>9__201_0; // 0x8

	// Methods

	// RVA: 0x8A5B200 Offset: 0x8A5B200 VA: 0x8A5B200
	private static void .cctor() { }

	// RVA: 0x8A5B264 Offset: 0x8A5B264 VA: 0x8A5B264
	public void .ctor() { }

	// RVA: 0x8A5B26C Offset: 0x8A5B26C VA: 0x8A5B26C
	internal Dictionary<ValueTuple<Type, string>, ICustomMarshaler> <GetCustomMarshalerInstance>b__201_0() { }
}
