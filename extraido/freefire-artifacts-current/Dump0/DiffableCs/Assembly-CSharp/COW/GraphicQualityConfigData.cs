// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GraphicQualityConfigData : SingletonModule<GraphicQualityConfigData> // TypeDefIndex: 11503
{

	// Fields
	private Dictionary<int, Dictionary<int, GraphicConfigItem>> m_QualityConfigDic; // 0x18
	private GraphicConfigItem defaultGraphicConfigItems; // 0x20

	// Methods

	// RVA: 0x49B7DAC Offset: 0x49B7DAC VA: 0x49B7DAC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49B9010 Offset: 0x49B9010 VA: 0x49B9010 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49B7E04 Offset: 0x49B7E04 VA: 0x49B7E04
	private void LoadDataFromConfig() { }

	// RVA: 0x49B9098 Offset: 0x49B9098 VA: 0x49B9098
	public GraphicConfigItem GetCurrentConfig() { }

	// RVA: 0x49B9308 Offset: 0x49B9308 VA: 0x49B9308
	public void .ctor() { }
}
