// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoGroupNameController : UIBaseController // TypeDefIndex: 23545
{

	// Fields
	private bool m_IsSelect; // 0xAA
	private UITakePhotoGroupNameView m_View; // 0xB0
	private GroupPhotoAvatar m_Data; // 0xB8
	private GroupPhotoTemplateData m_TemplateData; // 0xC0
	private bool IsEmpty; // 0xC8
	private bool IsShowName; // 0xC9
	private uint m_PosId; // 0xCC
	private bool m_IsBR; // 0xD0
	private uint m_SeasonReplayTab; // 0xD4
	private bool m_IsShadowCloneLockedPos; // 0xD8
	private UINewDownloadInfoController m_DownloadController; // 0xE0
	private UITakePhotoGroupBaseController m_GroupPhotoCtrl; // 0xE8
	public UISeasonReplaySocialSocialTagController m_SeasonReplaySocialSocialTagCtrl; // 0xF0
	private Color PointColor; // 0xF8
	private Color BtnIconSelectColor; // 0x108
	private Color BtnIconUnSelectColor; // 0x118
	private bool m_IsSelectEditBackground; // 0x128

	// Methods

	// RVA: 0x401FE14 Offset: 0x401FE14 VA: 0x401FE14
	public static ResourceID GetResourceID() { }

	// RVA: 0x401FEC0 Offset: 0x401FEC0 VA: 0x401FEC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40203CC Offset: 0x40203CC VA: 0x40203CC
	private void OnExChangeBtn() { }

	// RVA: 0x4020438 Offset: 0x4020438 VA: 0x4020438
	private void OnPlusBtn() { }

	// RVA: 0x40204A4 Offset: 0x40204A4 VA: 0x40204A4
	private void OnSwitchBtnClick() { }

	// RVA: 0x4020510 Offset: 0x4020510 VA: 0x4020510
	private void OnDeleteBtn() { }

	// RVA: 0x402057C Offset: 0x402057C VA: 0x402057C
	public void SetData(GroupPhotoAvatar groupPhotoAvatar, GroupPhotoTemplateData templateData, uint pos_id, bool isSeasonReplay, bool isBR, uint seasonReplayTab, bool noSetSeasonReplay = false) { }

	// RVA: 0x4021DFC Offset: 0x4021DFC VA: 0x4021DFC
	private void RefreshBtnBox(GroupPhotoTemplateData templateData, uint pos_id) { }

	// RVA: 0x40217F0 Offset: 0x40217F0 VA: 0x40217F0
	private void SetSeasonReplayData(GroupPhotoAvatar groupPhotoAvatar, GroupPhotoTemplatePoseData templateData, bool isBR, uint seasonReplayTab, int poseCount) { }

	// RVA: 0x40220D8 Offset: 0x40220D8 VA: 0x40220D8
	public void SaveSelectedFriendData(ulong accountId, List<SeasonReplayFriendData> dataList) { }

	// RVA: 0x4021F8C Offset: 0x4021F8C VA: 0x4021F8C
	public List<SeasonReplayFriendData> GetSelectedFriendData(ulong accountId) { }

	// RVA: 0x402222C Offset: 0x402222C VA: 0x402222C
	public void BeforeSeasonReplayScreenShot() { }

	// RVA: 0x40223C4 Offset: 0x40223C4 VA: 0x40223C4
	public void AfterSeasonReplayScreenShot() { }

	// RVA: 0x4021374 Offset: 0x4021374 VA: 0x4021374
	private void RefreshDowloadCtrl() { }

	// RVA: 0x4022558 Offset: 0x4022558 VA: 0x4022558
	public void HideName(bool show) { }

	// RVA: 0x402265C Offset: 0x402265C VA: 0x402265C
	public void AfterShare() { }

	// RVA: 0x402287C Offset: 0x402287C VA: 0x402287C
	public void BeforeShare() { }

	// RVA: 0x4022980 Offset: 0x4022980 VA: 0x4022980
	public void RefreshSelect(bool isSelected) { }

	// RVA: 0x4021B60 Offset: 0x4021B60 VA: 0x4021B60
	private void RefreshBtnBg() { }

	// RVA: 0x4022734 Offset: 0x4022734 VA: 0x4022734
	public void RefreshBtnTable(bool isSelectEditBackground) { }

	// RVA: 0x4022B10 Offset: 0x4022B10 VA: 0x4022B10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4022BA8 Offset: 0x4022BA8 VA: 0x4022BA8
	private void <SetData>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x4022C88 Offset: 0x4022C88 VA: 0x4022C88
	private void <SetData>b__23_1() { }

	// RVA: 0x4022D68 Offset: 0x4022D68 VA: 0x4022D68
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 23544
{

	// Fields
	public UITakePhotoGroupNameController <>4__this; // 0x10
	public List<ResourceID> res_list; // 0x18

	// Methods

	// RVA: 0x4022550 Offset: 0x4022550 VA: 0x4022550
	public void .ctor() { }

	// RVA: 0x4022D70 Offset: 0x4022D70 VA: 0x4022D70
	internal void <RefreshDowloadCtrl>b__0() { }
}
