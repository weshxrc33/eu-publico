// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClothPrivilegeController : UIBaseController // TypeDefIndex: 20156
{

	// Fields
	private UIClothPrivilegeItemView m_View; // 0xB0

	// Methods

	// RVA: 0x2F6BDB0 Offset: 0x2F6BDB0 VA: 0x2F6BDB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F6BE5C Offset: 0x2F6BE5C VA: 0x2F6BE5C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(2)]
	// RVA: 0x2F6BFF8 Offset: 0x2F6BFF8 VA: 0x2F6BFF8
	public void SetData(TeamClothPrivilegeDetail privilege) { }

	[IDTag(1)]
	// RVA: 0x2F6C0E8 Offset: 0x2F6C0E8 VA: 0x2F6C0E8
	public void SetData(CollectionPrivilegeTagData privilege) { }

	[IDTag(0)]
	// RVA: 0x2F6C1D0 Offset: 0x2F6C1D0 VA: 0x2F6C1D0
	public void SetData(ResourceID icon, string desc) { }

	// RVA: 0x2F6C2E8 Offset: 0x2F6C2E8 VA: 0x2F6C2E8
	public void SetDataWithParams(ResourceID icon, string desc, uint param, uint param2) { }

	// RVA: 0x2F6C51C Offset: 0x2F6C51C VA: 0x2F6C51C
	public int GetHeight() { }

	// RVA: 0x2F6C640 Offset: 0x2F6C640 VA: 0x2F6C640
	public Vector2 GetMaxMinY() { }

	// RVA: 0x2F6C7F8 Offset: 0x2F6C7F8 VA: 0x2F6C7F8
	public Vector3[] GetLabelCornerWorldPos() { }

	// RVA: 0x2F6CA48 Offset: 0x2F6CA48 VA: 0x2F6CA48
	public void .ctor() { }

	// RVA: 0x2F6CAD0 Offset: 0x2F6CAD0 VA: 0x2F6CAD0
	public void <>iFixBaseProxy_OnUIInit() { }
}
