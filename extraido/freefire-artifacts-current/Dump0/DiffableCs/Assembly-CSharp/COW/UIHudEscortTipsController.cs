// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEscortTipsController : UIBaseController // TypeDefIndex: 21356
{

	// Fields
	private UIHudEscortTipsView m_View; // 0xB0
	private TweenAlpha m_FadeInAlpha; // 0xB8
	private TweenAlpha m_FadeOutAlpha; // 0xC0
	private uint m_ShowDelayCallID; // 0xC8
	private uint m_HideDelayCallID; // 0xCC
	private float m_ShowTime; // 0xD0
	private Color Team1Color; // 0xD4
	private Color Team2Color; // 0xE4

	// Methods

	// RVA: 0x34F6530 Offset: 0x34F6530 VA: 0x34F6530
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F65DC Offset: 0x34F65DC VA: 0x34F65DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F6848 Offset: 0x34F6848 VA: 0x34F6848 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34F69D4 Offset: 0x34F69D4 VA: 0x34F69D4
	private void ShowTips() { }

	// RVA: 0x34F6B40 Offset: 0x34F6B40 VA: 0x34F6B40
	private void HideTips() { }

	// RVA: 0x34F6BB0 Offset: 0x34F6BB0 VA: 0x34F6BB0
	public void SetData(string content, HMGPJFPFGNN playerid) { }

	// RVA: 0x34F6DE8 Offset: 0x34F6DE8 VA: 0x34F6DE8
	private void SetTeamColor(HMGPJFPFGNN playerid) { }

	// RVA: 0x34F68B4 Offset: 0x34F68B4 VA: 0x34F68B4
	public void ClearData() { }

	// RVA: 0x34F6F14 Offset: 0x34F6F14 VA: 0x34F6F14
	public void .ctor() { }

	// RVA: 0x34F6FAC Offset: 0x34F6FAC VA: 0x34F6FAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F6FB4 Offset: 0x34F6FB4 VA: 0x34F6FB4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
