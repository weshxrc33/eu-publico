// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelQuickMessage : UIBaseModel // TypeDefIndex: 26871
{

	// Fields
	public const uint PropID_GetQuickMessageOK = 2;
	public const uint PropID_SaveQuickMessageOK = 4;
	public const uint PropID_SaveQuickMessageFailure = 8;
	public bool RequestServering; // 0x1C
	public bool RequestServerSuccess; // 0x1D
	private QuickMsgSettings m_ServerData; // 0x20
	private QuickMsgSettings m_UIdata; // 0x28
	private QuickMsgSettings m_DefaultData; // 0x30
	private const string m_NewItemKey = "NewItemKey";
	private const string m_SoundSettingNewItemKey = "SoundSettingNewItemKey";
	private StringBuilder m_StringBuilder; // 0x38

	// Methods

	// RVA: 0x4C07DA4 Offset: 0x4C07DA4 VA: 0x4C07DA4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C07E04 Offset: 0x4C07E04 VA: 0x4C07E04 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C07EA4 Offset: 0x4C07EA4 VA: 0x4C07EA4
	public void InitUIData() { }

	// RVA: 0x4C08998 Offset: 0x4C08998 VA: 0x4C08998
	public void ClearUIData() { }

	// RVA: 0x4C08A00 Offset: 0x4C08A00 VA: 0x4C08A00
	public void OnStartMatch() { }

	// RVA: 0x4C08C54 Offset: 0x4C08C54 VA: 0x4C08C54
	public void GetQuickMsgFromServer() { }

	// RVA: 0x4C08FF8 Offset: 0x4C08FF8 VA: 0x4C08FF8
	public void OnBackpackChanged() { }

	// RVA: 0x4C08A6C Offset: 0x4C08A6C VA: 0x4C08A6C
	private void GetQuickMsgAsync() { }

	// RVA: 0x4C09140 Offset: 0x4C09140 VA: 0x4C09140
	public void SaveQuickMsgAsync(bool closeAfterSave = false, string naviFrom = "") { }

	// RVA: 0x4C09E28 Offset: 0x4C09E28 VA: 0x4C09E28
	public void SwitchVocal() { }

	// RVA: 0x4C09E9C Offset: 0x4C09E9C VA: 0x4C09E9C
	public uint GetVocal() { }

	// RVA: 0x4C09F38 Offset: 0x4C09F38 VA: 0x4C09F38
	public Nullable<int> GetMsgContainerIdx(EQuickChatCategory category, bool isList, uint msgId) { }

	// RVA: 0x4C0A1C4 Offset: 0x4C0A1C4 VA: 0x4C0A1C4
	public Nullable<int> BubbleMoveMsgSetting(EQuickChatCategory category, int startIdx, int targetIdx) { }

	// RVA: 0x4C0A5A4 Offset: 0x4C0A5A4 VA: 0x4C0A5A4
	public UIModelQuickMessage.ChangeMsgOp ChangeMsgSetting(EQuickChatCategory category, bool isList, int idx, uint msgId) { }

	// RVA: 0x4C0AB0C Offset: 0x4C0AB0C VA: 0x4C0AB0C
	public void GetMsgs(List<uint> result, EQuickChatCategory category, bool isListMsg) { }

	// RVA: 0x4C0ADF4 Offset: 0x4C0ADF4 VA: 0x4C0ADF4
	public ResourceID GetBasicMsgVoiceResId(uint msgId, Nullable<uint> vocal, bool dontCheckNeedDownload = false) { }

	// RVA: 0x4C0B284 Offset: 0x4C0B284 VA: 0x4C0B284
	public List<CSVBaseData> GetMsgsByGameMode(bool isList) { }

	// RVA: 0x4C08348 Offset: 0x4C08348 VA: 0x4C08348
	private QuickMsgSettings DeepCloneSettingFromDefault() { }

	// RVA: 0x4C0B7F8 Offset: 0x4C0B7F8 VA: 0x4C0B7F8
	private QuickMsgModeSettings InitDefaultCategoryMsg(EQuickChatCategory category) { }

	// RVA: 0x4C07F44 Offset: 0x4C07F44 VA: 0x4C07F44
	private QuickMsgSettings DeepCloneSetting(QuickMsgSettings data) { }

	// RVA: 0x4C097DC Offset: 0x4C097DC VA: 0x4C097DC
	private void SendSaveLog(QuickMsgSettings cur, QuickMsgSettings pre, string naviFrom) { }

	// RVA: -1 Offset: -1
	private bool ArrayEquals<T>(T[] lhs, T[] rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E0488 Offset: 0x79E0488 VA: 0x79E0488
	|-UIModelQuickMessage.ArrayEquals<uint>
	|
	|-RVA: 0x79E05B4 Offset: 0x79E05B4 VA: 0x79E05B4
	|-UIModelQuickMessage.ArrayEquals<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4C0B9AC Offset: 0x4C0B9AC VA: 0x4C0B9AC
	public void GetQuickMessageItemIdsByItemId(uint itemId, List<uint> msgList) { }

	// RVA: 0x4C0BF5C Offset: 0x4C0BF5C VA: 0x4C0BF5C
	public bool CheckItemIsQuickMessage(uint itemId) { }

	// RVA: 0x4C0C35C Offset: 0x4C0C35C VA: 0x4C0C35C
	public List<ResourceID> GetCustomizationNeedDownloadListByGroupId(uint groupId) { }

	// RVA: 0x4C0C7B0 Offset: 0x4C0C7B0 VA: 0x4C0C7B0
	public List<ResourceID> GetAllCustomizationNeedDownloadList() { }

	// RVA: 0x4C08684 Offset: 0x4C08684 VA: 0x4C08684
	private void ReplaceInvalidMagIdToFakeId() { }

	// RVA: 0x4C094B8 Offset: 0x4C094B8 VA: 0x4C094B8
	private void ReplaceFakeIdToInvalidMagId() { }

	// RVA: 0x4C08DB4 Offset: 0x4C08DB4 VA: 0x4C08DB4
	private bool CheckEquippedItems() { }

	// RVA: 0x4C0CA48 Offset: 0x4C0CA48 VA: 0x4C0CA48
	private bool CheckItemIsExpire(uint itemId) { }

	// RVA: 0x4C0CBDC Offset: 0x4C0CBDC VA: 0x4C0CBDC
	private void ReplaceExpireItem() { }

	// RVA: 0x4C0CF60 Offset: 0x4C0CF60 VA: 0x4C0CF60
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C0CFD8 Offset: 0x4C0CFD8 VA: 0x4C0CFD8
	private void <GetQuickMsgAsync>b__18_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4C0D124 Offset: 0x4C0D124 VA: 0x4C0D124
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChangeMsgOp // TypeDefIndex: 26868
{

	// Fields
	public int value__; // 0x0
	public const UIModelQuickMessage.ChangeMsgOp UnExpectError = 0;
	public const UIModelQuickMessage.ChangeMsgOp Success = 1;
	public const UIModelQuickMessage.ChangeMsgOp SwitchTwoMsg = 2;
	public const UIModelQuickMessage.ChangeMsgOp ChangeMsgConfilict = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26869
{

	// Fields
	public static readonly UIModelQuickMessage.<>c <>9; // 0x0
	public static Converter<BundleShowData, uint> <>9__34_0; // 0x8
	public static Converter<BundleShowData, uint> <>9__35_0; // 0x10

	// Methods

	// RVA: 0x4C0D12C Offset: 0x4C0D12C VA: 0x4C0D12C
	private static void .cctor() { }

	// RVA: 0x4C0D190 Offset: 0x4C0D190 VA: 0x4C0D190
	public void .ctor() { }

	// RVA: 0x4C0D198 Offset: 0x4C0D198 VA: 0x4C0D198
	internal uint <GetQuickMessageItemIdsByItemId>b__34_0(BundleShowData item) { }

	// RVA: 0x4C0D1B0 Offset: 0x4C0D1B0 VA: 0x4C0D1B0
	internal uint <CheckItemIsQuickMessage>b__35_0(BundleShowData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 26870
{

	// Fields
	public UIModelQuickMessage <>4__this; // 0x10
	public QuickMsgSettings savedData; // 0x18
	public bool closeAfterSave; // 0x20

	// Methods

	// RVA: 0x4C094B0 Offset: 0x4C094B0 VA: 0x4C094B0
	public void .ctor() { }

	// RVA: 0x4C0D1C8 Offset: 0x4C0D1C8 VA: 0x4C0D1C8
	internal void <SaveQuickMsgAsync>b__0(HttpErrorCode errorCode, object res) { }
}
