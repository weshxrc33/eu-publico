// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHUDFeedbackItemBaseController : UIBaseController // TypeDefIndex: 21365
{

	// Fields
	private TweenAlpha m_TweenAlpha; // 0xB0
	private TweenScale m_TweenScale; // 0xB8

	// Methods

	//  Slot: 56
	public abstract void ShowIcon(NotificationData data);

	// RVA: 0x34FDF50 Offset: 0x34FDF50 VA: 0x34FDF50 Slot: 57
	public virtual void HideIcon() { }

	// RVA: 0x34FDFC4 Offset: 0x34FDFC4 VA: 0x34FDFC4 Slot: 58
	public virtual float GetDisplayDuration() { }

	// RVA: 0x34FE024 Offset: 0x34FE024 VA: 0x34FE024 Slot: 59
	public virtual float PlayKillNotifyInLobby(uint weaponSkinId, bool loop = true, bool playSound = true, int maxDepth = 30) { }

	// RVA: 0x34FE0B4 Offset: 0x34FE0B4 VA: 0x34FE0B4 Slot: 60
	protected virtual GameObject GetLabelRoot() { }

	// RVA: 0x34FE114 Offset: 0x34FE114 VA: 0x34FE114
	public void Sample(float time) { }

	// RVA: 0x34FE2B8 Offset: 0x34FE2B8 VA: 0x34FE2B8
	public void PlayTween() { }

	// RVA: 0x34FE404 Offset: 0x34FE404 VA: 0x34FE404
	public void ResetLanelAnimation() { }

	// RVA: 0x34FE570 Offset: 0x34FE570 VA: 0x34FE570
	public void AddLabelAnimation(TweenAlpha srcAlpha, TweenScale srcScale) { }

	// RVA: 0x34FE8BC Offset: 0x34FE8BC VA: 0x34FE8BC
	private void CopyTween(UITweener src, UITweener dest) { }

	// RVA: 0x34FE94C Offset: 0x34FE94C VA: 0x34FE94C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34FE9D0 Offset: 0x34FE9D0 VA: 0x34FE9D0
	protected void .ctor() { }

	// RVA: 0x34FEA58 Offset: 0x34FEA58 VA: 0x34FEA58
	public void <>iFixBaseProxy_OnUIDestory() { }
}
