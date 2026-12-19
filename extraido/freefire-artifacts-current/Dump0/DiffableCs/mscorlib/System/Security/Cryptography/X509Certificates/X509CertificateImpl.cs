// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography.X509Certificates
internal abstract class X509CertificateImpl // TypeDefIndex: 40557
{

	// Properties
	public abstract bool IsValid { get; }
	public abstract string Issuer { get; }
	public abstract string Subject { get; }
	public abstract DateTime NotAfter { get; }
	public abstract DateTime NotBefore { get; }
	public abstract byte[] Thumbprint { get; }
	public abstract byte[] SerialNumber { get; }

	// Methods

	//  Slot: 4
	public abstract bool get_IsValid();

	//  Slot: 5
	public abstract string get_Issuer();

	//  Slot: 6
	public abstract string get_Subject();

	//  Slot: 7
	public abstract DateTime get_NotAfter();

	//  Slot: 8
	public abstract DateTime get_NotBefore();

	//  Slot: 9
	public abstract byte[] get_Thumbprint();

	//  Slot: 10
	public abstract byte[] get_SerialNumber();

	// RVA: 0x89F599C Offset: 0x89F599C VA: 0x89F599C Slot: 11
	public void Dispose() { }

	// RVA: 0x89F6B0C Offset: 0x89F6B0C VA: 0x89F6B0C Slot: 12
	protected virtual void Dispose(bool disposing) { }
}
