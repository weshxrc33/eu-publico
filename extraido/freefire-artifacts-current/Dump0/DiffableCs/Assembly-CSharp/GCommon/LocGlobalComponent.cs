// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LocGlobalComponent // TypeDefIndex: 38826
{

	// Fields
	public List<LocGlobalComponent.Language> Languages; // 0x10

	// Methods

	// RVA: 0x716646C Offset: 0x716646C VA: 0x716646C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Language // TypeDefIndex: 38825
{

	// Fields
	public string Name; // 0x10
	public string FontNormal; // 0x18
	public string FontBold; // 0x20
	public int UILabelTopMargin; // 0x28
	private Font fontNormalRes; // 0x30
	private Font fontBoldRes; // 0x38

	// Properties
	public Font FontNormalRes { get; }
	public Font FontBoldRes { get; }

	// Methods

	// RVA: 0x7166474 Offset: 0x7166474 VA: 0x7166474
	public Font get_FontNormalRes() { }

	// RVA: 0x71667C0 Offset: 0x71667C0 VA: 0x71667C0
	public Font get_FontBoldRes() { }

	// RVA: 0x7166544 Offset: 0x7166544 VA: 0x7166544
	private Font LoadFontRes(string fontpath) { }

	// RVA: 0x71668A0 Offset: 0x71668A0 VA: 0x71668A0
	public void .ctor() { }
}
