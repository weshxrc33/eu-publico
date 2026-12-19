// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIListAnimQueueItem : MonoBehaviour // TypeDefIndex: 39381
{

	// Fields
	public TweenAlpha TweenA; // 0x20
	public TweenPosition TweenPos; // 0x28
	public TweenRotation TweenRot; // 0x30
	public TweenScale TweenS; // 0x38
	public Animation Animation_; // 0x40
	public Animator Animator_; // 0x48
	private int m_LastIndex; // 0x50
	private bool m_Played; // 0x54
	private UIEasyListItemController m_EasyListItemCtrl; // 0x58
	public Func<int> GetLastPlayIndex; // 0x60
	private int m_ShowIndex; // 0x68
	public bool IsSimpleItem; // 0x6C

	// Methods

	// RVA: 0x72ECA04 Offset: 0x72ECA04 VA: 0x72ECA04
	public void AutoFindAnim() { }

	// RVA: 0x72ECDD0 Offset: 0x72ECDD0 VA: 0x72ECDD0
	public void DisableAnim() { }

	// RVA: 0x72ED078 Offset: 0x72ED078 VA: 0x72ED078
	private void PlayAnim() { }

	// RVA: 0x72ED350 Offset: 0x72ED350 VA: 0x72ED350
	private void ResetToBegining() { }

	// RVA: 0x72E5168 Offset: 0x72E5168 VA: 0x72E5168
	public void ResetToEnd() { }

	// RVA: 0x72ED644 Offset: 0x72ED644 VA: 0x72ED644
	private void Update() { }

	// RVA: 0x72ED96C Offset: 0x72ED96C VA: 0x72ED96C
	public void SetShowIndex(int value) { }

	// RVA: 0x72ECBDC Offset: 0x72ECBDC VA: 0x72ECBDC
	public void InitPlayedState() { }

	// RVA: 0x72ED8BC Offset: 0x72ED8BC VA: 0x72ED8BC
	private int GetIndex() { }

	// RVA: 0x72ED980 Offset: 0x72ED980 VA: 0x72ED980
	public void .ctor() { }
}
