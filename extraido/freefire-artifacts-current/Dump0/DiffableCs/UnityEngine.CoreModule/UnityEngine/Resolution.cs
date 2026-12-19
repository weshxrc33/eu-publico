// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
public struct Resolution // TypeDefIndex: 42272
{

	// Fields
	private int m_Width; // 0x0
	private int m_Height; // 0x4
	private RefreshRate m_RefreshRate; // 0x8

	// Properties
	public int width { get; }
	public int height { get; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , s_ordinalIgnoreCase = , , System.Collections.IEnumerator.Current = )]
	public int refreshRate { get; }

	// Methods

	// RVA: 0x8D55DA0 Offset: 0x8D55DA0 VA: 0x8D55DA0
	public int get_width() { }

	// RVA: 0x8D55DB0 Offset: 0x8D55DB0 VA: 0x8D55DB0
	public int get_height() { }

	// RVA: 0x8D55DC0 Offset: 0x8D55DC0 VA: 0x8D55DC0
	public int get_refreshRate() { }

	// RVA: 0x8D55EDC Offset: 0x8D55EDC VA: 0x8D55EDC Slot: 3
	public override string ToString() { }
}
