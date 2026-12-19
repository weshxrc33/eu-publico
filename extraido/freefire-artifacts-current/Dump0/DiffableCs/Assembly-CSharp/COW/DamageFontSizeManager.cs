// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class DamageFontSizeManager : SingletonModule<DamageFontSizeManager> // TypeDefIndex: 12152
{

	// Fields
	private int[] m_Thresholds; // 0x18
	private int[] m_FontSizes; // 0x20
	private int m_FallbackSize; // 0x28
	private int[] m_NonHeadMinDamageThresholds; // 0x30
	private int[] m_NonHeadFontSizes; // 0x38

	// Methods

	// RVA: 0x534759C Offset: 0x534759C VA: 0x534759C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x53475F0 Offset: 0x53475F0 VA: 0x53475F0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5347684 Offset: 0x5347684 VA: 0x5347684
	public void SetConfig(string config) { }

	// RVA: 0x5347AE8 Offset: 0x5347AE8 VA: 0x5347AE8
	public void SetNonHeadConfig(string config) { }

	[IDTag(0)]
	// RVA: 0x5347EDC Offset: 0x5347EDC VA: 0x5347EDC
	public int GetFontSize(int damage) { }

	[IDTag(1)]
	// RVA: 0x5347FB0 Offset: 0x5347FB0 VA: 0x5347FB0
	public int GetFontSize(int damage, int defaultFontSize) { }

	// RVA: 0x534803C Offset: 0x534803C VA: 0x534803C
	public int GetNonHeadFontSize(int damage, int defaultFontSize) { }

	// RVA: 0x53476E8 Offset: 0x53476E8 VA: 0x53476E8
	private void Parse(string config) { }

	// RVA: 0x5348168 Offset: 0x5348168 VA: 0x5348168
	private int GetMinDamageFontSize(int damage, int[] thresholds, int[] fontSizes) { }

	// RVA: 0x5347B54 Offset: 0x5347B54 VA: 0x5347B54
	private void ParseMinDamageConfig(string config, out int[] thresholds, out int[] fontSizes) { }

	// RVA: 0x534824C Offset: 0x534824C VA: 0x534824C
	public void .ctor() { }
}
