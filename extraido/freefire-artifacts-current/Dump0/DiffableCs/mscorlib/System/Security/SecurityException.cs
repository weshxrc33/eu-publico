// Dll : mscorlib.dll
// Namespace: System.Security
[ComVisible(true)]
[Serializable]
public class SecurityException : SystemException // TypeDefIndex: 40459
{

	// Fields
	private string permissionState; // 0x90

	// Methods

	// RVA: 0x89CDB74 Offset: 0x89CDB74 VA: 0x89CDB74
	public void .ctor() { }

	// RVA: 0x89CDBE8 Offset: 0x89CDBE8 VA: 0x89CDBE8
	public void .ctor(string message) { }

	// RVA: 0x89CDC18 Offset: 0x89CDC18 VA: 0x89CDC18
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89CDD54 Offset: 0x89CDD54 VA: 0x89CDD54 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89CDE6C Offset: 0x89CDE6C VA: 0x89CDE6C Slot: 3
	public override string ToString() { }
}
