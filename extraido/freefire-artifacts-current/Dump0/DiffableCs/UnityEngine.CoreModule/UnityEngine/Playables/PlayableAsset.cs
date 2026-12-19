// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[AssetFileNameExtension("playable")]
[RequiredByNativeCode]
[Serializable]
public abstract class PlayableAsset : ScriptableObject, IPlayableAsset // TypeDefIndex: 42799
{

	// Properties
	public virtual double duration { get; }
	public virtual IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	//  Slot: 6
	public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

	// RVA: 0x8DC2F60 Offset: 0x8DC2F60 VA: 0x8DC2F60 Slot: 7
	public virtual double get_duration() { }

	// RVA: 0x8DC2FDC Offset: 0x8DC2FDC VA: 0x8DC2FDC Slot: 8
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[RequiredByNativeCode]
	// RVA: 0x8DC3058 Offset: 0x8DC3058 VA: 0x8DC3058
	internal static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC31B8 Offset: 0x8DC31B8 VA: 0x8DC31B8
	internal static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble) { }

	// RVA: 0x8DC3200 Offset: 0x8DC3200 VA: 0x8DC3200
	protected void .ctor() { }
}
