// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWL26SYSSendGiftItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 15642
{

	// Fields
	private UIWL26SYSSendGiftItemView m_View; // 0xB0
	private WL26SysFriendInfo m_FriendInfo; // 0xB8
	private UIModelWL26SYS m_ModelWL26SYS; // 0xC0
	private UIModelFriends m_ModelFriends; // 0xC8
	private UIBaseProfileInfoController m_ProfileInfoController; // 0xD0
	private GameObject m_GiftSuccessEffect; // 0xD8
	private int m_InputCount; // 0xE0
	private const float GIFT_SUCCESS_EFFECT_FALLBACK_DURATION = 3;

	// Methods

	// RVA: 0x1A3792C Offset: 0x1A3792C VA: 0x1A3792C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A379D8 Offset: 0x1A379D8 VA: 0x1A379D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A37EB4 Offset: 0x1A37EB4 VA: 0x1A37EB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A38018 Offset: 0x1A38018 VA: 0x1A38018
	public bool PlayGiftSuccessEffect(ulong friendId) { }

	// RVA: 0x1A37F18 Offset: 0x1A37F18 VA: 0x1A37F18
	private void ClearGiftSuccessEffect() { }

	// RVA: 0x1A3837C Offset: 0x1A3837C VA: 0x1A3837C
	private void OnClickSendGiftBtn() { }

	// RVA: 0x1A384A0 Offset: 0x1A384A0 VA: 0x1A384A0
	private void OnClickPlusBtn() { }

	// RVA: 0x1A38548 Offset: 0x1A38548 VA: 0x1A38548
	private void OnClickMinusBtn() { }

	// RVA: 0x1A385DC Offset: 0x1A385DC VA: 0x1A385DC
	private void OnCountInputSubmit() { }

	// RVA: 0x1A38730 Offset: 0x1A38730 VA: 0x1A38730
	private void RefreshCountInput() { }

	// RVA: 0x1A387AC Offset: 0x1A387AC VA: 0x1A387AC
	private void OnCountInputChanged() { }

	// RVA: 0x1A38900 Offset: 0x1A38900 VA: 0x1A38900
	private int GetInputCount() { }

	// RVA: 0x1A389BC Offset: 0x1A389BC VA: 0x1A389BC Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1A38EF0 Offset: 0x1A38EF0 VA: 0x1A38EF0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1A38F80 Offset: 0x1A38F80 VA: 0x1A38F80 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1A38D48 Offset: 0x1A38D48 VA: 0x1A38D48
	public void RefreshGiftView() { }

	// RVA: 0x1A38B74 Offset: 0x1A38B74 VA: 0x1A38B74
	private void SetProfileInfo(BaseProfileInfo profileInfo) { }

	// RVA: 0x1A39024 Offset: 0x1A39024 VA: 0x1A39024
	public void .ctor() { }

	// RVA: 0x1A390BC Offset: 0x1A390BC VA: 0x1A390BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A390C4 Offset: 0x1A390C4 VA: 0x1A390C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
