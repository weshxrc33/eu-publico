// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchResultTaskDataManager : SingletonModule<MatchResultTaskDataManager>, IUIModelDataChangeObserver // TypeDefIndex: 24914
{

	// Fields
	private byte m_ReadyFlag; // 0x12
	public const byte STEP_EPCHANLLENGE_READY = 1;
	public const byte STEP_VETERAN_READY = 2;
	public const byte STEP_NEWPLAYER_READY = 4;
	public const byte STEP_DailyChallenge_READY = 8;
	public const float PlayAnimTime = 1.5;
	private byte m_AllReadyStep; // 0x13
	private bool m_HasShowRewardWnd; // 0x14
	private UIModelVeteran m_VeteranModel; // 0x18
	private UIModelNewPlayerV3 m_NewPlayerModel; // 0x20
	private UIModelBooyahPass m_BooyahPassModel; // 0x28
	private UIModelActivity m_ModelActivity; // 0x30
	private UIModelBigEvent m_ModelBigEvent; // 0x38
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x40
	private Dictionary<uint, ClientActivityDesc> m_BigEventTaskDic; // 0x48
	private Dictionary<uint, ClientActivityDesc> m_TemplateBigEventTaskDic; // 0x50
	public string BigEventTemplateIconCDN; // 0x58
	private Dictionary<EActivity.SubType, string> m_BigEventIconCDNDict; // 0x60
	private AutoOpenIntegrationData m_AutoOpenIntegrationData; // 0x68
	private bool m_ActivityDescReady; // 0x70
	private bool m_BigEventOpenInfoReady; // 0x71
	private bool m_BigEventTemplateOpenInfoReady; // 0x72

	// Properties
	public Dictionary<uint, ClientActivityDesc> BigEventTaskDic { get; }
	public Dictionary<uint, ClientActivityDesc> TemplateBigEventTaskDic { get; }
	public bool HasShowRewardWnd { get; }
	public bool IsShowCommonRewardWnd { get; }

	// Methods

	// RVA: 0x45517F4 Offset: 0x45517F4 VA: 0x45517F4
	public Dictionary<uint, ClientActivityDesc> get_BigEventTaskDic() { }

	// RVA: 0x455184C Offset: 0x455184C VA: 0x455184C
	public Dictionary<uint, ClientActivityDesc> get_TemplateBigEventTaskDic() { }

	// RVA: 0x45518A4 Offset: 0x45518A4 VA: 0x45518A4
	public bool get_HasShowRewardWnd() { }

	// RVA: 0x4551710 Offset: 0x4551710 VA: 0x4551710
	public string GetBigEventIconCDN(EActivity.SubType subType) { }

	// RVA: 0x45518FC Offset: 0x45518FC VA: 0x45518FC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4551B48 Offset: 0x4551B48 VA: 0x4551B48 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4551D08 Offset: 0x4551D08 VA: 0x4551D08
	public bool ClaimAllRewards(ref uint bpExp) { }

	// RVA: 0x4552840 Offset: 0x4552840 VA: 0x4552840
	public void OpenCommonRewardWnd() { }

	// RVA: 0x4552968 Offset: 0x4552968 VA: 0x4552968
	public bool get_IsShowCommonRewardWnd() { }

	// RVA: 0x4551C20 Offset: 0x4551C20 VA: 0x4551C20
	private void ClearData() { }

	// RVA: 0x45529D4 Offset: 0x45529D4 VA: 0x45529D4 Slot: 12
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x45538A4 Offset: 0x45538A4 VA: 0x45538A4 Slot: 13
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4553A20 Offset: 0x4553A20 VA: 0x4553A20
	public bool CheckBigEventActivity(uint activityId, ref MatchResultTaskType matchResultTaskType) { }

	// RVA: 0x4553B04 Offset: 0x4553B04 VA: 0x4553B04
	public void StartMatch() { }

	// RVA: 0x4552EB4 Offset: 0x4552EB4 VA: 0x4552EB4
	public void PrepareBigEventTaskDic() { }

	// RVA: 0x4553B9C Offset: 0x4553B9C VA: 0x4553B9C
	private void AddFinishSameRowId(List<uint> finishId, List<ClientActivityDesc> taskList) { }

	// RVA: 0x4553EEC Offset: 0x4553EEC VA: 0x4553EEC
	public void Logout() { }

	// RVA: 0x4553FC8 Offset: 0x4553FC8 VA: 0x4553FC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x45540D4 Offset: 0x45540D4 VA: 0x45540D4
	private void <OpenCommonRewardWnd>b__32_0() { }
}
