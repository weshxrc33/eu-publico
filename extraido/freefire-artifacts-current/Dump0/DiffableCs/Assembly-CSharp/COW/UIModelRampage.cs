// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRampage : UIBaseModel, IBigEventModel // TypeDefIndex: 26872
{

	// Fields
	public const uint Prop_PlayerInfoUpdate = 2;
	public const uint Prop_PurchaseSuccess = 4;
	public const uint Prop_StoreItemsRefresh = 8;
	public const uint Prop_GetEventStateInfoFinish = 16;
	public const uint Prop_SelfPointsUpdate = 32;
	public const uint Prop_SelfRankUpdate = 64;
	private ELimitedEvent.EventState m_EventState; // 0x1C
	private List<LimitedEventStore> m_StoreList; // 0x20
	private List<BigEventOpenInfoDesc> m_EventOpenInfosList; // 0x28
	private RampageSettingDesc m_RampageSettingDesc; // 0x30
	private List<RampagePoints> m_RampagePoints; // 0x38
	private CSGetPlayerRampageInfoRes m_RampagePlayerInfo; // 0x40
	private List<RampageRankDesc> m_RampageRankDesc; // 0x48
	public Dictionary<uint, string> FactionNameDict; // 0x50
	private uint m_EvenID; // 0x58
	private string m_LobbyRankUpGuide; // 0x60
	private string m_StoreRankUpGuide; // 0x68
	private string m_LobbyStoreGuide; // 0x70

	// Methods

	// RVA: 0x4C0D4B8 Offset: 0x4C0D4B8 VA: 0x4C0D4B8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C0D518 Offset: 0x4C0D518 VA: 0x4C0D518 Slot: 15
	public UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd() { }

	// RVA: 0x4C0D68C Offset: 0x4C0D68C VA: 0x4C0D68C Slot: 16
	public UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd() { }

	// RVA: 0x4C0D6EC Offset: 0x4C0D6EC VA: 0x4C0D6EC Slot: 18
	public bool IgnoreCheckOptionalDownload() { }

	// RVA: 0x4C0D748 Offset: 0x4C0D748 VA: 0x4C0D748 Slot: 20
	public bool CheckOpenedActivityView() { }

	// RVA: 0x4C0D7A4 Offset: 0x4C0D7A4 VA: 0x4C0D7A4 Slot: 22
	public bool CanGotoWhenBigEventClosed() { }

	// RVA: 0x4C0D800 Offset: 0x4C0D800 VA: 0x4C0D800 Slot: 23
	public bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId) { }

	// RVA: 0x4C0D864 Offset: 0x4C0D864 VA: 0x4C0D864 Slot: 21
	public void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra) { }

	// RVA: 0x4C0D908 Offset: 0x4C0D908 VA: 0x4C0D908 Slot: 19
	public bool OptionalResNeedDownload() { }

	// RVA: 0x4C0D964 Offset: 0x4C0D964 VA: 0x4C0D964 Slot: 17
	public Type GetLobbyEntranceType() { }

	// RVA: 0x4C0D9C4 Offset: 0x4C0D9C4 VA: 0x4C0D9C4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C0DB3C Offset: 0x4C0DB3C VA: 0x4C0DB3C
	public ELimitedEvent.RampageFaction GetSelfSideType() { }

	// RVA: 0x4C0DBAC Offset: 0x4C0DBAC VA: 0x4C0DBAC
	private void ProcessEventState() { }

	// RVA: 0x4C0DCCC Offset: 0x4C0DCCC VA: 0x4C0DCCC
	private void RefreshEventState() { }

	// RVA: 0x4C0DEA8 Offset: 0x4C0DEA8 VA: 0x4C0DEA8
	public ulong GetSelfPoints() { }

	// RVA: 0x4C0DF18 Offset: 0x4C0DF18 VA: 0x4C0DF18
	public uint GetSelfRank() { }

	// RVA: 0x4C0DF88 Offset: 0x4C0DF88 VA: 0x4C0DF88
	public void RampagePointsUpdate(ulong points, uint rank) { }

	// RVA: 0x4C0E0D0 Offset: 0x4C0E0D0 VA: 0x4C0E0D0
	private void UpdateSelfPoints(ulong points) { }

	// RVA: 0x4C0E1A4 Offset: 0x4C0E1A4 VA: 0x4C0E1A4
	private void UpdateSelfRank(uint rank) { }

	// RVA: 0x4C0E29C Offset: 0x4C0E29C VA: 0x4C0E29C
	public void SetLobbyRankUpGuide(uint rank) { }

	// RVA: 0x4C0E350 Offset: 0x4C0E350 VA: 0x4C0E350
	public void SetStoreRankUpGuide(uint rank) { }

	// RVA: 0x4C0E404 Offset: 0x4C0E404 VA: 0x4C0E404
	public void RefreshShopTipsNum(int num) { }

	// RVA: 0x4C0E4C8 Offset: 0x4C0E4C8 VA: 0x4C0E4C8 Slot: 14
	public void OnProcessEventOpenInfo() { }

	// RVA: 0x4C0E584 Offset: 0x4C0E584 VA: 0x4C0E584
	public void .ctor() { }

	// RVA: 0x4C0E884 Offset: 0x4C0E884 VA: 0x4C0E884
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
