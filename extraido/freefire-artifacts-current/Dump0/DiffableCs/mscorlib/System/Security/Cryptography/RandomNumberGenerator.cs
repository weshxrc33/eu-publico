// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class RandomNumberGenerator : IDisposable // TypeDefIndex: 40511
{

	// Methods

	// RVA: 0x89DA678 Offset: 0x89DA678 VA: 0x89DA678
	protected void .ctor() { }

	// RVA: 0x89DA680 Offset: 0x89DA680 VA: 0x89DA680
	public static RandomNumberGenerator Create() { }

	// RVA: 0x89DA6D8 Offset: 0x89DA6D8 VA: 0x89DA6D8 Slot: 4
	public void Dispose() { }

	// RVA: 0x89DA770 Offset: 0x89DA770 VA: 0x89DA770 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	//  Slot: 6
	public abstract void GetBytes(byte[] data);

	// RVA: 0x89DA774 Offset: 0x89DA774 VA: 0x89DA774 Slot: 7
	public virtual void GetNonZeroBytes(byte[] data) { }
}
