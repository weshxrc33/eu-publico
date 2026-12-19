// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisAreaInfoController : UIBaseController // TypeDefIndex: 17946
{

	// Fields
	private UIHudMetropolisAreaInfoView m_View; // 0xB0
	private EOCMLAPAEPL m_AreaInfo; // 0xB8
	private UITimeLabelHelper m_TimeHelper; // 0xC0

	// Properties
	public uint AreaID { get; }

	// Methods

	// RVA: 0x24FDB30 Offset: 0x24FDB30 VA: 0x24FDB30
	public uint get_AreaID() { }

	// RVA: 0x24FDBA8 Offset: 0x24FDBA8 VA: 0x24FDBA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24FDC54 Offset: 0x24FDC54 VA: 0x24FDC54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24FDE30 Offset: 0x24FDE30 VA: 0x24FDE30
	public void SetAreaInfo(EOCMLAPAEPL info) { }

	// RVA: 0x24FDF04 Offset: 0x24FDF04 VA: 0x24FDF04
	public void UpdateAreaState() { }

	// RVA: 0x24FE080 Offset: 0x24FE080 VA: 0x24FE080
	public void UpdatePlayerCount() { }

	// RVA: 0x24FE154 Offset: 0x24FE154 VA: 0x24FE154
	public void UpdateAreaStateEndTime() { }

	// RVA: 0x24FE340 Offset: 0x24FE340 VA: 0x24FE340
	public void Update() { }

	// RVA: 0x24FE3A8 Offset: 0x24FE3A8 VA: 0x24FE3A8
	public void .ctor() { }

	// RVA: 0x24FE430 Offset: 0x24FE430 VA: 0x24FE430
	public void <>iFixBaseProxy_OnUIInit() { }
}
