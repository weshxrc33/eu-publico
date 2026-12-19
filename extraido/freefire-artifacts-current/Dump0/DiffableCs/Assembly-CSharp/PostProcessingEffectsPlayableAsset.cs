// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PostProcessingEffectsPlayableAsset : PlayableAsset // TypeDefIndex: 287
{

	// Fields
	public bool tint; // 0x18
	public bool invert; // 0x19
	[Range(0, 1)]
	public float minInput; // 0x1C
	[Range(0, 1)]
	public float maxInput; // 0x20

	// Methods

	// RVA: 0x1FD7E04 Offset: 0x1FD7E04 VA: 0x1FD7E04 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1FD7F54 Offset: 0x1FD7F54 VA: 0x1FD7F54
	public void .ctor() { }
}
