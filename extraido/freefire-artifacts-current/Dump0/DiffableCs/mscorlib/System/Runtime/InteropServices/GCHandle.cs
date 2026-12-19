// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
public struct GCHandle // TypeDefIndex: 40861
{

	// Fields
	private IntPtr handle; // 0x0

	// Properties
	public bool IsAllocated { get; }
	public object Target { get; set; }

	// Methods

	// RVA: 0x8A59590 Offset: 0x8A59590 VA: 0x8A59590
	private void .ctor(IntPtr h) { }

	// RVA: 0x8A595A0 Offset: 0x8A595A0 VA: 0x8A595A0
	private void .ctor(object obj) { }

	// RVA: 0x8A595D0 Offset: 0x8A595D0 VA: 0x8A595D0
	internal void .ctor(object value, GCHandleType type) { }

	// RVA: 0x8A59674 Offset: 0x8A59674 VA: 0x8A59674
	public bool get_IsAllocated() { }

	// RVA: 0x8A59694 Offset: 0x8A59694 VA: 0x8A59694
	public object get_Target() { }

	// RVA: 0x8A5971C Offset: 0x8A5971C VA: 0x8A5971C
	public void set_Target(object value) { }

	// RVA: 0x8A59784 Offset: 0x8A59784 VA: 0x8A59784
	public IntPtr AddrOfPinnedObject() { }

	// RVA: 0x8A59888 Offset: 0x8A59888 VA: 0x8A59888
	public static GCHandle Alloc(object value) { }

	// RVA: 0x8A59894 Offset: 0x8A59894 VA: 0x8A59894
	public static GCHandle Alloc(object value, GCHandleType type) { }

	// RVA: 0x8A598A8 Offset: 0x8A598A8 VA: 0x8A598A8
	public void Free() { }

	// RVA: 0x8A59958 Offset: 0x8A59958 VA: 0x8A59958
	public static IntPtr op_Explicit(GCHandle value) { }

	// RVA: 0x8A5995C Offset: 0x8A5995C VA: 0x8A5995C
	public static GCHandle op_Explicit(IntPtr value) { }

	// RVA: 0x8A59A28 Offset: 0x8A59A28 VA: 0x8A59A28
	private static bool CheckCurrentDomain(IntPtr handle) { }

	// RVA: 0x8A59710 Offset: 0x8A59710 VA: 0x8A59710
	private static object GetTarget(IntPtr handle) { }

	// RVA: 0x8A59638 Offset: 0x8A59638 VA: 0x8A59638
	private static IntPtr GetTargetHandle(object obj, IntPtr handle, GCHandleType type) { }

	// RVA: 0x8A5994C Offset: 0x8A5994C VA: 0x8A5994C
	private static void FreeHandle(IntPtr handle) { }

	// RVA: 0x8A5987C Offset: 0x8A5987C VA: 0x8A5987C
	private static IntPtr GetAddrOfPinnedObject(IntPtr handle) { }

	// RVA: 0x8A59A2C Offset: 0x8A59A2C VA: 0x8A59A2C
	public static bool op_Equality(GCHandle a, GCHandle b) { }

	// RVA: 0x8A59A34 Offset: 0x8A59A34 VA: 0x8A59A34 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8A59B84 Offset: 0x8A59B84 VA: 0x8A59B84 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A59B98 Offset: 0x8A59B98 VA: 0x8A59B98
	public static GCHandle FromIntPtr(IntPtr value) { }

	// RVA: 0x8A59B9C Offset: 0x8A59B9C VA: 0x8A59B9C
	public static IntPtr ToIntPtr(GCHandle value) { }
}
