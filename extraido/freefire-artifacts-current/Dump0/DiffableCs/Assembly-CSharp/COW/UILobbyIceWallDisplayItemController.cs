// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyIceWallDisplayItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16887
{

	// Fields
	private UILobbyIceWallDisplayItemView m_View; // 0xC8
	private UIModelIceWallDisplay m_Model; // 0xD0
	private List<ResourceID> m_NeedDownloadList; // 0xD8
	private UIModelOptionalDownload m_optionalDownloadModel; // 0xE0
	private static int DefaultIceWallIconSize; // 0x0
	private static int SkinIceWallIconSize; // 0x4
	private WeaponItemData m_Info; // 0xE8
	private UINewDownloadInfoController m_Downloader; // 0xF0
	private UICommonGuideController m_guideController; // 0xF8
	private string m_skinName; // 0x100
	private bool m_LastAbReady; // 0x108
	private bool m_LastIconAbReady; // 0x109

	// Methods

	// RVA: 0x1F8BF64 Offset: 0x1F8BF64 VA: 0x1F8BF64
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F8C010 Offset: 0x1F8C010 VA: 0x1F8C010 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F8C4E8 Offset: 0x1F8C4E8 VA: 0x1F8C4E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F8A974 Offset: 0x1F8A974 VA: 0x1F8A974
	public void ShowGuide() { }

	// RVA: 0x1F8C6C0 Offset: 0x1F8C6C0 VA: 0x1F8C6C0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F8CF00 Offset: 0x1F8CF00 VA: 0x1F8CF00
	private void RefreshIceWallIconSize() { }

	// RVA: 0x1F8D0F0 Offset: 0x1F8D0F0 VA: 0x1F8D0F0
	private void RefreshDownloadState(bool isAbready) { }

	// RVA: 0x1F8D250 Offset: 0x1F8D250 VA: 0x1F8D250 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F8D42C Offset: 0x1F8D42C VA: 0x1F8D42C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F8D4B8 Offset: 0x1F8D4B8 VA: 0x1F8D4B8
	private void Update() { }

	// RVA: 0x1F8CB24 Offset: 0x1F8CB24 VA: 0x1F8CB24
	private void SetQualityBG(uint quality) { }

	// RVA: 0x1F8D5BC Offset: 0x1F8D5BC VA: 0x1F8D5BC
	private void OnButtonClicked() { }

	// RVA: 0x1F8D804 Offset: 0x1F8D804 VA: 0x1F8D804 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1F8DAE4 Offset: 0x1F8DAE4 VA: 0x1F8DAE4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1F8DB64 Offset: 0x1F8DB64 VA: 0x1F8DB64
	private void RemoveIceWall() { }

	// RVA: 0x1F8DBD8 Offset: 0x1F8DBD8 VA: 0x1F8DBD8
	private void ChangeIceWall(WeaponSkinData ctx) { }

	// RVA: 0x1F8DD58 Offset: 0x1F8DD58 VA: 0x1F8DD58
	public void .ctor() { }

	// RVA: 0x1F8DDEC Offset: 0x1F8DDEC VA: 0x1F8DDEC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x1F8DE40 Offset: 0x1F8DE40 VA: 0x1F8DE40
	private void <ChangeIceWall>b__27_0() { }

	// RVA: 0x1F8DF94 Offset: 0x1F8DF94 VA: 0x1F8DF94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F8DF9C Offset: 0x1F8DF9C VA: 0x1F8DF9C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F8DFA4 Offset: 0x1F8DFA4 VA: 0x1F8DFA4
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1F8DFAC Offset: 0x1F8DFAC VA: 0x1F8DFAC
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 16886
{

	// Fields
	public UILobbyIceWallDisplayItemController <>4__this; // 0x10
	public CSSharedItemData skinData; // 0x18

	// Methods

	// RVA: 0x1F8CB1C Offset: 0x1F8CB1C VA: 0x1F8CB1C
	public void .ctor() { }

	// RVA: 0x1F8DFB4 Offset: 0x1F8DFB4 VA: 0x1F8DFB4
	internal void <SetViewData>b__0() { }
}
