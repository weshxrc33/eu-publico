// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombHintController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21161
{

	// Fields
	private UIModelMatch m_MatchModel; // 0xB0
	private UIHudBombHintView m_View; // 0xB8
	public Color iconTintWhiteColor; // 0xC0
	public Color iconTintYellowColor; // 0xD0
	private uint m_DelayCall; // 0xE0
	private ACPGEAIIJJM m_BombGame; // 0xE8

	// Methods

	// RVA: 0x34176C0 Offset: 0x34176C0 VA: 0x34176C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x341776C Offset: 0x341776C VA: 0x341776C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3417A80 Offset: 0x3417A80 VA: 0x3417A80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3417AF8 Offset: 0x3417AF8 VA: 0x3417AF8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3417B84 Offset: 0x3417B84 VA: 0x3417B84 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x341813C Offset: 0x341813C VA: 0x341813C
	private void UpdateHintInfo(BombModeNotification notification, bool needAutoHide = true) { }

	// RVA: 0x34185AC Offset: 0x34185AC VA: 0x34185AC
	private void On3PPreparation(object[] data) { }

	// RVA: 0x3418934 Offset: 0x3418934 VA: 0x3418934
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34189C0 Offset: 0x34189C0 VA: 0x34189C0
	private void <UpdateHintInfo>b__11_0() { }

	// RVA: 0x3418A3C Offset: 0x3418A3C VA: 0x3418A3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3418A44 Offset: 0x3418A44 VA: 0x3418A44
	public void <>iFixBaseProxy_OnUIDestory() { }
}
