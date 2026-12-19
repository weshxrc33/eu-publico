// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyTeamInfoController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16955
{

	// Fields
	private UIHippoCrisisLobbyTeamInfoView m_View; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x100
	private List<UIHippoCrisisLobbyTeamInfoItemController> m_MemberList; // 0x108
	private BitArrayBoolean m_GroupCodeEnable; // 0x110
	private const uint GroupCodeNormalLogic = 1;

	// Methods

	// RVA: 0x201B3DC Offset: 0x201B3DC VA: 0x201B3DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x201B488 Offset: 0x201B488 VA: 0x201B488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x201BA14 Offset: 0x201BA14 VA: 0x201BA14 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x200E3EC Offset: 0x200E3EC VA: 0x200E3EC
	public void RefreshView() { }

	// RVA: 0x201BCF8 Offset: 0x201BCF8 VA: 0x201BCF8
	private void RefreshSelfEquipView() { }

	// RVA: 0x201BDBC Offset: 0x201BDBC VA: 0x201BDBC
	private void OnClickMaskClick() { }

	// RVA: 0x201BE30 Offset: 0x201BE30 VA: 0x201BE30
	private void OnCodeCopyBtnClick() { }

	// RVA: 0x201C104 Offset: 0x201C104 VA: 0x201C104
	private void OnGroupCodeBtnClick() { }

	// RVA: 0x201C2A0 Offset: 0x201C2A0 VA: 0x201C2A0
	private void OnGroupCodeHelperBtnClick() { }

	// RVA: 0x201C3D8 Offset: 0x201C3D8 VA: 0x201C3D8
	private void OnGroupTeammateClick() { }

	// RVA: 0x201C544 Offset: 0x201C544 VA: 0x201C544
	private void OnQRCodeBtnClick() { }

	[IDTag(1)]
	// RVA: 0x201C738 Offset: 0x201C738 VA: 0x201C738
	private void SetGroupCodeData(string groupCode) { }

	[IDTag(0)]
	// RVA: 0x201BAE4 Offset: 0x201BAE4 VA: 0x201BAE4
	private void SetGroupCodeData() { }

	// RVA: 0x201C7A0 Offset: 0x201C7A0 VA: 0x201C7A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x201C804 Offset: 0x201C804 VA: 0x201C804 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x201C980 Offset: 0x201C980 VA: 0x201C980 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x201CA3C Offset: 0x201CA3C VA: 0x201CA3C
	public void .ctor() { }

	// RVA: 0x201CB10 Offset: 0x201CB10 VA: 0x201CB10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x201CB18 Offset: 0x201CB18 VA: 0x201CB18
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x201CB20 Offset: 0x201CB20 VA: 0x201CB20
	public void <>iFixBaseProxy_OnUIDestory() { }
}
