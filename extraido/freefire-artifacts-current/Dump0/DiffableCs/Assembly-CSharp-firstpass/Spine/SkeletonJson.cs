// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class SkeletonJson // TypeDefIndex: 41918
{

	// Fields
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x10
	private AttachmentLoader attachmentLoader; // 0x18
	private List<SkeletonJson.LinkedMesh> linkedMeshes; // 0x20

	// Properties
	public float Scale { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1429E8C Offset: 0x1429E8C VA: 0x1429E8C
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x1429E94 Offset: 0x1429E94 VA: 0x1429E94
	public void set_Scale(float value) { }

	// RVA: 0x1429E9C Offset: 0x1429E9C VA: 0x1429E9C
	public void .ctor(Atlas[] atlasArray) { }

	// RVA: 0x1429F0C Offset: 0x1429F0C VA: 0x1429F0C
	public void .ctor(AttachmentLoader attachmentLoader) { }

	// RVA: 0x142A020 Offset: 0x142A020 VA: 0x142A020
	public SkeletonData ReadSkeletonData(string path) { }

	// RVA: 0x142A224 Offset: 0x142A224 VA: 0x142A224
	public SkeletonData ReadSkeletonData(TextReader reader) { }

	// RVA: 0x142F5B4 Offset: 0x142F5B4 VA: 0x142F5B4
	private Attachment ReadAttachment(Dictionary<string, object> map, Skin skin, int slotIndex, string name, SkeletonData skeletonData) { }

	// RVA: 0x14364D0 Offset: 0x14364D0 VA: 0x14364D0
	private void ReadVertices(Dictionary<string, object> map, VertexAttachment attachment, int verticesLength) { }

	// RVA: 0x14305AC Offset: 0x14305AC VA: 0x14305AC
	private void ReadAnimation(Dictionary<string, object> map, string name, SkeletonData skeletonData) { }

	// RVA: 0x1436DC8 Offset: 0x1436DC8 VA: 0x1436DC8
	private static void ReadCurve(Dictionary<string, object> valueMap, CurveTimeline timeline, int frameIndex) { }

	// RVA: 0x14369B4 Offset: 0x14369B4 VA: 0x14369B4
	private static float[] GetFloatArray(Dictionary<string, object> map, string name, float scale) { }

	// RVA: 0x1436BFC Offset: 0x1436BFC VA: 0x1436BFC
	private static int[] GetIntArray(Dictionary<string, object> map, string name) { }

	// RVA: 0x142ECDC Offset: 0x142ECDC VA: 0x142ECDC
	private static float GetFloat(Dictionary<string, object> map, string name, float defaultValue) { }

	// RVA: 0x142F248 Offset: 0x142F248 VA: 0x142F248
	private static int GetInt(Dictionary<string, object> map, string name, int defaultValue) { }

	// RVA: 0x142EE84 Offset: 0x142EE84 VA: 0x142EE84
	private static bool GetBoolean(Dictionary<string, object> map, string name, bool defaultValue) { }

	// RVA: 0x142EDB8 Offset: 0x142EDB8 VA: 0x142EDB8
	private static string GetString(Dictionary<string, object> map, string name, string defaultValue) { }

	// RVA: 0x142F0EC Offset: 0x142F0EC VA: 0x142F0EC
	private static float ToColor(string hexString, int colorIndex, int expectedLength = 8) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class LinkedMesh // TypeDefIndex: 41917
{

	// Fields
	internal string parent; // 0x10
	internal string skin; // 0x18
	internal int slotIndex; // 0x20
	internal MeshAttachment mesh; // 0x28
	internal bool inheritDeform; // 0x30

	// Methods

	// RVA: 0x1436934 Offset: 0x1436934 VA: 0x1436934
	public void .ctor(MeshAttachment mesh, string skin, int slotIndex, string parent, bool inheritDeform) { }
}
