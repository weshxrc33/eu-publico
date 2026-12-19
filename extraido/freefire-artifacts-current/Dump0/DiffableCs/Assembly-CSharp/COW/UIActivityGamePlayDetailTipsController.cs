// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayDetailTipsController : UIPopupWindowController // TypeDefIndex: 15339
{

	// Fields
	protected GameObject m_Content; // 0xF0
	protected UINetworkTexture m_CdnTexture; // 0xF8
	protected UILabel m_DescLabel; // 0x100
	protected UIButton m_Mask; // 0x108
	protected UIRoot m_UIRoot; // 0x110
	protected const float m_HeightSpace = 40;
	protected const float m_WidthSpace = 40;
	protected IActivityGamePlayContext m_Context; // 0x118
	protected BigEventGameplayTipsSettingDesc m_Desc; // 0x120

	// Methods

	// RVA: 0x1949350 Offset: 0x1949350 VA: 0x1949350
	public static ResourceID GetResourceID() { }

	//  Slot: 78
	protected abstract void InitComponents();

	// RVA: 0x19493F4 Offset: 0x19493F4 VA: 0x19493F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1949644 Offset: 0x1949644 VA: 0x1949644 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x194969C Offset: 0x194969C VA: 0x194969C
	public void SetViewData(Vector3 itemPos, IActivityGamePlayContext context, BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x19499F4 Offset: 0x19499F4 VA: 0x19499F4
	private void SetPosition(Vector3 itemPos) { }

	// RVA: 0x1949D4C Offset: 0x1949D4C VA: 0x1949D4C
	protected void .ctor() { }

	// RVA: 0x1949D54 Offset: 0x1949D54 VA: 0x1949D54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1949D5C Offset: 0x1949D5C VA: 0x1949D5C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
