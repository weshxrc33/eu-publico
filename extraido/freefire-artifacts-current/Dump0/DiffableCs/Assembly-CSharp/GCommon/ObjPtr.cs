// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ObjPtr // TypeDefIndex: 39016
{

	// Fields
	protected const ulong INVALID_HANDLE = 0;
	public static readonly byte PTR_SIZE; // 0x0
	public static readonly bool Is32Bit; // 0x1
	protected static readonly byte PTR_SIZE_2; // 0x2
	protected static readonly byte PTR_SIZE_3; // 0x3
	protected object m_Obj; // 0x10
	protected byte* m_Ptr; // 0x18
	protected ulong m_handle; // 0x20

	// Properties
	public bool HasObjRef { get; }
	public long Address { get; }
	public byte* Ptr { get; }

	// Methods

	// RVA: 0x71B0FC8 Offset: 0x71B0FC8 VA: 0x71B0FC8
	public bool get_HasObjRef() { }

	// RVA: 0x71B0FD8 Offset: 0x71B0FD8 VA: 0x71B0FD8
	public long get_Address() { }

	// RVA: 0x71B0FE0 Offset: 0x71B0FE0 VA: 0x71B0FE0
	public byte* get_Ptr() { }

	// RVA: 0x71B0FE8 Offset: 0x71B0FE8 VA: 0x71B0FE8
	public void .ctor(object obj) { }

	// RVA: 0x71B1038 Offset: 0x71B1038 VA: 0x71B1038 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x71B10E0 Offset: 0x71B10E0 VA: 0x71B10E0 Slot: 4
	public virtual void Release() { }

	// RVA: 0x71B1130 Offset: 0x71B1130 VA: 0x71B1130
	protected void ClearHandle() { }

	// RVA: 0x71B116C Offset: 0x71B116C VA: 0x71B116C Slot: 5
	protected virtual void ClearObjRef() { }

	// RVA: 0x71B1184 Offset: 0x71B1184 VA: 0x71B1184
	protected void ThrowIfNull() { }

	// RVA: 0x71B11E4 Offset: 0x71B11E4 VA: 0x71B11E4
	protected void SetVal(int offset, int val) { }

	// RVA: 0x71B11F0 Offset: 0x71B11F0 VA: 0x71B11F0
	protected void SetVal(int offset, long val) { }

	// RVA: 0x71B11FC Offset: 0x71B11FC VA: 0x71B11FC
	protected void SetVal(int offset, void* val) { }

	// RVA: 0x71B1208 Offset: 0x71B1208 VA: 0x71B1208
	public int GetInt(int offset) { }

	// RVA: 0x71B1214 Offset: 0x71B1214 VA: 0x71B1214
	public long GetLong(int offset) { }

	// RVA: 0x71B1220 Offset: 0x71B1220 VA: 0x71B1220
	public void* GetPtr(int offset) { }

	// RVA: 0x71B122C Offset: 0x71B122C VA: 0x71B122C
	private static void .cctor() { }
}
