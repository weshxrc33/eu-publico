// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewPlayerV3ExploreCampTaskItemController : UIBaseController // TypeDefIndex: 18101
{

	// Fields
	private const string ANIM_CLIP_NAME_IN = "UIFX_UINewPlayerV3ExploreCampTaskItem_In";
	private const string ANIM_CLIP_NAME_OUT = "UIFX_UINewPlayerV3ExploreCampTaskItem_Out";
	private UINewPlayerV3ExploreCampTaskItemView m_View; // 0xB0
	private uint m_SectionID; // 0xB8
	private uint m_TaskID; // 0xBC
	private string m_TaskDes; // 0xC0
	private uint m_TaskMaxProgress; // 0xC8
	private string m_CDNPopWndPicUrl; // 0xD0
	private string m_CDNPopWndTitle; // 0xD8

	// Methods

	// RVA: 0x26385D0 Offset: 0x26385D0 VA: 0x26385D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2638684 Offset: 0x2638684 VA: 0x2638684 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26388B8 Offset: 0x26388B8 VA: 0x26388B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26366F4 Offset: 0x26366F4 VA: 0x26366F4
	public void InitView(uint taskID) { }

	// RVA: 0x2636AD8 Offset: 0x2636AD8 VA: 0x2636AD8
	public void RefreshView() { }

	// RVA: 0x26389FC Offset: 0x26389FC VA: 0x26389FC
	private void OnClick() { }

	// RVA: 0x263891C Offset: 0x263891C VA: 0x263891C
	public void ChangeFinishBg(bool isFinished) { }

	// RVA: 0x2637EF0 Offset: 0x2637EF0 VA: 0x2637EF0
	public void PlayAppearAnim() { }

	// RVA: 0x2638BA8 Offset: 0x2638BA8 VA: 0x2638BA8
	public float GetAppearAnimLength() { }

	// RVA: 0x2637DF0 Offset: 0x2637DF0 VA: 0x2637DF0
	public void PlayDisappearAnim() { }

	// RVA: 0x2637144 Offset: 0x2637144 VA: 0x2637144
	public float GetDisappearAnimLength() { }

	// RVA: 0x2637D80 Offset: 0x2637D80 VA: 0x2637D80
	public void StopAllAnim() { }

	// RVA: 0x2638C8C Offset: 0x2638C8C VA: 0x2638C8C
	public void .ctor() { }

	// RVA: 0x2638D14 Offset: 0x2638D14 VA: 0x2638D14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2638D1C Offset: 0x2638D1C VA: 0x2638D1C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
