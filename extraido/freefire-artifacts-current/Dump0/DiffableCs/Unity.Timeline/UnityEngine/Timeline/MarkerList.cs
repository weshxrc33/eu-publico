// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[DefaultMember("Item")]
[Serializable]
internal struct MarkerList : ISerializationCallbackReceiver // TypeDefIndex: 43639
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private List<ScriptableObject> m_Objects; // 0x0
	[HideInInspector]
	private List<IMarker> m_Cache; // 0x8
	private bool m_CacheDirty; // 0x10
	private bool m_HasNotifications; // 0x11

	// Properties
	public List<IMarker> markers { get; }
	public int Count { get; }
	public IMarker Item { get; }

	// Methods

	// RVA: 0x8CF9E30 Offset: 0x8CF9E30 VA: 0x8CF9E30
	public List<IMarker> get_markers() { }

	// RVA: 0x8CF11E8 Offset: 0x8CF11E8 VA: 0x8CF11E8
	public void .ctor(int capacity) { }

	// RVA: 0x8CED618 Offset: 0x8CED618 VA: 0x8CED618
	public void Add(ScriptableObject item) { }

	// RVA: 0x8CEC44C Offset: 0x8CEC44C VA: 0x8CEC44C
	public bool Remove(IMarker item) { }

	// RVA: 0x8CED798 Offset: 0x8CED798 VA: 0x8CED798
	public bool Remove(ScriptableObject item, TimelineAsset timelineAsset, PlayableAsset thingToDirty) { }

	// RVA: 0x8CED59C Offset: 0x8CED59C VA: 0x8CED59C
	public void Clear() { }

	// RVA: 0x8CFA208 Offset: 0x8CFA208 VA: 0x8CFA208
	public bool Contains(ScriptableObject item) { }

	// RVA: 0x8CEC65C Offset: 0x8CEC65C VA: 0x8CEC65C
	public IEnumerable<IMarker> GetMarkers() { }

	// RVA: 0x8CEC680 Offset: 0x8CEC680 VA: 0x8CEC680
	public int get_Count() { }

	// RVA: 0x8CEC740 Offset: 0x8CEC740 VA: 0x8CEC740
	public IMarker get_Item(int idx) { }

	// RVA: 0x8CFA3B8 Offset: 0x8CFA3B8 VA: 0x8CFA3B8
	public List<ScriptableObject> GetRawMarkerList() { }

	// RVA: 0x8CEC0C0 Offset: 0x8CEC0C0 VA: 0x8CEC0C0
	public IMarker CreateMarker(Type type, double time, TrackAsset owner) { }

	// RVA: 0x8CF11C4 Offset: 0x8CF11C4 VA: 0x8CF11C4
	public bool HasNotifications() { }

	// RVA: 0x8CFA3F8 Offset: 0x8CFA3F8 VA: 0x8CFA3F8 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8CFA400 Offset: 0x8CFA400 VA: 0x8CFA400 Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x8CF9E54 Offset: 0x8CF9E54 VA: 0x8CF9E54
	private void BuildCache() { }
}
