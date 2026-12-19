// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class AtlasAttachmentLoader : AttachmentLoader // TypeDefIndex: 41880
{

	// Fields
	private Atlas[] atlasArray; // 0x10

	// Methods

	// RVA: 0x1414A08 Offset: 0x1414A08 VA: 0x1414A08
	public void .ctor(Atlas[] atlasArray) { }

	// RVA: 0x1414A88 Offset: 0x1414A88 VA: 0x1414A88 Slot: 4
	public RegionAttachment NewRegionAttachment(Skin skin, string name, string path) { }

	// RVA: 0x1414DB8 Offset: 0x1414DB8 VA: 0x1414DB8 Slot: 5
	public MeshAttachment NewMeshAttachment(Skin skin, string name, string path) { }

	// RVA: 0x1414FE8 Offset: 0x1414FE8 VA: 0x1414FE8 Slot: 6
	public BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name) { }

	// RVA: 0x1415114 Offset: 0x1415114 VA: 0x1415114 Slot: 7
	public PathAttachment NewPathAttachment(Skin skin, string name) { }

	// RVA: 0x1415240 Offset: 0x1415240 VA: 0x1415240 Slot: 8
	public PointAttachment NewPointAttachment(Skin skin, string name) { }

	// RVA: 0x14152A8 Offset: 0x14152A8 VA: 0x14152A8 Slot: 9
	public ClippingAttachment NewClippingAttachment(Skin skin, string name) { }

	// RVA: 0x1414BD8 Offset: 0x1414BD8 VA: 0x1414BD8
	public AtlasRegion FindRegion(string name) { }
}
