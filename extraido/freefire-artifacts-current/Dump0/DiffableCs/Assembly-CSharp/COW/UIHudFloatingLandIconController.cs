// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFloatingLandIconController : UIBaseController // TypeDefIndex: 21380
{

	// Fields
	private UIHudFloatingLandIconView m_View; // 0xB0
	private int m_endTime; // 0xB8
	private int m_leftTime; // 0xBC
	private StringBuilder m_Timer; // 0xC0
	private int m_reviveCount; // 0xC8
	private LevelFloatingLand m_floatingLand; // 0xD0
	private Color m_normalColor; // 0xD8
	private Color m_warningColor; // 0xE8

	// Methods

	// RVA: 0x35134FC Offset: 0x35134FC VA: 0x35134FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x35135A8 Offset: 0x35135A8 VA: 0x35135A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3513C28 Offset: 0x3513C28 VA: 0x3513C28
	private void Update() { }

	// RVA: 0x35144E4 Offset: 0x35144E4 VA: 0x35144E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3513A78 Offset: 0x3513A78 VA: 0x3513A78
	private void OnPlayerReviveCountChanged() { }

	// RVA: 0x3514674 Offset: 0x3514674 VA: 0x3514674
	private void OnMatchEnd() { }

	// RVA: 0x35146E8 Offset: 0x35146E8 VA: 0x35146E8
	public void .ctor() { }

	// RVA: 0x3514770 Offset: 0x3514770 VA: 0x3514770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3514778 Offset: 0x3514778 VA: 0x3514778
	public void <>iFixBaseProxy_OnUIDestory() { }
}
