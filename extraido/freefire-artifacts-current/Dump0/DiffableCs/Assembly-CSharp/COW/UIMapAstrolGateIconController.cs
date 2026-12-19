// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMapAstrolGateIconController : UIBaseController // TypeDefIndex: 22699
{

	// Fields
	private UIMapAstrolGateIconView m_View; // 0xB0
	private bool m_IsSelected; // 0xB8
	private uint m_AstrolGateID; // 0xBC
	private Vector3 m_WorldPosition; // 0xC0

	// Properties
	public uint AstrolGateID { get; }
	public Vector3 WorldPosition { get; }

	// Methods

	// RVA: 0x3C1C078 Offset: 0x3C1C078 VA: 0x3C1C078
	public uint get_AstrolGateID() { }

	// RVA: 0x3C1C0D8 Offset: 0x3C1C0D8 VA: 0x3C1C0D8
	public Vector3 get_WorldPosition() { }

	// RVA: 0x3C1C140 Offset: 0x3C1C140 VA: 0x3C1C140
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1C1F4 Offset: 0x3C1C1F4 VA: 0x3C1C1F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1C74C Offset: 0x3C1C74C VA: 0x3C1C74C
	public void SetData(uint astrolGateID, Vector3 worldPosition) { }

	// RVA: 0x3C1C7EC Offset: 0x3C1C7EC VA: 0x3C1C7EC
	public void SetSelectedState(bool isSelected) { }

	// RVA: 0x3C1C3C8 Offset: 0x3C1C3C8 VA: 0x3C1C3C8
	private void UpdateIcon() { }

	// RVA: 0x3C1C870 Offset: 0x3C1C870 VA: 0x3C1C870
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3C1CA04 Offset: 0x3C1CA04 VA: 0x3C1CA04
	public void .ctor() { }

	// RVA: 0x3C1CAC0 Offset: 0x3C1CAC0 VA: 0x3C1CAC0
	public void <>iFixBaseProxy_OnUIInit() { }
}
