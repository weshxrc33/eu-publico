// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisRecommendWeaponItemController : UIBaseController // TypeDefIndex: 16977
{

	// Fields
	private UIHippoCrisisRecommendWeaponItemView m_View; // 0xB0
	private JLKLCBKGBAO m_WeaponConfigData; // 0xB8
	private Dictionary<int, Transform> AttachmentPosDic; // 0xC0
	private Dictionary<int, UIHudHippoCrisisWeaponSlotItemController> AttachmentCtrlDic; // 0xC8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xD0
	private CHJDJHMPOJG m_ItemData; // 0xD8
	private IHippoCrisisBackPackItemUIData m_Data; // 0xE0
	private HippoCrisisPreSetData m_PreSetData; // 0xE8
	private bool m_IsEmpty; // 0xF0
	private EHippoCrisisEquipmentSlot m_Slot; // 0xF4

	// Methods

	// RVA: 0x2037360 Offset: 0x2037360 VA: 0x2037360
	public static ResourceID GetResourceID() { }

	// RVA: 0x2037414 Offset: 0x2037414 VA: 0x2037414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2037754 Offset: 0x2037754 VA: 0x2037754 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x2035BF8 Offset: 0x2035BF8 VA: 0x2035BF8
	public void SetData(EHippoCrisisEquipmentSlot slot, IHippoCrisisBackPackItemUIData data) { }

	[IDTag(0)]
	// RVA: 0x2034628 Offset: 0x2034628 VA: 0x2034628
	public void SetData(EHippoCrisisEquipmentSlot slot, HippoCrisisPreSetData data) { }

	// RVA: 0x20377B8 Offset: 0x20377B8 VA: 0x20377B8
	public void CreateSlotItemCtrls() { }

	// RVA: 0x2035FCC Offset: 0x2035FCC VA: 0x2035FCC
	public void AddAttachment(List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x2037FB4 Offset: 0x2037FB4 VA: 0x2037FB4
	public void RefreshUI() { }

	// RVA: 0x20382B8 Offset: 0x20382B8 VA: 0x20382B8
	public void .ctor() { }

	// RVA: 0x203837C Offset: 0x203837C VA: 0x203837C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2038384 Offset: 0x2038384 VA: 0x2038384
	public void <>iFixBaseProxy_OnUIDestory() { }
}
