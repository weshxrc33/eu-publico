// Dll : System.dll
// Namespace: System.Net.Security
public sealed class RemoteCertificateValidationCallback : MulticastDelegate // TypeDefIndex: 43432
{

	// Methods

	// RVA: 0x8CD9754 Offset: 0x8CD9754 VA: 0x8CD9754
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8CD9868 Offset: 0x8CD9868 VA: 0x8CD9868 Slot: 13
	public virtual bool Invoke(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors);
}
