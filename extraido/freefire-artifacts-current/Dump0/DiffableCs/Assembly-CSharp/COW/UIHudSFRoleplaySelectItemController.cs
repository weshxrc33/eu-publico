// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSFRoleplaySelectItemController : UIBaseController // TypeDefIndex: 19151
{

	// Fields
	private UIHudSFRoleplaySelectItemView m_View; // 0xB0
	private UIHudSFRoleplaySelectItemController.EActionState m_EActionState; // 0xB8
	private uint m_RoleID; // 0xBC
	private const uint m_SelectBtnLabelColorNormal = 85469695;
	private const uint m_SelectBtnLabelColorSelected = 285212141;
	private const uint m_SelectBtnLabelColorFull = 85469695;
	private const uint m_NumIconColorFull = 285174328;
	private const uint m_NumIconColorSelected = 16753407;
	private const uint m_NumIconColorNormal = 535887722;
	private const uint m_NumLabelColorFull = 285174328;
	private const uint m_NumLabelColorSelected = 16753407;
	private const uint m_NumLabelColorNormal = 520094212;

	// Properties
	public uint RoleID { get; }

	// Methods

	// RVA: 0x2A5CC28 Offset: 0x2A5CC28 VA: 0x2A5CC28
	public uint get_RoleID() { }

	// RVA: 0x2A5CC88 Offset: 0x2A5CC88 VA: 0x2A5CC88
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A5CD3C Offset: 0x2A5CD3C VA: 0x2A5CD3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A5CF70 Offset: 0x2A5CF70 VA: 0x2A5CF70
	private void OnSelectBtnClick() { }

	// RVA: 0x2A5D2C0 Offset: 0x2A5D2C0 VA: 0x2A5D2C0
	public void SetViewData(uint id) { }

	// RVA: 0x2A5DB68 Offset: 0x2A5DB68 VA: 0x2A5DB68
	public void .ctor() { }

	// RVA: 0x2A5DBF0 Offset: 0x2A5DBF0 VA: 0x2A5DBF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EActionState // TypeDefIndex: 19150
{

	// Fields
	public int value__; // 0x0
	public const UIHudSFRoleplaySelectItemController.EActionState Normal = 0;
	public const UIHudSFRoleplaySelectItemController.EActionState Selected = 1;
	public const UIHudSFRoleplaySelectItemController.EActionState Full = 2;
}
