// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCBigEvent_Template_BtnItemBaseController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14834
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

	// RVA: 0x1755E4C Offset: 0x1755E4C VA: 0x1755E4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1756390 Offset: 0x1756390 VA: 0x1756390 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x175D684 Offset: 0x175D684 VA: 0x175D684 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x175D810 Offset: 0x175D810 VA: 0x175D810 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x175D894 Offset: 0x175D894 VA: 0x175D894 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x175D96C Offset: 0x175D96C VA: 0x175D96C Slot: 61
	public virtual void OnClickBtn() { }

	// RVA: 0x1754068 Offset: 0x1754068 VA: 0x1754068
	public void SetData(CustomEventEntranceDesc data) { }

	// RVA: 0x175E090 Offset: 0x175E090 VA: 0x175E090
	private bool IsCheckEnteredNeeded(EBigEventTemplateInPageEntranceType entranceType) { }

	// RVA: 0x17566D8 Offset: 0x17566D8 VA: 0x17566D8 Slot: 62
	protected virtual void OpenPeakDayPopupWnd() { }

	// RVA: 0x1756780 Offset: 0x1756780 VA: 0x1756780 Slot: 63
	protected virtual void OpenMissionPopupWnd() { }

	// RVA: 0x175E0F8 Offset: 0x175E0F8 VA: 0x175E0F8 Slot: 64
	protected virtual void RefreshViewInternal() { }

	// RVA: 0x175E3B0 Offset: 0x175E3B0 VA: 0x175E3B0
	private void RefreshPeakDayBubble() { }

	// RVA: 0x175E9B8 Offset: 0x175E9B8 VA: 0x175E9B8 Slot: 65
	protected virtual void RefreshMissionRedPoint() { }

	// RVA: 0x175E5CC Offset: 0x175E5CC VA: 0x175E5CC
	private void RefreshExchangeStoreRedPoint() { }

	// RVA: 0x175E698 Offset: 0x175E698 VA: 0x175E698
	private void RefreshNotEnteredRedPoint() { }

	// RVA: 0x175EA70 Offset: 0x175EA70 VA: 0x175EA70
	private void InitRedDotShowState() { }

	// RVA: 0x175ED70 Offset: 0x175ED70 VA: 0x175ED70 Slot: 66
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x175EDC4 Offset: 0x175EDC4 VA: 0x175EDC4 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x175EDCC Offset: 0x175EDCC VA: 0x175EDCC
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x175EDD4 Offset: 0x175EDD4 VA: 0x175EDD4 Slot: 67
	public virtual void OnTemplateUIInit() { }

	// RVA: 0x17565A4 Offset: 0x17565A4 VA: 0x17565A4
	public void .ctor() { }

	// RVA: 0x175EF18 Offset: 0x175EF18 VA: 0x175EF18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x175EF20 Offset: 0x175EF20 VA: 0x175EF20
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x175EF28 Offset: 0x175EF28 VA: 0x175EF28
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
