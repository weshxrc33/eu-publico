// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public interface AttachmentLoader // TypeDefIndex: 41883
{

	// Methods

	//  Slot: 0
	public abstract RegionAttachment NewRegionAttachment(Skin skin, string name, string path);

	//  Slot: 1
	public abstract MeshAttachment NewMeshAttachment(Skin skin, string name, string path);

	//  Slot: 2
	public abstract BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name);

	//  Slot: 3
	public abstract PathAttachment NewPathAttachment(Skin skin, string name);

	//  Slot: 4
	public abstract PointAttachment NewPointAttachment(Skin skin, string name);

	//  Slot: 5
	public abstract ClippingAttachment NewClippingAttachment(Skin skin, string name);
}
