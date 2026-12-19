// Dll : System.Xml.dll
// Namespace: System.Xml
internal struct XmlCharType // TypeDefIndex: 44420
{

	// Fields
	private static object s_Lock; // 0x0
	private static byte[] s_CharProperties; // 0x8
	internal byte[] charProperties; // 0x0

	// Properties
	private static object StaticLock { get; }
	public static XmlCharType Instance { get; }

	// Methods

	// RVA: 0x8C7D730 Offset: 0x8C7D730 VA: 0x8C7D730
	private static object get_StaticLock() { }

	// RVA: 0x8C7D7E4 Offset: 0x8C7D7E4 VA: 0x8C7D7E4
	private static void InitInstance() { }

	// RVA: 0x8C7DB04 Offset: 0x8C7DB04 VA: 0x8C7DB04
	private static void SetProperties(byte[] chProps, string ranges, byte value) { }

	// RVA: 0x8C7DC98 Offset: 0x8C7DC98 VA: 0x8C7DC98
	private void .ctor(byte[] charProperties) { }

	// RVA: 0x8C7DCA8 Offset: 0x8C7DCA8 VA: 0x8C7DCA8
	public static XmlCharType get_Instance() { }
}
