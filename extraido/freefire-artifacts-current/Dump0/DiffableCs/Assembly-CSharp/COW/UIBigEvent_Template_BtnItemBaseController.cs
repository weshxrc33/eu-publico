// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_Template_BtnItemBaseController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14807
{

	// Fields
	private const string CUSTOM_EVENT_ENTRANCE_ENTERED_KEY = "CustomEvent{0}_EntranceType{1}/Priority{2}/Entered_{3}";
	public CustomEventEntranceDesc Data; // 0xB0
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xB8
	protected UIButton EntranceBtn; // 0xC0
	protected UINetworkTexture BubbleTexture; // 0xC8
	protected GameObject GoBubble; // 0xD0
	protected UINetworkTexture IconTexture; // 0xD8
	protected UILabel BubbleLabel; // 0xE0
	protected TweenScale PeakDayBubbleShake; // 0xE8
	protected UISprite SpriteRedDot; // 0xF0
	protected UILabel TitleLabel; // 0xF8
	protected UINetworkTexture TextureRedDot; // 0x100
	protected UINavigationUtil.UINavigationFrom From; // 0x108
	protected Transform EffectRoot; // 0x110
	protected GameObject m_RedDotGameObject; // 0x118
	protected ResourceID m_EffectVFXResID; // 0x120
	protected GameObject m_EffectVFXGO; // 0x128
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x130

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1746244 Offset: 0x1746244 VA: 0x1746244 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17463C4 Offset: 0x17463C4 VA: 0x17463C4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17464FC Offset: 0x17464FC VA: 0x17464FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1746688 Offset: 0x1746688 VA: 0x1746688 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x174670C Offset: 0x174670C VA: 0x174670C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17467E4 Offset: 0x17467E4 VA: 0x17467E4 Slot: 61
	public virtual void OnClickBtn() { }

	// RVA: 0x1746F08 Offset: 0x1746F08 VA: 0x1746F08
	public void SetData(CustomEventEntranceDesc data) { }

	// RVA: 0x1746F8C Offset: 0x1746F8C VA: 0x1746F8C
	public void RefreshView() { }

	// RVA: 0x1746FF8 Offset: 0x1746FF8 VA: 0x1746FF8
	private bool IsCheckEnteredNeeded(EBigEventTemplateInPageEntranceType entranceType) { }

	// RVA: 0x1747060 Offset: 0x1747060 VA: 0x1747060 Slot: 62
	protected virtual void OpenPeakDayPopupWnd() { }

	// RVA: 0x17470B4 Offset: 0x17470B4 VA: 0x17470B4 Slot: 63
	protected virtual void OpenMissionPopupWnd() { }

	// RVA: 0x1747108 Offset: 0x1747108 VA: 0x1747108 Slot: 64
	protected virtual void RefreshViewInternal() { }

	// RVA: 0x1747480 Offset: 0x1747480 VA: 0x1747480
	private void RefreshPeakDayBubble() { }

	// RVA: 0x1747AB0 Offset: 0x1747AB0 VA: 0x1747AB0 Slot: 65
	protected virtual void RefreshMissionRedPoint() { }

	// RVA: 0x17476C4 Offset: 0x17476C4 VA: 0x17476C4
	private void RefreshExchangeStoreRedPoint() { }

	// RVA: 0x1747790 Offset: 0x1747790 VA: 0x1747790
	private void RefreshNotEnteredRedPoint() { }

	// RVA: 0x1747B68 Offset: 0x1747B68 VA: 0x1747B68
	private void InitRedDotShowState() { }

	// RVA: 0x1747E68 Offset: 0x1747E68 VA: 0x1747E68 Slot: 66
	protected virtual void RefreshEntranceEffect(bool result) { }

	// RVA: 0x1748218 Offset: 0x1748218 VA: 0x1748218 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174826C Offset: 0x174826C VA: 0x174826C Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1748274 Offset: 0x1748274 VA: 0x1748274
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x174827C Offset: 0x174827C VA: 0x174827C Slot: 68
	public virtual void OnTemplateUIInit() { }

	// RVA: 0x17483C0 Offset: 0x17483C0 VA: 0x17483C0
	public void .ctor() { }

	// RVA: 0x174849C Offset: 0x174849C VA: 0x174849C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17484A4 Offset: 0x17484A4 VA: 0x17484A4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x17484AC Offset: 0x17484AC VA: 0x17484AC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
