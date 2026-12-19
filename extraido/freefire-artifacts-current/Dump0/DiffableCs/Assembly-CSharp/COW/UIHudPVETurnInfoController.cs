// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPVETurnInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18385
{

	// Fields
	private UIHudPVETurnInfoView m_View; // 0xB0
	private uint m_delcayCall; // 0xB8

	// Methods

	// RVA: 0x274C16C Offset: 0x274C16C VA: 0x274C16C
	public static ResourceID GetResourceID() { }

	// RVA: 0x274C218 Offset: 0x274C218 VA: 0x274C218 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x274C628 Offset: 0x274C628 VA: 0x274C628 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x274C7D0 Offset: 0x274C7D0 VA: 0x274C7D0
	private void PlayerMidAnimation(byte turn) { }

	// RVA: 0x274CA20 Offset: 0x274CA20 VA: 0x274CA20
	private void OnNewRoundStart(byte data) { }

	// RVA: 0x274CA8C Offset: 0x274CA8C VA: 0x274CA8C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x274CCE4 Offset: 0x274CCE4 VA: 0x274CCE4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x274CD70 Offset: 0x274CD70 VA: 0x274CD70
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x274CDF8 Offset: 0x274CDF8 VA: 0x274CDF8
	private void <PlayerMidAnimation>b__5_0() { }

	// RVA: 0x274CE24 Offset: 0x274CE24 VA: 0x274CE24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x274CE2C Offset: 0x274CE2C VA: 0x274CE2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
