// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigHeadDataConfigManager : SingletonModule<BigHeadDataConfigManager> // TypeDefIndex: 11292
{

	// Fields
	private Dictionary<ulong, BigHeadDataConfig> DatasMap; // 0x18

	// Methods

	// RVA: 0x45128B4 Offset: 0x45128B4 VA: 0x45128B4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4512908 Offset: 0x4512908 VA: 0x4512908 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4512990 Offset: 0x4512990 VA: 0x4512990
	public BigHeadDataConfig GetData(uint map_id, uint mode_id) { }

	[IDTag(1)]
	// RVA: 0x4512AAC Offset: 0x4512AAC VA: 0x4512AAC
	private BigHeadDataConfig LoadConfig(uint id) { }

	[IDTag(0)]
	// RVA: 0x4512C4C Offset: 0x4512C4C VA: 0x4512C4C
	private BigHeadDataConfig LoadConfig(ResourceID resId) { }

	// RVA: 0x4512D4C Offset: 0x4512D4C VA: 0x4512D4C
	public void .ctor() { }
}
