// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameMissionMiniInfoController : UIBaseController // TypeDefIndex: 20952
{

	// Fields
	private UIGameMissionMiniInfoView m_View; // 0xB0
	private PBOCCFHCAPB m_Mission; // 0xB8
	private JADJEHLMHDI m_GlobalMission; // 0xC0
	private CACODGOGADE m_OniMissionUIData; // 0xC8
	private float m_TimeCount; // 0xD0
	private bool m_HasTimeWaring; // 0xD4
	private UITable m_ParentTable; // 0xD8
	private MutableString m_CountdownStr; // 0xE0

	// Properties
	public int SortPriority { get; }

	// Methods

	// RVA: 0x3307E24 Offset: 0x3307E24 VA: 0x3307E24
	public int get_SortPriority() { }

	// RVA: 0x3307EC4 Offset: 0x3307EC4 VA: 0x3307EC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3307F70 Offset: 0x3307F70 VA: 0x3307F70 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3307FD0 Offset: 0x3307FD0 VA: 0x3307FD0
	public static bool DontDestroy() { }

	// RVA: 0x330801C Offset: 0x330801C VA: 0x330801C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3308198 Offset: 0x3308198 VA: 0x3308198 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33083E8 Offset: 0x33083E8 VA: 0x33083E8 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(0)]
	// RVA: 0x3308558 Offset: 0x3308558 VA: 0x3308558
	public void SetViewData(PBOCCFHCAPB mission, UITable parentTable) { }

	[IDTag(1)]
	// RVA: 0x3308704 Offset: 0x3308704 VA: 0x3308704
	public void SetViewData(JADJEHLMHDI mission, UITable parentTable) { }

	[IDTag(2)]
	// RVA: 0x3308890 Offset: 0x3308890 VA: 0x3308890
	public void SetViewData(CACODGOGADE mission, UITable parentTable) { }

	// RVA: 0x33089FC Offset: 0x33089FC VA: 0x33089FC
	private void Update() { }

	// RVA: 0x3308C54 Offset: 0x3308C54 VA: 0x3308C54
	private void UpdateOniMission() { }

	// RVA: 0x3308B94 Offset: 0x3308B94 VA: 0x3308B94
	private void UpdateGlobalMission() { }

	// RVA: 0x3308AAC Offset: 0x3308AAC VA: 0x3308AAC
	private void UpdateMission() { }

	// RVA: 0x3308CCC Offset: 0x3308CCC VA: 0x3308CCC
	private void UpdateCountDown(float time, float timeLimit) { }

	// RVA: 0x3309030 Offset: 0x3309030 VA: 0x3309030
	private void OnMissionClose(uint missionID) { }

	// RVA: 0x3309164 Offset: 0x3309164 VA: 0x3309164
	private void OnShowProgress() { }

	// RVA: 0x3308F70 Offset: 0x3308F70 VA: 0x3308F70
	private void UpdateProgress() { }

	// RVA: 0x33092E0 Offset: 0x33092E0 VA: 0x33092E0
	public void .ctor() { }

	// RVA: 0x3309368 Offset: 0x3309368 VA: 0x3309368
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3309370 Offset: 0x3309370 VA: 0x3309370
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3309378 Offset: 0x3309378 VA: 0x3309378
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3309380 Offset: 0x3309380 VA: 0x3309380
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
