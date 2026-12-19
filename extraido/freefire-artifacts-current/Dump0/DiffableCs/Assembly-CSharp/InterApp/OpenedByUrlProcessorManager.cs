// Dll : Assembly-CSharp.dll
// Namespace: InterApp
[DefaultMember("Item")]
public class OpenedByUrlProcessorManager // TypeDefIndex: 946
{

	// Fields
	private static OpenedByUrlProcessorManager _I; // 0x0
	private static readonly char[] URL_STRIP_SEPARATOR; // 0x8
	private Dictionary<string, OpenedByUrlProcessor> _UriToProcessor; // 0x10

	// Properties
	public static OpenedByUrlProcessorManager I { get; }
	public OpenedByUrlProcessor Item { get; set; }

	// Methods

	// RVA: 0x16BD854 Offset: 0x16BD854 VA: 0x16BD854
	private void .ctor() { }

	// RVA: 0x16BD8E0 Offset: 0x16BD8E0 VA: 0x16BD8E0
	public static OpenedByUrlProcessorManager get_I() { }

	// RVA: 0x16BC57C Offset: 0x16BC57C VA: 0x16BC57C
	public static string UrlStrip(string uri) { }

	// RVA: 0x16BDA28 Offset: 0x16BDA28 VA: 0x16BDA28
	public OpenedByUrlProcessor get_Item(string uri) { }

	// RVA: 0x16BDB20 Offset: 0x16BDB20 VA: 0x16BDB20
	public void set_Item(string uri, OpenedByUrlProcessor value) { }

	// RVA: 0x16BDBE0 Offset: 0x16BDBE0 VA: 0x16BDBE0
	private static void .cctor() { }
}
