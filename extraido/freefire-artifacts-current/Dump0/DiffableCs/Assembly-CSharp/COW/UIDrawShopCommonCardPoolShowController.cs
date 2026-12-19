// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopCommonCardPoolShowController : UIBaseController // TypeDefIndex: 20375
{

	// Fields
	private UIDrawShopCommonCardPoolShowView m_View; // 0xB0
	private string m_CurrentShowClipName; // 0xB8

	// Methods

	// RVA: 0x30518A4 Offset: 0x30518A4 VA: 0x30518A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x304CD94 Offset: 0x304CD94 VA: 0x304CD94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x304CFBC Offset: 0x304CFBC VA: 0x304CFBC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x304D0AC Offset: 0x304D0AC VA: 0x304D0AC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x304D19C Offset: 0x304D19C VA: 0x304D19C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3051958 Offset: 0x3051958 VA: 0x3051958
	public void SetViewData() { }

	// RVA: 0x304D908 Offset: 0x304D908 VA: 0x304D908 Slot: 56
	public virtual void PlaySingleShow() { }

	// RVA: 0x304D9F8 Offset: 0x304D9F8 VA: 0x304D9F8 Slot: 57
	public virtual void PlayMultiShow() { }

	// RVA: 0x30519B4 Offset: 0x30519B4 VA: 0x30519B4 Slot: 58
	public virtual void SkipShowAnimation() { }

	// RVA: 0x304DAE0 Offset: 0x304DAE0 VA: 0x304DAE0 Slot: 59
	protected virtual Animation GetShowAnimation() { }

	// RVA: 0x304DBD0 Offset: 0x304DBD0 VA: 0x304DBD0 Slot: 60
	protected virtual string GetSingleShowClipName() { }

	// RVA: 0x304DCD0 Offset: 0x304DCD0 VA: 0x304DCD0 Slot: 61
	protected virtual string GetMultiShowClipName() { }

	// RVA: 0x304D2DC Offset: 0x304D2DC VA: 0x304D2DC
	protected void PlayShowAnimation(string clipName) { }

	// RVA: 0x304D6B8 Offset: 0x304D6B8 VA: 0x304D6B8
	public void .ctor() { }

	// RVA: 0x3051B18 Offset: 0x3051B18 VA: 0x3051B18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3051B20 Offset: 0x3051B20 VA: 0x3051B20
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3051B28 Offset: 0x3051B28 VA: 0x3051B28
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3051B30 Offset: 0x3051B30 VA: 0x3051B30
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
