// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudLobbySocialPrivilegeSubBtnController : UIBaseController // TypeDefIndex: 17430
{

	// Fields
	private UIHudLobbySocialPrivilegeSubBtnView m_View; // 0xB0
	private LobbySocialPropType m_SlotType; // 0xB8
	private uint m_DataId; // 0xBC
	private UIHudLobbySocialPrivilegeManager m_PrivilegePropMgr; // 0xC0
	private Action m_OnPrivilegeItemCountdownFinished; // 0xC8

	// Methods

	// RVA: 0x2254420 Offset: 0x2254420 VA: 0x2254420
	public static ResourceID GetResourceID() { }

	// RVA: 0x22544D4 Offset: 0x22544D4 VA: 0x22544D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2254650 Offset: 0x2254650 VA: 0x2254650 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x22547C8 Offset: 0x22547C8 VA: 0x22547C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x224E984 Offset: 0x224E984 VA: 0x224E984
	public void SetData(LobbySocialPropType slotType, string iconSprite, int count, uint dataId, UIHudLobbySocialPrivilegeManager privilegePropMgr, Action onPrivilegeItemCountdownFinished) { }

	// RVA: 0x224F93C Offset: 0x224F93C VA: 0x224F93C
	public void ClearCountdownFinishedCallback(List<uint> expiredItemIds) { }

	// RVA: 0x2254998 Offset: 0x2254998 VA: 0x2254998
	private void ApplyRemainTimeCountdown(uint dataId, UIHudLobbySocialPrivilegeManager privilegePropMgr) { }

	// RVA: 0x2254E44 Offset: 0x2254E44 VA: 0x2254E44
	private void OnBtnClick() { }

	// RVA: 0x2255098 Offset: 0x2255098 VA: 0x2255098
	public void LogClick(string posfix) { }

	// RVA: 0x22551F4 Offset: 0x22551F4 VA: 0x22551F4
	public void .ctor() { }

	// RVA: 0x225527C Offset: 0x225527C VA: 0x225527C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2255284 Offset: 0x2255284 VA: 0x2255284
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x225528C Offset: 0x225528C VA: 0x225528C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 17429
{

	// Fields
	public UIHudLobbySocialPrivilegeSubBtnController <>4__this; // 0x10
	public UIHudLobbySocialPrivilegeManager privilegePropMgr; // 0x18
	public uint dataId; // 0x20

	// Methods

	// RVA: 0x2254E3C Offset: 0x2254E3C VA: 0x2254E3C
	public void .ctor() { }

	// RVA: 0x2255294 Offset: 0x2255294 VA: 0x2255294
	internal void <ApplyRemainTimeCountdown>b__0() { }

	// RVA: 0x22553BC Offset: 0x22553BC VA: 0x22553BC
	internal void <ApplyRemainTimeCountdown>b__1() { }
}
