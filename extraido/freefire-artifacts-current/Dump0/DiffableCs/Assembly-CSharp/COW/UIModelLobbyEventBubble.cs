// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLobbyEventBubble : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26428
{

	// Fields
	public const uint PropID_GetBubbleDesc = 1;
	private List<LobbyEventBubbleData> m_EventBubbleList; // 0x20
	private List<uint> m_DataReadyList; // 0x28
	private static readonly Dictionary<uint, int> m_EventBubbleSortIdDict; // 0x0
	private UIModelMapOpeningInfo.GameModeSortData m_CurNewModeSortData; // 0x30
	private bool m_HasProcessPlayerPrefsKey; // 0x38
	public StringBuilder gameModeSelectionNewModeGuide; // 0x40
	public StringBuilder lobbyNewModeBubble; // 0x48
	private NewModeBubbleDesc m_CurNewModeBubbleDesc; // 0x50
	private uint m_NewModeTable2ItemIndex; // 0x58
	private string m_BubbleTotalKey; // 0x60
	private List<string> m_NewModeBubbleIdList; // 0x68
	private string m_GuideTotalKey; // 0x70
	private List<string> m_NewModeGuideIdList; // 0x78
	private List<NewModeBubbleDesc> m_NewModeBubbleDescList; // 0x80

	// Properties
	public UIModelMapOpeningInfo.GameModeSortData curNewModeSortData { get; }
	public uint mewModeTable2ItemIndex { get; set; }

	// Methods

	// RVA: 0x4A05AE4 Offset: 0x4A05AE4 VA: 0x4A05AE4
	public UIModelMapOpeningInfo.GameModeSortData get_curNewModeSortData() { }

	// RVA: 0x4A05B3C Offset: 0x4A05B3C VA: 0x4A05B3C
	public uint get_mewModeTable2ItemIndex() { }

	// RVA: 0x4A05B9C Offset: 0x4A05B9C VA: 0x4A05B9C
	public void set_mewModeTable2ItemIndex(uint value) { }

	// RVA: 0x4A05BFC Offset: 0x4A05BFC VA: 0x4A05BFC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A05C5C Offset: 0x4A05C5C VA: 0x4A05C5C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A05CCC Offset: 0x4A05CCC VA: 0x4A05CCC Slot: 4
	public override void Init() { }

	// RVA: 0x4A05D90 Offset: 0x4A05D90 VA: 0x4A05D90 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A05FA4 Offset: 0x4A05FA4 VA: 0x4A05FA4
	public void ClearData() { }

	// RVA: 0x4A06054 Offset: 0x4A06054 VA: 0x4A06054
	public uint GetNewModeBubbleID() { }

	// RVA: 0x4A060CC Offset: 0x4A060CC VA: 0x4A060CC
	public string GetNewModeBubbleTotalKey() { }

	// RVA: 0x4A0612C Offset: 0x4A0612C VA: 0x4A0612C
	public string GetNewModeGuideTotalKey() { }

	// RVA: 0x4A0618C Offset: 0x4A0618C VA: 0x4A0618C
	public List<LobbyEventBubbleData> GetEventBubbleList() { }

	// RVA: 0x4A061E4 Offset: 0x4A061E4 VA: 0x4A061E4
	public void RefreshBubble() { }

	// RVA: 0x4A065A4 Offset: 0x4A065A4 VA: 0x4A065A4
	public List<uint> GetDataReadyList() { }

	// RVA: 0x4A065FC Offset: 0x4A065FC VA: 0x4A065FC
	private int SortEventBubbleList(LobbyEventBubbleData a, LobbyEventBubbleData b) { }

	// RVA: 0x4A06724 Offset: 0x4A06724 VA: 0x4A06724
	private int SortDataReadyList(uint a, uint b) { }

	// RVA: 0x4A06844 Offset: 0x4A06844 VA: 0x4A06844
	public bool AddLobbyEventBubbleData(LobbyEventType type, Func<bool> canShow, Func<bool> EventShowInContainer, Action resetBubble) { }

	// RVA: 0x4A06B30 Offset: 0x4A06B30 VA: 0x4A06B30
	public void OnEventDataReady(LobbyEventType type) { }

	// RVA: 0x4A06D5C Offset: 0x4A06D5C VA: 0x4A06D5C
	public bool CanShowBubbleByTimeKey(string key) { }

	// RVA: 0x4A06EBC Offset: 0x4A06EBC VA: 0x4A06EBC
	public void SetKeyNextDay(string key) { }

	// RVA: 0x4A0705C Offset: 0x4A0705C VA: 0x4A0705C
	public bool IsBubbleShowing(LobbyEventType lobbyEventType) { }

	// RVA: 0x4A071BC Offset: 0x4A071BC VA: 0x4A071BC
	public bool ShowNewModeGuideIfNeed() { }

	// RVA: 0x4A073A4 Offset: 0x4A073A4 VA: 0x4A073A4
	public bool CheckMatchBubbleId() { }

	// RVA: 0x4A07A34 Offset: 0x4A07A34 VA: 0x4A07A34
	public string GetNewModeBubbleKey() { }

	// RVA: 0x4A07C44 Offset: 0x4A07C44 VA: 0x4A07C44
	public void ClickNewModeLog(uint from) { }

	// RVA: 0x4A07DC8 Offset: 0x4A07DC8 VA: 0x4A07DC8
	public void ResetNewModeBubbleKey() { }

	// RVA: 0x4A080DC Offset: 0x4A080DC VA: 0x4A080DC
	public void ResetNewModeGuideKey() { }

	// RVA: 0x4A07594 Offset: 0x4A07594 VA: 0x4A07594
	public void ResetNewModeBubbleIdList() { }

	// RVA: 0x4A077E0 Offset: 0x4A077E0 VA: 0x4A077E0
	public void ResetNewModeGuideIdList() { }

	// RVA: 0x4A083E4 Offset: 0x4A083E4 VA: 0x4A083E4
	public void ProcessNewModeBubbleDesc(CSNewModeBubbleDescRes res) { }

	// RVA: 0x4A08460 Offset: 0x4A08460 VA: 0x4A08460 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4A085D0 Offset: 0x4A085D0 VA: 0x4A085D0 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4A0865C Offset: 0x4A0865C VA: 0x4A0865C
	public void .ctor() { }

	// RVA: 0x4A087E0 Offset: 0x4A087E0 VA: 0x4A087E0
	private static void .cctor() { }

	// RVA: 0x4A089A8 Offset: 0x4A089A8 VA: 0x4A089A8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4A089B0 Offset: 0x4A089B0 VA: 0x4A089B0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A089B8 Offset: 0x4A089B8 VA: 0x4A089B8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NewModeGotoFrom // TypeDefIndex: 26423
{

	// Fields
	public int value__; // 0x0
	public const UIModelLobbyEventBubble.NewModeGotoFrom Splash = 1;
	public const UIModelLobbyEventBubble.NewModeGotoFrom BigBanner = 2;
	public const UIModelLobbyEventBubble.NewModeGotoFrom SmallBanner = 3;
	public const UIModelLobbyEventBubble.NewModeGotoFrom NewModeBubble = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 26424
{

	// Fields
	public LobbyEventType type; // 0x10

	// Methods

	// RVA: 0x4A06B28 Offset: 0x4A06B28 VA: 0x4A06B28
	public void .ctor() { }

	// RVA: 0x4A089C0 Offset: 0x4A089C0 VA: 0x4A089C0
	internal bool <AddLobbyEventBubbleData>b__0(LobbyEventBubbleData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 26425
{

	// Fields
	public LobbyEventType type; // 0x10

	// Methods

	// RVA: 0x4A06D54 Offset: 0x4A06D54 VA: 0x4A06D54
	public void .ctor() { }

	// RVA: 0x4A089E4 Offset: 0x4A089E4 VA: 0x4A089E4
	internal bool <OnEventDataReady>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 26426
{

	// Fields
	public LobbyEventType lobbyEventType; // 0x10

	// Methods

	// RVA: 0x4A071B4 Offset: 0x4A071B4 VA: 0x4A071B4
	public void .ctor() { }

	// RVA: 0x4A089F4 Offset: 0x4A089F4 VA: 0x4A089F4
	internal bool <IsBubbleShowing>b__0(LobbyEventBubbleData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 26427
{

	// Fields
	public uint curNewModebubbleId; // 0x10

	// Methods

	// RVA: 0x4A07A2C Offset: 0x4A07A2C VA: 0x4A07A2C
	public void .ctor() { }

	// RVA: 0x4A08A18 Offset: 0x4A08A18 VA: 0x4A08A18
	internal bool <CheckMatchBubbleId>b__0(NewModeBubbleDesc x) { }
}
