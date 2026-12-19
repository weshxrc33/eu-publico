// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunPrivilegeItemController : UIBaseController // TypeDefIndex: 16661
{

	// Fields
	private UIEvoGunPrivilegeItemView m_View; // 0xB0
	private EvoGunPrivilegeItemData m_Data; // 0xB8
	private Action<UIEvoGunPrivilegeItemController> m_ClickHandler; // 0xC0
	private GameObject m_UnlockVFX; // 0xC8

	// Properties
	public EvoGunPrivilegeItemData Data { get; }
	public PrivilegeKey Key { get; }
	public UIWidget RootWidget { get; }

	// Methods

	// RVA: 0x1E9BBE0 Offset: 0x1E9BBE0 VA: 0x1E9BBE0
	public EvoGunPrivilegeItemData get_Data() { }

	// RVA: 0x1E9BC38 Offset: 0x1E9BC38 VA: 0x1E9BC38
	public PrivilegeKey get_Key() { }

	// RVA: 0x1E9BCA8 Offset: 0x1E9BCA8 VA: 0x1E9BCA8
	public UIWidget get_RootWidget() { }

	// RVA: 0x1E9BD08 Offset: 0x1E9BD08 VA: 0x1E9BD08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E9BDBC Offset: 0x1E9BDBC VA: 0x1E9BDBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E9C138 Offset: 0x1E9C138 VA: 0x1E9C138 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E9C278 Offset: 0x1E9C278 VA: 0x1E9C278
	private void OnDisable() { }

	// RVA: 0x1E9C2DC Offset: 0x1E9C2DC VA: 0x1E9C2DC
	public void SetUnlockFeedbackActive(bool active) { }

	// RVA: 0x1E9C4E8 Offset: 0x1E9C4E8 VA: 0x1E9C4E8
	public void SetData(EvoGunPrivilegeItemData data, bool isEvoGun1, UIScrollView scrollView, Action<UIEvoGunPrivilegeItemController> clickHandler) { }

	// RVA: 0x1E9BFFC Offset: 0x1E9BFFC VA: 0x1E9BFFC
	public void SetSelected(bool selected) { }

	// RVA: 0x1E9CBCC Offset: 0x1E9CBCC VA: 0x1E9CBCC
	public void SetPreviewClaimState(bool isOwned) { }

	// RVA: 0x1E9CCA4 Offset: 0x1E9CCA4 VA: 0x1E9CCA4
	public void SetArcOffsetX(float x) { }

	// RVA: 0x1E9CA80 Offset: 0x1E9CA80 VA: 0x1E9CA80
	public void SetAlpha(float alpha) { }

	// RVA: 0x1E9CDF8 Offset: 0x1E9CDF8 VA: 0x1E9CDF8
	private void OnItemClick() { }

	// RVA: 0x1E9CE80 Offset: 0x1E9CE80 VA: 0x1E9CE80
	public void .ctor() { }

	// RVA: 0x1E9CF08 Offset: 0x1E9CF08 VA: 0x1E9CF08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E9CF10 Offset: 0x1E9CF10 VA: 0x1E9CF10
	public void <>iFixBaseProxy_OnUIDestory() { }
}
