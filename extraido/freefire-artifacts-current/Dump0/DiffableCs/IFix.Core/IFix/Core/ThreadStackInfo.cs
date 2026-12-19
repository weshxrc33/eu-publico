// Dll : IFix.Core.dll
// Namespace: IFix.Core
internal class ThreadStackInfo // TypeDefIndex: 43934
{

	// Fields
	public UnmanagedStack* UnmanagedStack; // 0x10
	public object[] ManagedStack; // 0x18
	private IntPtr evaluationStackHandler; // 0x20
	private IntPtr unmanagedStackHandler; // 0x28
	private static LocalDataStoreSlot localSlot; // 0x0

	// Properties
	internal static ThreadStackInfo Stack { get; }

	// Methods

	// RVA: 0x87EBDBC Offset: 0x87EBDBC VA: 0x87EBDBC
	public void .ctor() { }

	// RVA: 0x87EBE84 Offset: 0x87EBE84 VA: 0x87EBE84
	internal static ThreadStackInfo get_Stack() { }

	// RVA: 0x87EBFC0 Offset: 0x87EBFC0 VA: 0x87EBFC0
	private static void .cctor() { }
}
