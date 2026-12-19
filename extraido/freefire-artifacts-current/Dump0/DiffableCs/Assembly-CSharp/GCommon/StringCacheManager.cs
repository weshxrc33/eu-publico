// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class StringCacheManager : SingletonModule<StringCacheManager> // TypeDefIndex: 38706
{

	// Fields
	private List<string> m_CachedStringList; // 0x18
	private List<string> m_CachedPercentStringList; // 0x20
	private StringBuilder m_stringbuilder; // 0x28

	// Methods

	// RVA: 0x711BDC4 Offset: 0x711BDC4 VA: 0x711BDC4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x711C10C Offset: 0x711C10C VA: 0x711C10C
	private int GetInitCachedStringCount() { }

	// RVA: 0x711C1D8 Offset: 0x711C1D8 VA: 0x711C1D8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x711C1DC Offset: 0x711C1DC VA: 0x711C1DC
	public string GetNumberString(uint num) { }

	// RVA: 0x711C288 Offset: 0x711C288 VA: 0x711C288
	public string GetNumberString(int num) { }

	// RVA: 0x711C334 Offset: 0x711C334 VA: 0x711C334
	public string GetNumberPercentString(uint num) { }

	// RVA: 0x711C338 Offset: 0x711C338 VA: 0x711C338
	public string GetNumberPercentString(int num) { }

	// RVA: 0x711C430 Offset: 0x711C430 VA: 0x711C430
	public void .ctor() { }
}
