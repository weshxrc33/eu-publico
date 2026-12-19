// Dll : Assembly-CSharp.dll
// Namespace: 
public class LightmapTextureInfoPatch : MonoBehaviour // TypeDefIndex: 443
{

	// Fields
	public StreamPrefabSource patchType; // 0x20
	public int patchIndex; // 0x24
	public int[] lightmapIndexes; // 0x28
	public Texture2D[] lightmaps; // 0x30
	public Texture2D[] shadowmasks; // 0x38

	// Methods

	// RVA: 0x353227C Offset: 0x353227C VA: 0x353227C
	private void Awake() { }

	// RVA: 0x3532594 Offset: 0x3532594 VA: 0x3532594
	private void OnDestroy() { }

	// RVA: 0x3532764 Offset: 0x3532764 VA: 0x3532764
	public void .ctor() { }
}
