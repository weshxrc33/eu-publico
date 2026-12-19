// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AdditiveEffectPlayableAsset : PlayableAsset // TypeDefIndex: 739
{

	// Fields
	public Material OverideMaterial; // 0x18
	public bool IsTransparent; // 0x20
	public GameObject EditorRigObject; // 0x28
	public string EditorRigObjectName; // 0x30
	[SerializeField]
	private List<SkinnedMeshRenderer> m_CachedRenderers; // 0x38
	public bool EnableTweenMaterialProperty; // 0x40
	public List<TweenMaterialPropertyConfig> TweenConfigs; // 0x48

	// Methods

	// RVA: 0x62C1B74 Offset: 0x62C1B74 VA: 0x62C1B74 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x62C1EFC Offset: 0x62C1EFC VA: 0x62C1EFC
	public void .ctor() { }
}
