// Dll : mscorlib.dll
// Namespace: System.Text
internal static class EncodingHelper // TypeDefIndex: 40449
{

	// Fields
	private static Encoding utf8EncodingWithoutMarkers; // 0x0
	private static readonly object lockobj; // 0x8
	private static Assembly i18nAssembly; // 0x10
	private static bool i18nDisabled; // 0x18

	// Properties
	internal static Encoding UTF8Unmarked { get; }

	// Methods

	// RVA: 0x89CB260 Offset: 0x89CB260 VA: 0x89CB260
	internal static Encoding get_UTF8Unmarked() { }

	// RVA: 0x89CB4A8 Offset: 0x89CB4A8 VA: 0x89CB4A8
	internal static string InternalCodePage(ref int code_page) { }

	// RVA: 0x89C6D2C Offset: 0x89C6D2C VA: 0x89C6D2C
	internal static Encoding GetDefaultEncoding() { }

	// RVA: 0x89C4BB0 Offset: 0x89C4BB0 VA: 0x89C4BB0
	internal static object InvokeI18N(string name, object[] args) { }

	// RVA: 0x89CB4AC Offset: 0x89CB4AC VA: 0x89CB4AC
	private static void .cctor() { }
}
