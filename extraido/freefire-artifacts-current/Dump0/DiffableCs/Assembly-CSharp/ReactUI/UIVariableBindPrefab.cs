// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Prefab")]
public sealed class UIVariableBindPrefab : UIVariableBind // TypeDefIndex: 2514
{

	// Fields
	private static ResourceManager m_Res; // 0x0
	[SerializeField]
	[VariableName]
	private string prefabResourceID; // 0x40
	[SerializeField]
	[VariableName]
	private string prefabScale; // 0x48
	[VariableName]
	[SerializeField()]
	private string prefabRotateYaw; // 0x50
	[VariableName]
	[SerializeField()]
	private string prefabRotatePitch; // 0x58
	private UIVariable prefabResIDVariable; // 0x60
	private UIVariable prefabScaleVariable; // 0x68
	private UIVariable prefabRotYawVariable; // 0x70
	private UIVariable prefabRotPitchVariable; // 0x78
	protected Vector3 m_childScale; // 0x80
	protected Vector3 m_childEmuler; // 0x8C
	private GameObject m_instObject; // 0x98
	private float m_maxDuration; // 0xA0
	private float m_nextReplayTime; // 0xA4
	private Renderer[] CacheRenders; // 0xA8
	public Color m_color; // 0xB0

	// Methods

	// RVA: 0x23262E0 Offset: 0x23262E0 VA: 0x23262E0 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2326968 Offset: 0x2326968 VA: 0x2326968 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x232700C Offset: 0x232700C VA: 0x232700C
	private void RefreshScaleRot() { }

	// RVA: 0x2327194 Offset: 0x2327194 VA: 0x2327194
	private void Update() { }

	// RVA: 0x2327284 Offset: 0x2327284 VA: 0x2327284
	public void RefreshPrefab() { }

	// RVA: 0x23277C8 Offset: 0x23277C8 VA: 0x23277C8
	public void .ctor() { }

	// RVA: 0x23278C8 Offset: 0x23278C8 VA: 0x23278C8
	private static void .cctor() { }
}
