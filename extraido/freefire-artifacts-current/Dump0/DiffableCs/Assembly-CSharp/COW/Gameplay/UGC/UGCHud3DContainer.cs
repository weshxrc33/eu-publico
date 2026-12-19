// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHud3DContainer : UGCHudWidget // TypeDefIndex: 33559
{

	// Fields
	protected string m_ResourceID; // 0x118
	public Transform m_PositionNode; // 0x120
	public Transform m_ScaleNode; // 0x128
	public Transform m_RotationNode; // 0x130
	public Transform m_LayerNode; // 0x138
	private GameObject m_Instance; // 0x140
	private Vector3 m_Scale; // 0x148
	private Vector3 m_Rotation; // 0x154
	private Vector3 m_Position; // 0x160
	private Vector2Int m_BaseDepth; // 0x16C
	public bool m_NeedRefreshLayer; // 0x174

	// Properties
	public string ResourceID { get; set; }
	public GameObject Instance { get; set; }
	public Vector3 Scale { get; set; }
	public Vector3 Rotation3D { get; set; }
	public Vector3 Position3D { get; set; }

	// Methods

	// RVA: 0x59C8078 Offset: 0x59C8078 VA: 0x59C8078
	public string get_ResourceID() { }

	// RVA: 0x59C80D8 Offset: 0x59C80D8 VA: 0x59C80D8
	public void set_ResourceID(string value) { }

	// RVA: 0x59C8148 Offset: 0x59C8148 VA: 0x59C8148
	public GameObject get_Instance() { }

	// RVA: 0x59C81A8 Offset: 0x59C81A8 VA: 0x59C81A8
	public void set_Instance(GameObject value) { }

	// RVA: 0x59C8218 Offset: 0x59C8218 VA: 0x59C8218
	public Vector3 get_Scale() { }

	// RVA: 0x59C8284 Offset: 0x59C8284 VA: 0x59C8284
	public void set_Scale(Vector3 value) { }

	// RVA: 0x59C83AC Offset: 0x59C83AC VA: 0x59C83AC
	public Vector3 get_Rotation3D() { }

	// RVA: 0x59C8418 Offset: 0x59C8418 VA: 0x59C8418
	public void set_Rotation3D(Vector3 value) { }

	// RVA: 0x59C8540 Offset: 0x59C8540 VA: 0x59C8540
	public Vector3 get_Position3D() { }

	// RVA: 0x59C85AC Offset: 0x59C85AC VA: 0x59C85AC
	public void set_Position3D(Vector3 value) { }

	// RVA: 0x59C86D4 Offset: 0x59C86D4 VA: 0x59C86D4 Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59C88D0 Offset: 0x59C88D0 VA: 0x59C88D0 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59C8930 Offset: 0x59C8930 VA: 0x59C8930
	public void DestroyInstance() { }

	// RVA: 0x59C8B0C Offset: 0x59C8B0C VA: 0x59C8B0C
	public void SetInstanceLayer() { }

	// RVA: 0x59C8D7C Offset: 0x59C8D7C VA: 0x59C8D7C
	private void Update() { }

	// RVA: 0x59C8EA4 Offset: 0x59C8EA4 VA: 0x59C8EA4 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59C90B0 Offset: 0x59C90B0 VA: 0x59C90B0 Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59C9640 Offset: 0x59C9640 VA: 0x59C9640
	public void .ctor() { }

	// RVA: 0x59C96AC Offset: 0x59C96AC VA: 0x59C96AC
	public void <>iFixBaseProxy_SetParentHasChanged() { }

	// RVA: 0x59C96B0 Offset: 0x59C96B0 VA: 0x59C96B0
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59C970C Offset: 0x59C970C VA: 0x59C970C
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59C9714 Offset: 0x59C9714 VA: 0x59C9714
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }
}
