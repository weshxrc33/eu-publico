// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class PrefabControlPlayable : PlayableBehaviour // TypeDefIndex: 43658
{

	// Fields
	private GameObject m_Instance; // 0x10

	// Properties
	public GameObject prefabInstance { get; }

	// Methods

	// RVA: 0x8CFDDB4 Offset: 0x8CFDDB4 VA: 0x8CFDDB4
	public static ScriptPlayable<PrefabControlPlayable> Create(PlayableGraph graph, GameObject prefabGameObject, Transform parentTransform) { }

	// RVA: 0x8CFE204 Offset: 0x8CFE204 VA: 0x8CFE204
	public GameObject get_prefabInstance() { }

	// RVA: 0x8CFDF08 Offset: 0x8CFDF08 VA: 0x8CFDF08
	public GameObject Initialize(GameObject prefabGameObject, Transform parentTransform) { }

	// RVA: 0x8CFE5C0 Offset: 0x8CFE5C0 VA: 0x8CFE5C0 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8CFE700 Offset: 0x8CFE700 VA: 0x8CFE700 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFE7BC Offset: 0x8CFE7BC VA: 0x8CFE7BC Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFE20C Offset: 0x8CFE20C VA: 0x8CFE20C
	private static void SetHideFlagsRecursive(GameObject gameObject) { }

	// RVA: 0x8CFE890 Offset: 0x8CFE890 VA: 0x8CFE890
	public void .ctor() { }
}
