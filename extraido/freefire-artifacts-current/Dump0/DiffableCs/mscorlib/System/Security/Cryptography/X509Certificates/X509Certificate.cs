// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography.X509Certificates
[Serializable]
public class X509Certificate : IDisposable, IDeserializationCallback, ISerializable // TypeDefIndex: 40556
{

	// Fields
	private X509CertificateImpl impl; // 0x10
	private byte[] lazyCertHash; // 0x18
	private byte[] lazySerialNumber; // 0x20
	private string lazyIssuer; // 0x28
	private string lazySubject; // 0x30
	private string lazyKeyAlgorithm; // 0x38
	private byte[] lazyKeyAlgorithmParameters; // 0x40
	private byte[] lazyPublicKey; // 0x48
	private DateTime lazyNotBefore; // 0x50
	private DateTime lazyNotAfter; // 0x58

	// Properties
	public string Issuer { get; }
	public string Subject { get; }
	internal X509CertificateImpl Impl { get; }

	// Methods

	// RVA: 0x89F5820 Offset: 0x89F5820 VA: 0x89F5820 Slot: 7
	public virtual void Reset() { }

	// RVA: 0x89F5A34 Offset: 0x89F5A34 VA: 0x89F5A34
	public void .ctor() { }

	// RVA: 0x89F5AA8 Offset: 0x89F5AA8 VA: 0x89F5AA8
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89F5AEC Offset: 0x89F5AEC VA: 0x89F5AEC Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89F5B2C Offset: 0x89F5B2C VA: 0x89F5B2C Slot: 5
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x89F5B6C Offset: 0x89F5B6C VA: 0x89F5B6C
	public string get_Issuer() { }

	// RVA: 0x89F5C94 Offset: 0x89F5C94 VA: 0x89F5C94
	public string get_Subject() { }

	// RVA: 0x89F5D60 Offset: 0x89F5D60 VA: 0x89F5D60 Slot: 4
	public void Dispose() { }

	// RVA: 0x89F5D94 Offset: 0x89F5D94 VA: 0x89F5D94 Slot: 8
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x89F5DD0 Offset: 0x89F5DD0 VA: 0x89F5DD0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x89F5E7C Offset: 0x89F5E7C VA: 0x89F5E7C Slot: 9
	public virtual bool Equals(X509Certificate other) { }

	// RVA: 0x89F60A4 Offset: 0x89F60A4 VA: 0x89F60A4
	private byte[] GetRawCertHash() { }

	// RVA: 0x89F612C Offset: 0x89F612C VA: 0x89F612C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89F6208 Offset: 0x89F6208 VA: 0x89F6208 Slot: 10
	public virtual byte[] GetSerialNumber() { }

	// RVA: 0x89F601C Offset: 0x89F601C VA: 0x89F601C
	private byte[] GetRawSerialNumber() { }

	// RVA: 0x89F6300 Offset: 0x89F6300 VA: 0x89F6300 Slot: 3
	public override string ToString() { }

	// RVA: 0x89F6334 Offset: 0x89F6334 VA: 0x89F6334 Slot: 11
	public virtual string ToString(bool fVerbose) { }

	// RVA: 0x89F6990 Offset: 0x89F6990 VA: 0x89F6990
	internal DateTime GetNotAfter() { }

	// RVA: 0x89F66F0 Offset: 0x89F66F0 VA: 0x89F66F0
	internal DateTime GetNotBefore() { }

	// RVA: 0x89F6804 Offset: 0x89F6804 VA: 0x89F6804
	protected static string FormatDate(DateTime date) { }

	// RVA: 0x89F6AA4 Offset: 0x89F6AA4 VA: 0x89F6AA4
	internal X509CertificateImpl get_Impl() { }

	// RVA: 0x89F5C38 Offset: 0x89F5C38 VA: 0x89F5C38
	internal void ThrowIfInvalid() { }
}
