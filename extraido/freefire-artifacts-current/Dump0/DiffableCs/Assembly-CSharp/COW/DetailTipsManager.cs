// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DetailTipsManager : SingletonModule<DetailTipsManager> // TypeDefIndex: 16456
{

	// Fields
	private UIDetailTipsController m_CurrentTips; // 0x18
	private UIProfileLongTimeTipsController m_CurrentProfileTips; // 0x20
	private UIDetailTipsWithProfileIconController m_CurrentProfileIconTips; // 0x28

	// Methods

	// RVA: 0x1DA3E78 Offset: 0x1DA3E78 VA: 0x1DA3E78
	public void OpenProfileTips(Vector3 itemPos, string msg) { }

	// RVA: 0x1DA4144 Offset: 0x1DA4144 VA: 0x1DA4144
	public void CloseProfileTips() { }

	[IDTag(1)]
	// RVA: 0x1DA4224 Offset: 0x1DA4224 VA: 0x1DA4224
	public UIDetailTipsController Open(BaseItemInfo info, Vector3 itemPos, bool showTypeIcon = true, bool showItemCount = true, bool isIpCollabTips = false) { }

	// RVA: 0x1DA4600 Offset: 0x1DA4600 VA: 0x1DA4600
	public void OpenTipsWithOptionalDownload(BaseItemInfo info, Vector3 itemPos, bool showTypeIcon = true) { }

	// RVA: 0x1DA47E4 Offset: 0x1DA47E4 VA: 0x1DA47E4
	public void OpenInTopBarCoin(string title, string subTitle, string descrip, Vector3 itemPos, ulong endTime) { }

	[IDTag(0)]
	// RVA: 0x1DA6590 Offset: 0x1DA6590 VA: 0x1DA6590
	public void OpenInBigEventTemplate(BaseItemInfo info, Vector3 itemPos, bool showTypeIcon = true, uint useType = 0) { }

	[IDTag(4)]
	// RVA: 0x1DA6888 Offset: 0x1DA6888 VA: 0x1DA6888
	public void Open(uint id, Vector3 itemPos) { }

	[IDTag(5)]
	// RVA: 0x1DA6DAC Offset: 0x1DA6DAC VA: 0x1DA6DAC
	public void Open(uint id, Vector3 itemPos, bool showLimitLabel) { }

	[IDTag(1)]
	// RVA: 0x1DA7084 Offset: 0x1DA7084 VA: 0x1DA7084
	public void OpenInBigEventTemplate(uint id, Vector3 itemPos, uint useType = 0) { }

	[IDTag(0)]
	// RVA: 0x1DA72FC Offset: 0x1DA72FC VA: 0x1DA72FC
	public UIDetailTipsController Open(string name, string descrip, Vector3 itemPos) { }

	[IDTag(3)]
	// RVA: 0x1DA76C0 Offset: 0x1DA76C0 VA: 0x1DA76C0
	public void Open(string name, string descrip, Vector3 itemPos, bool showTitle) { }

	// RVA: 0x1DA79AC Offset: 0x1DA79AC VA: 0x1DA79AC
	public void OpenWithClickMask(string name, string descrip, Vector3 itemPos) { }

	// RVA: 0x1DA7CA4 Offset: 0x1DA7CA4 VA: 0x1DA7CA4
	public string GetTipsDescrption() { }

	// RVA: 0x1DA7EBC Offset: 0x1DA7EBC VA: 0x1DA7EBC
	public void CloseTips() { }

	// RVA: 0x1DA7F9C Offset: 0x1DA7F9C VA: 0x1DA7F9C
	public void SetCurrentTipsRenderQueue(int renderQueueValue) { }

	[IDTag(2)]
	// RVA: 0x1DA810C Offset: 0x1DA810C VA: 0x1DA810C
	public void Open(string name, string descrip, Vector3 itemPos, List<ResourceID> spriteResIds, bool needResize = false) { }

	[IDTag(6)]
	// RVA: 0x1DA8768 Offset: 0x1DA8768 VA: 0x1DA8768
	public void Open(string name, string descrip, Vector3 itemPos, ResourceID spriteResId, bool makePixelPerfect = true, Nullable<ResourceID> spriteVfxResId, string goposKey = "", uint gopos = 0, string subgopos = "", LabelPosStyle style = 0, bool addClickMask = false) { }

	// RVA: 0x1DA9048 Offset: 0x1DA9048 VA: 0x1DA9048
	public void OpenProfileIconTips(Vector3 itemPos, List<IconTextData> iconDataList) { }

	// RVA: 0x1DA93A4 Offset: 0x1DA93A4 VA: 0x1DA93A4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1DA93F8 Offset: 0x1DA93F8 VA: 0x1DA93F8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1DA95A4 Offset: 0x1DA95A4 VA: 0x1DA95A4
	public void .ctor() { }
}
