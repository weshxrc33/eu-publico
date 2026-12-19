// Dll : Assembly-CSharp.dll
// Namespace: COW.PotentiallyVisible
public class PotentiallRootNodeSetting : MonoBehaviour // TypeDefIndex: 32157
{

	// Fields
	[Tooltip("PVS区域有效范围包围盒")]
	public BoxCollider WolrdBoundsCollider; // 0x20
	public ushort Index; // 0x28
	public PotentiallyVisibleGroup visibleGroup; // 0x30
	public string visibleGroupResourceID; // 0x38
	public bool NeedLoadComposeData; // 0x40
	public Bounds WolrdBounds; // 0x44
	private Dictionary<ushort, List<PotentiallyVisibleSetItem>> potentiallyVisibleSetItems; // 0x60
	private List<PotentiallyVisibleSetItem> notActivePotentiallyVisibleSetItems; // 0x68

	// Methods

	// RVA: 0x553420C Offset: 0x553420C VA: 0x553420C
	public void Init() { }

	// RVA: 0x55344EC Offset: 0x55344EC VA: 0x55344EC
	private void AddPvsItem(PotentiallyVisibleSetItem item) { }

	// RVA: 0x55348C8 Offset: 0x55348C8 VA: 0x55348C8
	private void RemovePvsItem(PotentiallyVisibleSetItem item) { }

	// RVA: 0x5534304 Offset: 0x5534304 VA: 0x5534304
	public void InitPotentiallyVisibleSetItems() { }

	// RVA: 0x5534D00 Offset: 0x5534D00 VA: 0x5534D00
	public void UnInit() { }

	// RVA: 0x5534DE0 Offset: 0x5534DE0 VA: 0x5534DE0
	public Dictionary<ushort, List<PotentiallyVisibleSetItem>> GetPotentiallyVisibleSetItems() { }

	// RVA: 0x5534E38 Offset: 0x5534E38 VA: 0x5534E38
	public List<PotentiallyVisibleSetItem> GetNotActivePotentiallyVisibleSetItems() { }

	// RVA: 0x5534E90 Offset: 0x5534E90 VA: 0x5534E90
	public void AddPoteniallyVisibleSetItem(PotentiallyVisibleSetItem item) { }

	// RVA: 0x5534F80 Offset: 0x5534F80 VA: 0x5534F80
	public void RemovePoteniallyVisibleSetItem(PotentiallyVisibleSetItem item) { }

	// RVA: 0x55350D8 Offset: 0x55350D8 VA: 0x55350D8
	public void .ctor() { }
}
