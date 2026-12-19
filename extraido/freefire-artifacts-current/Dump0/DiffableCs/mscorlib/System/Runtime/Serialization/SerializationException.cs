// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[Serializable]
public class SerializationException : SystemException // TypeDefIndex: 40727
{

	// Fields
	private static string s_nullMessage; // 0x0

	// Methods

	// RVA: 0x8A2D56C Offset: 0x8A2D56C VA: 0x8A2D56C
	public void .ctor() { }

	// RVA: 0x8A2D5EC Offset: 0x8A2D5EC VA: 0x8A2D5EC
	public void .ctor(string message) { }

	// RVA: 0x8A2D61C Offset: 0x8A2D61C VA: 0x8A2D61C
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x8A2D64C Offset: 0x8A2D64C VA: 0x8A2D64C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A2D654 Offset: 0x8A2D654 VA: 0x8A2D654
	private static void .cctor() { }
}
