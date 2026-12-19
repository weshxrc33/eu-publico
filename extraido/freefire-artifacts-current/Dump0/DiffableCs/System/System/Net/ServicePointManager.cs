// Dll : System.dll
// Namespace: System.Net
public class ServicePointManager // TypeDefIndex: 43341
{

	// Fields
	private static ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint> servicePoints; // 0x0
	private static int defaultConnectionLimit; // 0x8
	private static int maxServicePointIdleTime; // 0xC
	private static int maxServicePoints; // 0x10
	private static int dnsRefreshTimeout; // 0x14
	private static bool _checkCRL; // 0x18
	private static SecurityProtocolType _securityProtocol; // 0x1C
	private static bool expectContinue; // 0x20
	private static ServerCertValidationCallback server_cert_cb; // 0x28

	// Properties
	public static RemoteCertificateValidationCallback ServerCertificateValidationCallback { get; set; }

	// Methods

	// RVA: 0x8CC2A9C Offset: 0x8CC2A9C VA: 0x8CC2A9C
	private static void .cctor() { }

	// RVA: 0x8CC2B58 Offset: 0x8CC2B58 VA: 0x8CC2B58
	public static RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	// RVA: 0x8CC2C04 Offset: 0x8CC2C04 VA: 0x8CC2C04
	public static void set_ServerCertificateValidationCallback(RemoteCertificateValidationCallback value) { }
}

// Dll : System.dll
// Namespace: 
internal class SPKey // TypeDefIndex: 43340
{
}
