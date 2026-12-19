// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class RegionlessAttachmentLoader : AttachmentLoader // TypeDefIndex: 41939
{

	// Fields
	private static AtlasRegion emptyRegion; // 0x0

	// Properties
	private static AtlasRegion EmptyRegion { get; }

	// Methods

	// RVA: 0x143CD04 Offset: 0x143CD04 VA: 0x143CD04
	private static AtlasRegion get_EmptyRegion() { }

	// RVA: 0x143CED4 Offset: 0x143CED4 VA: 0x143CED4 Slot: 4
	public RegionAttachment NewRegionAttachment(Skin skin, string name, string path) { }

	// RVA: 0x143CF58 Offset: 0x143CF58 VA: 0x143CF58 Slot: 5
	public MeshAttachment NewMeshAttachment(Skin skin, string name, string path) { }

	// RVA: 0x143CFDC Offset: 0x143CFDC VA: 0x143CFDC Slot: 6
	public BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name) { }

	// RVA: 0x143D044 Offset: 0x143D044 VA: 0x143D044 Slot: 7
	public PathAttachment NewPathAttachment(Skin skin, string name) { }

	// RVA: 0x143D0AC Offset: 0x143D0AC VA: 0x143D0AC Slot: 8
	public PointAttachment NewPointAttachment(Skin skin, string name) { }

	// RVA: 0x143D114 Offset: 0x143D114 VA: 0x143D114 Slot: 9
	public ClippingAttachment NewClippingAttachment(Skin skin, string name) { }

	// RVA: 0x143D17C Offset: 0x143D17C VA: 0x143D17C
	public void .ctor() { }
}
