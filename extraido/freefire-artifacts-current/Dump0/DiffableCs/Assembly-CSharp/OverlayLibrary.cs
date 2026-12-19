// Dll : Assembly-CSharp.dll
// Namespace: 
public class OverlayLibrary : OverlayLibraryBase // TypeDefIndex: 657
{

	// Fields
	[SerializeField]
	protected OverlayDataAsset[] overlayElementList; // 0x20
	private Dictionary<int, OverlayDataAsset> overlayDictionary; // 0x28
	public int scaleAdjust; // 0x30
	public bool readWrite; // 0x34
	public bool compress; // 0x35

	// Methods

	// RVA: 0x62B2FDC Offset: 0x62B2FDC VA: 0x62B2FDC
	private void Awake() { }

	// RVA: 0x62B300C Offset: 0x62B300C VA: 0x62B300C Slot: 10
	public override void UpdateDictionary() { }

	// RVA: 0x62B31A8 Offset: 0x62B31A8 VA: 0x62B31A8 Slot: 4
	public override void AddOverlayAsset(OverlayDataAsset overlay) { }

	// RVA: 0x62B33FC Offset: 0x62B33FC VA: 0x62B33FC Slot: 11
	public override void ValidateDictionary() { }

	// RVA: 0x62A6DD4 Offset: 0x62A6DD4 VA: 0x62A6DD4 Slot: 5
	public override OverlayData InstantiateOverlay(string name) { }

	// RVA: 0x62A70EC Offset: 0x62A70EC VA: 0x62A70EC Slot: 6
	public override OverlayData InstantiateOverlay(int nameHash) { }

	// RVA: 0x62B3590 Offset: 0x62B3590 VA: 0x62B3590 Slot: 7
	public override OverlayData InstantiateOverlay(string name, Color color) { }

	// RVA: 0x62B367C Offset: 0x62B367C VA: 0x62B367C Slot: 8
	public override OverlayData InstantiateOverlay(int nameHash, Color color) { }

	// RVA: 0x62B34B0 Offset: 0x62B34B0 VA: 0x62B34B0
	private OverlayData Internal_InstantiateOverlay(int nameHash) { }

	// RVA: 0x62B3768 Offset: 0x62B3768 VA: 0x62B3768 Slot: 9
	public override OverlayDataAsset[] GetAllOverlayAssets() { }

	// RVA: 0x62A7A20 Offset: 0x62A7A20 VA: 0x62A7A20
	public void .ctor() { }
}
