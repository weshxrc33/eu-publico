// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITable2VirtualBoundsHelper // TypeDefIndex: 17194
{

	// Fields
	private const float m_Epsilon = 0.001;
	private readonly UITable2 m_Table2; // 0x10
	private readonly UIPanel m_ScrollViewPanel; // 0x18
	private readonly List<Bounds> m_VirtualRelativeBounds; // 0x20
	private bool m_LessContentThanView; // 0x28
	private float m_Slope; // 0x2C
	private float m_Bias; // 0x30
	private float m_ScanlineMin; // 0x34
	private float m_ScanlineMax; // 0x38

	// Methods

	// RVA: 0x2132388 Offset: 0x2132388 VA: 0x2132388
	private void .ctor(UITable2 table2, UIPanel scrollViewPanel) { }

	// RVA: 0x213244C Offset: 0x213244C VA: 0x213244C
	public static UITable2VirtualBoundsHelper CreateHelper(UITable2 table2, UIPanel scrollViewPanel) { }

	// RVA: 0x21325FC Offset: 0x21325FC VA: 0x21325FC
	private void CalculateVerticalMappingEquationConstants() { }

	// RVA: 0x21326E4 Offset: 0x21326E4 VA: 0x21326E4
	public void CalculateVirtualRelativeBounds(List<int> indices) { }

	// RVA: 0x2132C08 Offset: 0x2132C08 VA: 0x2132C08
	public int GetPreferredVisibleBoundsFromVertical() { }
}
