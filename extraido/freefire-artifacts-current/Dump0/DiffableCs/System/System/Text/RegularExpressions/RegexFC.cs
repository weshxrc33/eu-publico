// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexFC // TypeDefIndex: 43212
{

	// Fields
	private RegexCharClass _cc; // 0x10
	public bool _nullable; // 0x18
	[CompilerGenerated]
	private bool <CaseInsensitive>k__BackingField; // 0x19

	// Properties
	public bool CaseInsensitive { get; set; }

	// Methods

	// RVA: 0x8CA143C Offset: 0x8CA143C VA: 0x8CA143C
	public void .ctor(bool nullable) { }

	// RVA: 0x8CA1574 Offset: 0x8CA1574 VA: 0x8CA1574
	public void .ctor(char ch, bool not, bool nullable, bool caseInsensitive) { }

	// RVA: 0x8CA1680 Offset: 0x8CA1680 VA: 0x8CA1680
	public void .ctor(string charClass, bool nullable, bool caseInsensitive) { }

	// RVA: 0x8CA14C0 Offset: 0x8CA14C0 VA: 0x8CA14C0
	public bool AddFC(RegexFC fc, bool concatenate) { }

	[CompilerGenerated]
	// RVA: 0x8CA1720 Offset: 0x8CA1720 VA: 0x8CA1720
	public bool get_CaseInsensitive() { }

	[CompilerGenerated]
	// RVA: 0x8CA1728 Offset: 0x8CA1728 VA: 0x8CA1728
	private void set_CaseInsensitive(bool value) { }

	// RVA: 0x8CA028C Offset: 0x8CA028C VA: 0x8CA028C
	public string GetFirstChars(CultureInfo culture) { }
}
