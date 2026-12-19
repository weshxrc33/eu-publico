// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public class SoapServices // TypeDefIndex: 40607
{

	// Fields
	private static Hashtable _xmlTypes; // 0x0
	private static Hashtable _xmlElements; // 0x8
	private static Hashtable _soapActions; // 0x10
	private static Hashtable _soapActionsMethods; // 0x18
	private static Hashtable _typeInfos; // 0x20

	// Properties
	public static string XmlNsForClrTypeWithAssembly { get; }
	public static string XmlNsForClrTypeWithNs { get; }
	public static string XmlNsForClrTypeWithNsAndAssembly { get; }

	// Methods

	// RVA: 0x8A07928 Offset: 0x8A07928 VA: 0x8A07928
	public static string get_XmlNsForClrTypeWithAssembly() { }

	// RVA: 0x8A0796C Offset: 0x8A0796C VA: 0x8A0796C
	public static string get_XmlNsForClrTypeWithNs() { }

	// RVA: 0x8A079B0 Offset: 0x8A079B0 VA: 0x8A079B0
	public static string get_XmlNsForClrTypeWithNsAndAssembly() { }

	// RVA: 0x8A079F4 Offset: 0x8A079F4 VA: 0x8A079F4
	public static string CodeXmlNamespaceForClrTypeNamespace(string typeNamespace, string assemblyName) { }

	// RVA: 0x8A07CA0 Offset: 0x8A07CA0 VA: 0x8A07CA0
	private static string GetNameKey(string name, string namspace) { }

	// RVA: 0x8A07D18 Offset: 0x8A07D18 VA: 0x8A07D18
	private static string GetAssemblyName(MethodBase mb) { }

	// RVA: 0x8A07ECC Offset: 0x8A07ECC VA: 0x8A07ECC
	public static bool GetXmlElementForInteropType(Type type, out string xmlElement, out string xmlNamespace) { }

	// RVA: 0x8A07FE8 Offset: 0x8A07FE8 VA: 0x8A07FE8
	public static string GetXmlNamespaceForMethodCall(MethodBase mb) { }

	// RVA: 0x8A080A4 Offset: 0x8A080A4 VA: 0x8A080A4
	public static string GetXmlNamespaceForMethodResponse(MethodBase mb) { }

	// RVA: 0x8A08160 Offset: 0x8A08160 VA: 0x8A08160
	public static bool GetXmlTypeForInteropType(Type type, out string xmlType, out string xmlTypeNamespace) { }

	// RVA: 0x8A01808 Offset: 0x8A01808 VA: 0x8A01808
	public static void PreLoad(Assembly assembly) { }

	// RVA: 0x8A011B4 Offset: 0x8A011B4 VA: 0x8A011B4
	public static void PreLoad(Type type) { }

	// RVA: 0x8A00DFC Offset: 0x8A00DFC VA: 0x8A00DFC
	public static void RegisterInteropXmlElement(string xmlElement, string xmlNamespace, Type type) { }

	// RVA: 0x8A00FD8 Offset: 0x8A00FD8 VA: 0x8A00FD8
	public static void RegisterInteropXmlType(string xmlType, string xmlTypeNamespace, Type type) { }

	// RVA: 0x8A07BB4 Offset: 0x8A07BB4 VA: 0x8A07BB4
	private static string EncodeNs(string ns) { }

	// RVA: 0x8A08264 Offset: 0x8A08264 VA: 0x8A08264
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class TypeInfo // TypeDefIndex: 40606
{

	// Fields
	public Hashtable Attributes; // 0x10
	public Hashtable Elements; // 0x18

	// Methods

	// RVA: 0x8A08384 Offset: 0x8A08384 VA: 0x8A08384
	public void .ctor() { }
}
