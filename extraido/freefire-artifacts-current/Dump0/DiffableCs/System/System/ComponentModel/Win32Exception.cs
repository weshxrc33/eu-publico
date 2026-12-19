// Dll : System.dll
// Namespace: System.ComponentModel
[Serializable]
public class Win32Exception : ExternalException, ISerializable // TypeDefIndex: 43275
{

	// Fields
	private readonly int nativeErrorCode; // 0x8C

	// Properties
	public int NativeErrorCode { get; }

	// Methods

	// RVA: 0x8CB8738 Offset: 0x8CB8738 VA: 0x8CB8738
	public void .ctor() { }

	// RVA: 0x8CB87B8 Offset: 0x8CB87B8 VA: 0x8CB87B8
	public void .ctor(int error) { }

	// RVA: 0x8CB95FC Offset: 0x8CB95FC VA: 0x8CB95FC
	public void .ctor(int error, string message) { }

	// RVA: 0x8CB962C Offset: 0x8CB962C VA: 0x8CB962C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8CB96C0 Offset: 0x8CB96C0 VA: 0x8CB96C0
	public int get_NativeErrorCode() { }

	// RVA: 0x8CB96C8 Offset: 0x8CB96C8 VA: 0x8CB96C8 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8CB87F4 Offset: 0x8CB87F4 VA: 0x8CB87F4
	internal static string GetErrorMessage(int error) { }
}
