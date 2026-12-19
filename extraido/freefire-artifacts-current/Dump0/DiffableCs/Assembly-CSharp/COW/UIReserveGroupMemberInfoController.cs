// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIReserveGroupMemberInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23275
{

	// Fields
	private static readonly float[] m_FakeMemberScale; // 0x0
	private static readonly float[] m_PentaFakeMemberScale; // 0x8
	private UIReserveGroupMemberInfoView m_View; // 0xB0
	private GroupReservationShowInfo m_Info; // 0xB8
	private GameObject m_FakeMemberObj; // 0xC0

	// Methods

	// RVA: 0x3EF2780 Offset: 0x3EF2780 VA: 0x3EF2780
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EF282C Offset: 0x3EF282C VA: 0x3EF282C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EF2A68 Offset: 0x3EF2A68 VA: 0x3EF2A68 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EF2B7C Offset: 0x3EF2B7C VA: 0x3EF2B7C
	public void RefreshView(GroupReservationShowInfo info, int idx, Vector3 fakeMemberTrans) { }

	// RVA: 0x3EF2F64 Offset: 0x3EF2F64 VA: 0x3EF2F64
	private void RefreshTimeAndGameMode() { }

	// RVA: 0x3EF376C Offset: 0x3EF376C VA: 0x3EF376C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3EF3854 Offset: 0x3EF3854 VA: 0x3EF3854 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EF38E0 Offset: 0x3EF38E0 VA: 0x3EF38E0
	public void .ctor() { }

	// RVA: 0x3EF3968 Offset: 0x3EF3968 VA: 0x3EF3968
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3EF3A50 Offset: 0x3EF3A50 VA: 0x3EF3A50
	private bool <RefreshTimeAndGameMode>b__9_0(FriendAccountInfo x) { }

	// RVA: 0x3EF3A80 Offset: 0x3EF3A80 VA: 0x3EF3A80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EF3A88 Offset: 0x3EF3A88 VA: 0x3EF3A88
	public void <>iFixBaseProxy_OnUIDestory() { }
}
