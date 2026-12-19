// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudLobbySocialPrivilegeRemainTimeController : UIBaseController // TypeDefIndex: 17428
{

	// Fields
	private UIHudLobbySocialPrivilegeRemainTimeView m_View; // 0xB0
	private ulong m_CurrentEndUnix; // 0xB8
	private uint m_CurrentDataId; // 0xC0
	public const uint VISIBILITY_STATE_EVENT = 268435456;
	public const string LocKeyRemainTime1 = "T_54_ZP_NINTH_SYS_EXPIRED1";
	public const string LocKeyRemainTime2 = "T_54_ZP_NINTH_SYS_EXPIRED2";

	// Methods

	// RVA: 0x22537AC Offset: 0x22537AC VA: 0x22537AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2253860 Offset: 0x2253860 VA: 0x2253860 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22539DC Offset: 0x22539DC VA: 0x22539DC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2253B28 Offset: 0x2253B28 VA: 0x2253B28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2253CF0 Offset: 0x2253CF0 VA: 0x2253CF0
	private void OnSetVisible(UiLobbySocialPrivilegeRemainTimeContext ctx) { }

	// RVA: 0x2254210 Offset: 0x2254210 VA: 0x2254210
	private LGDPEFPFOBK GetPrivilegeItem(uint dataid) { }

	// RVA: 0x225419C Offset: 0x225419C VA: 0x225419C
	private void SetVisible(bool visible) { }

	// RVA: 0x225435C Offset: 0x225435C VA: 0x225435C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22543E4 Offset: 0x22543E4 VA: 0x22543E4
	private void <OnSetVisible>b__10_0() { }

	// RVA: 0x2254408 Offset: 0x2254408 VA: 0x2254408
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2254410 Offset: 0x2254410 VA: 0x2254410
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2254418 Offset: 0x2254418 VA: 0x2254418
	public void <>iFixBaseProxy_OnUIDestory() { }
}
