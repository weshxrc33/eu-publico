// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanSponsorRecordController : UIPopupWindowController // TypeDefIndex: 13570
{

	// Fields
	private UIClanSponsorRecordView m_View; // 0xF0
	private CSClanPrivilegeRecordsRes m_Data; // 0xF8

	// Methods

	// RVA: 0x61A0A6C Offset: 0x61A0A6C VA: 0x61A0A6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x61A0B10 Offset: 0x61A0B10 VA: 0x61A0B10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x61A0EC0 Offset: 0x61A0EC0 VA: 0x61A0EC0
	public void SetViewData(CSClanPrivilegeRecordsRes data) { }

	// RVA: 0x61A0CA0 Offset: 0x61A0CA0 VA: 0x61A0CA0
	private void InitView() { }

	// RVA: 0x61A0D40 Offset: 0x61A0D40 VA: 0x61A0D40
	private void InitSponsorItemTemplate() { }

	// RVA: 0x61A1000 Offset: 0x61A1000 VA: 0x61A1000
	private void RefreshSponsorList() { }

	// RVA: 0x61A108C Offset: 0x61A108C VA: 0x61A108C
	private void RefreshCurrentSponsorList() { }

	// RVA: 0x61A1390 Offset: 0x61A1390 VA: 0x61A1390
	private void RefreshHistorySponsorList() { }

	// RVA: 0x61A16A8 Offset: 0x61A16A8 VA: 0x61A16A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x61A16B0 Offset: 0x61A16B0 VA: 0x61A16B0
	private UITable2.IUITable2Item <InitSponsorItemTemplate>b__7_0() { }

	[CompilerGenerated]
	// RVA: 0x61A17AC Offset: 0x61A17AC VA: 0x61A17AC
	private UITable2.IUITable2Item <InitSponsorItemTemplate>b__7_1() { }

	[CompilerGenerated]
	// RVA: 0x61A18A8 Offset: 0x61A18A8 VA: 0x61A18A8
	private UITable2.IUITable2Item <InitSponsorItemTemplate>b__7_2() { }

	// RVA: 0x61A195C Offset: 0x61A195C VA: 0x61A195C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClanSponsorRecordType // TypeDefIndex: 13569
{

	// Fields
	public int value__; // 0x0
	public const UIClanSponsorRecordController.EClanSponsorRecordType CurrentSponsorTitle = 0;
	public const UIClanSponsorRecordController.EClanSponsorRecordType HistorySponsorTitle = 1;
	public const UIClanSponsorRecordController.EClanSponsorRecordType SponsorItem = 2;
}
