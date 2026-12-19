// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomPlayerItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23345
{

	// Fields
	private static Color NAME_NORMAL; // 0x0
	private static Color NAME_WARNING; // 0x10
	private static Color OFFLINE; // 0x20
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xB0
	private UIRoomPlayerItemView m_View; // 0xB8
	private RoomPlayerInfo m_info; // 0xC0
	private bool m_IsEmptySeat; // 0xC8
	private uint m_TeamIndex; // 0xCC
	private uint m_MemberIndex; // 0xD0
	private const uint MAX_VERSION = 2;
	private UIModelCustomRoom m_Model; // 0xD8
	private AutoChangeComp m_AutoChangeComp; // 0xE0
	private BitArrayBoolean m_MaxInfoFlag; // 0xE8
	private uint BMaxIconMid; // 0xF0
	private uint BMaxIconBot; // 0xF4
	private uint BSimulationIcon; // 0xF8
	private uint BSimulationScore; // 0xFC

	// Properties
	private bool ShouldMaskLiveName { get; }
	public bool IsEmptySeat { get; }

	// Methods

	// RVA: 0x3F2FAA4 Offset: 0x3F2FAA4 VA: 0x3F2FAA4
	private bool get_ShouldMaskLiveName() { }

	// RVA: 0x3F2F8C4 Offset: 0x3F2F8C4 VA: 0x3F2F8C4
	public bool get_IsEmptySeat() { }

	// RVA: 0x3F2FBC8 Offset: 0x3F2FBC8 VA: 0x3F2FBC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F2FC74 Offset: 0x3F2FC74 VA: 0x3F2FC74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F3042C Offset: 0x3F3042C VA: 0x3F3042C
	private void ResetWidgetWidth() { }

	// RVA: 0x3F305B0 Offset: 0x3F305B0 VA: 0x3F305B0
	private void OnItemClick() { }

	// RVA: 0x3F313CC Offset: 0x3F313CC VA: 0x3F313CC
	private void OnGotoSeat(object data) { }

	// RVA: 0x3F2D268 Offset: 0x3F2D268 VA: 0x3F2D268
	public void SetUIData(RoomPlayerInfo info, int teamIndex, int memberIndex) { }

	// RVA: 0x3F31CF0 Offset: 0x3F31CF0 VA: 0x3F31CF0
	private void UpdateOwnerUI() { }

	// RVA: 0x3F31950 Offset: 0x3F31950 VA: 0x3F31950
	private void SetSimulationInfo() { }

	// RVA: 0x3F324F4 Offset: 0x3F324F4 VA: 0x3F324F4
	private void ShowSimulationInfo() { }

	// RVA: 0x3F32428 Offset: 0x3F32428 VA: 0x3F32428
	private void HideSimulationInfo() { }

	// RVA: 0x3F32634 Offset: 0x3F32634 VA: 0x3F32634
	private void HideMaxInfo() { }

	// RVA: 0x3F32784 Offset: 0x3F32784 VA: 0x3F32784
	private void ShowMaxInfo() { }

	// RVA: 0x3F31E6C Offset: 0x3F31E6C VA: 0x3F31E6C
	private void CheckOfflineState() { }

	// RVA: 0x3F326F4 Offset: 0x3F326F4 VA: 0x3F326F4
	private void CheckMaxInfoState() { }

	// RVA: 0x3F31DDC Offset: 0x3F31DDC VA: 0x3F31DDC
	private void SetMapResVisible(bool b) { }

	// RVA: 0x3F31AB8 Offset: 0x3F31AB8 VA: 0x3F31AB8
	private void RefreshVoiceState(Nullable<bool> isSpeaking) { }

	// RVA: 0x3F32A90 Offset: 0x3F32A90 VA: 0x3F32A90
	private void SetVoiceVisible(bool b) { }

	// RVA: 0x3F329AC Offset: 0x3F329AC VA: 0x3F329AC
	private void SetVoiceMuteVisible(bool b) { }

	// RVA: 0x3F32E0C Offset: 0x3F32E0C VA: 0x3F32E0C
	private void OnVoiceStateChange(string accountID_str, bool flag1) { }

	// RVA: 0x3F32F1C Offset: 0x3F32F1C VA: 0x3F32F1C
	private bool SwitchValidCheck(int from, int to) { }

	// RVA: 0x3F33174 Offset: 0x3F33174 VA: 0x3F33174
	private void UpdateNickNameAndAlias() { }

	// RVA: 0x3F31EF0 Offset: 0x3F31EF0 VA: 0x3F31EF0
	private void UpdateRepeatActiveSkill(Dictionary<ulong, HashSet<ulong>> accountIDs) { }

	// RVA: 0x3F333C4 Offset: 0x3F333C4 VA: 0x3F333C4 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F334E4 Offset: 0x3F334E4 VA: 0x3F334E4 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F302EC Offset: 0x3F302EC VA: 0x3F302EC
	private void InfoGridReposition() { }

	// RVA: 0x3F336A4 Offset: 0x3F336A4 VA: 0x3F336A4
	private void OnMuteClick() { }

	// RVA: 0x3F3389C Offset: 0x3F3389C VA: 0x3F3389C
	private void OnMutePlayerStateChange(string accountID_str, bool b) { }

	// RVA: 0x3F33970 Offset: 0x3F33970 VA: 0x3F33970
	private void OnSpeakerChange(int value) { }

	// RVA: 0x3F315C0 Offset: 0x3F315C0 VA: 0x3F315C0
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3F320C4 Offset: 0x3F320C4 VA: 0x3F320C4
	private void RefreshBRAntiAddictionIcon() { }

	// RVA: 0x3F32C30 Offset: 0x3F32C30 VA: 0x3F32C30
	private bool ApplyCommsVoiceRestrictionView() { }

	// RVA: 0x3F33A00 Offset: 0x3F33A00 VA: 0x3F33A00
	public void .ctor() { }

	// RVA: 0x3F33AA0 Offset: 0x3F33AA0 VA: 0x3F33AA0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3F33B40 Offset: 0x3F33B40 VA: 0x3F33B40
	private void <OnItemClick>b__24_1() { }

	// RVA: 0x3F33B48 Offset: 0x3F33B48 VA: 0x3F33B48
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 23344
{

	// Fields
	public int from; // 0x10
	public int to; // 0x14
	public UIRoomPlayerItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x3F33B50 Offset: 0x3F33B50 VA: 0x3F33B50
	public void .ctor() { }

	// RVA: 0x3F33B58 Offset: 0x3F33B58 VA: 0x3F33B58
	internal void <OnItemClick>b__0() { }
}
