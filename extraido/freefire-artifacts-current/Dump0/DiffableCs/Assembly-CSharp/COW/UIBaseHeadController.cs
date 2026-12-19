// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseHeadController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19838
{

	// Fields
	private UIBaseHeadView m_View; // 0xB0
	private BaseProfileInfo m_ProfileData; // 0xB8
	private GameObject m_AvatarFrame; // 0xC0
	private ResourceID m_AvatarFrameRes; // 0xC8
	private UIModelPrime m_ModelPrime; // 0xD0
	private bool m_ForceFakeHead; // 0xD8
	public Action BtnCallBack; // 0xE0

	// Methods

	// RVA: 0x2D95360 Offset: 0x2D95360 VA: 0x2D95360
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D9540C Offset: 0x2D9540C VA: 0x2D9540C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D95728 Offset: 0x2D95728 VA: 0x2D95728
	public void SetUIData(BaseProfileInfo data, bool forceFakeHead = false) { }

	// RVA: 0x2D95E20 Offset: 0x2D95E20 VA: 0x2D95E20
	public void UpdateHeadPic(HeadPicData data) { }

	// RVA: 0x2D95920 Offset: 0x2D95920 VA: 0x2D95920
	private void ShowFakeHead() { }

	// RVA: 0x2D959F0 Offset: 0x2D959F0 VA: 0x2D959F0
	private void RefreshAvatarFrame() { }

	// RVA: 0x2D96068 Offset: 0x2D96068 VA: 0x2D96068
	private ResourceID GetAvatarFrameRes(BaseProfileInfo data) { }

	// RVA: 0x2D95F94 Offset: 0x2D95F94 VA: 0x2D95F94
	private void HideAvatarFrame() { }

	// RVA: 0x2D96244 Offset: 0x2D96244 VA: 0x2D96244 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D96304 Offset: 0x2D96304 VA: 0x2D96304 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D96510 Offset: 0x2D96510 VA: 0x2D96510
	public void .ctor() { }

	// RVA: 0x2D965EC Offset: 0x2D965EC VA: 0x2D965EC
	public void <>iFixBaseProxy_OnUIInit() { }
}
