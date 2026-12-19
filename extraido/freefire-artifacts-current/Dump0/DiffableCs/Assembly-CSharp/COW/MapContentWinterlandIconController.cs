// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class MapContentWinterlandIconController : UIManagedMapContentIconController // TypeDefIndex: 18007
{

	// Fields
	private MapContentWinterlandIconView m_View; // 0xB0
	private Nullable<uint> m_IslandState; // 0xB8
	private Vector3 m_CurMapLocalPos; // 0xC0
	private Func<Vector3, float, Nullable<Vector3>> m_CalEdgeWorldPos; // 0xD0
	private Nullable<Vector3> m_CurViewWorldPos; // 0xD8
	private float m_HideArrorTime; // 0xE8

	// Methods

	// RVA: 0x254D3B0 Offset: 0x254D3B0 VA: 0x254D3B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x254D464 Offset: 0x254D464 VA: 0x254D464 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x254D600 Offset: 0x254D600 VA: 0x254D600 Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x254D66C Offset: 0x254D66C VA: 0x254D66C Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x254D6FC Offset: 0x254D6FC VA: 0x254D6FC
	public void SetCalEdgePosAction(Func<Vector3, float, Nullable<Vector3>> getEdgeIntersectPoint) { }

	// RVA: 0x254D76C Offset: 0x254D76C VA: 0x254D76C
	public uint GetLevelObjectId() { }

	// RVA: 0x254D814 Offset: 0x254D814 VA: 0x254D814 Slot: 62
	public override void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x254D918 Offset: 0x254D918 VA: 0x254D918 Slot: 65
	public override bool IconBoundsContainsPos(Vector3 position) { }

	// RVA: 0x254DA20 Offset: 0x254DA20 VA: 0x254DA20 Slot: 66
	protected override Nullable<Bounds> GetIconBounds() { }

	// RVA: 0x254DB0C Offset: 0x254DB0C VA: 0x254DB0C
	private void UpdateEdgePos(DLNJLHLBPHC state, bool stateChanged) { }

	// RVA: 0x254DFA8 Offset: 0x254DFA8 VA: 0x254DFA8
	public void SetIslandState(DLNJLHLBPHC state, Vector3 mapPos, Nullable<Vector3> viewWorldPos) { }

	// RVA: 0x254E154 Offset: 0x254E154 VA: 0x254E154
	public void .ctor() { }

	// RVA: 0x254E15C Offset: 0x254E15C VA: 0x254E15C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x254E164 Offset: 0x254E164 VA: 0x254E164
	public void <>iFixBaseProxy_SetViewData(object P0) { }

	// RVA: 0x254E16C Offset: 0x254E16C VA: 0x254E16C
	public void <>iFixBaseProxy_SetLocalScale(Vector3 P0) { }

	// RVA: 0x254E174 Offset: 0x254E174 VA: 0x254E174
	public bool <>iFixBaseProxy_IconBoundsContainsPos(Vector3 P0) { }

	// RVA: 0x254E17C Offset: 0x254E17C VA: 0x254E17C
	public Nullable<Bounds> <>iFixBaseProxy_GetIconBounds() { }
}
