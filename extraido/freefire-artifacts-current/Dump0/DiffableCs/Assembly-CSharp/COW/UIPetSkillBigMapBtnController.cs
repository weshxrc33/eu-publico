// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetSkillBigMapBtnController : UIBaseController // TypeDefIndex: 18062
{

	// Fields
	private UIGamePetSkillFlyingCreatureBtnView m_View; // 0xB0
	private Vector3 m_Position; // 0xB8
	private uint m_ItemId; // 0xC4
	private Action m_onChoosePositionClick; // 0xC8
	private Action m_onConfirmClick; // 0xD0
	private Action m_onCancelClick; // 0xD8
	private UIPetSkillBigMapBtnController.TelescopeBtnState m_CurState; // 0xE0
	private uint m_ClickingDelayID; // 0xE4

	// Methods

	// RVA: 0x2608B6C Offset: 0x2608B6C VA: 0x2608B6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2608C18 Offset: 0x2608C18 VA: 0x2608C18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2608F88 Offset: 0x2608F88 VA: 0x2608F88 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2608FEC Offset: 0x2608FEC VA: 0x2608FEC
	public void SetBtnState(UIPetSkillBigMapBtnController.TelescopeBtnState btnState) { }

	// RVA: 0x26091D8 Offset: 0x26091D8 VA: 0x26091D8
	public void SetData(uint itemId, Action onChoosePositionClick, Action onConfirmClick, Action onCancelClick) { }

	// RVA: 0x2609294 Offset: 0x2609294 VA: 0x2609294
	public void SetTelescopeCount(int telescopeCount) { }

	// RVA: 0x2608EB8 Offset: 0x2608EB8 VA: 0x2608EB8
	public void ShowConfirmBtn(bool v) { }

	// RVA: 0x2609358 Offset: 0x2609358 VA: 0x2609358
	public void SetPos(Vector3 mapPos) { }

	// RVA: 0x26093EC Offset: 0x26093EC VA: 0x26093EC
	public void OnBtnChoosePosition() { }

	// RVA: 0x2609608 Offset: 0x2609608 VA: 0x2609608
	private void OnClickingDelayCall() { }

	// RVA: 0x260958C Offset: 0x260958C VA: 0x260958C
	public void OnBtnCancelClick() { }

	// RVA: 0x260966C Offset: 0x260966C VA: 0x260966C
	public void OnBtnConfirmClick() { }

	// RVA: 0x26097A8 Offset: 0x26097A8 VA: 0x26097A8
	public Vector2 GetSize() { }

	// RVA: 0x260982C Offset: 0x260982C VA: 0x260982C
	public void .ctor() { }

	// RVA: 0x26098B4 Offset: 0x26098B4 VA: 0x26098B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26098BC Offset: 0x26098BC VA: 0x26098BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TelescopeBtnState // TypeDefIndex: 18061
{

	// Fields
	public int value__; // 0x0
	public const UIPetSkillBigMapBtnController.TelescopeBtnState Normal = 0;
	public const UIPetSkillBigMapBtnController.TelescopeBtnState Clicking = 1;
	public const UIPetSkillBigMapBtnController.TelescopeBtnState Cancel = 2;
}
