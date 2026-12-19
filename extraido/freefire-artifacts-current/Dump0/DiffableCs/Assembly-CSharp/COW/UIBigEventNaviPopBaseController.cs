// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBigEventNaviPopBaseController : UINaviPopController // TypeDefIndex: 15463
{

	// Methods

	// RVA: 0x19DDC64 Offset: 0x19DDC64 VA: 0x19DDC64 Slot: 78
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19DDCB8 Offset: 0x19DDCB8 VA: 0x19DDCB8 Slot: 79
	public virtual EActivity.SubType GetActivitySubType() { }

	// RVA: 0x19DD9D0 Offset: 0x19DD9D0 VA: 0x19DD9D0 Slot: 80
	public virtual UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x19D4DF0 Offset: 0x19D4DF0 VA: 0x19D4DF0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x19DA1A4 Offset: 0x19DA1A4 VA: 0x19DA1A4
	public void GoToV2Navigation(UINavigationUtil.UINavigationFrom from, uint gopos, string param, object extra) { }

	// RVA: 0x19D8334 Offset: 0x19D8334 VA: 0x19D8334
	public void LogClick(string posfix) { }

	// RVA: 0x19DA97C Offset: 0x19DA97C VA: 0x19DA97C
	public void SetCdnTextureView(UINetworkTextureExt cdnTexture, int cndType) { }

	// RVA: 0x19DDD0C Offset: 0x19DDD0C VA: 0x19DDD0C
	protected bool PlayAnim(Animation anim, string strAnim, out float length) { }

	// RVA: 0x19DDE90 Offset: 0x19DDE90 VA: 0x19DDE90
	protected float GetAnimLength(Animation anim, string strAnim) { }

	// RVA: 0x19DDFBC Offset: 0x19DDFBC VA: 0x19DDFBC
	protected void SampleAnimation(Animation anim, string strAnim, float time) { }

	// RVA: 0x19DD8E8 Offset: 0x19DD8E8 VA: 0x19DD8E8
	public void .ctor() { }

	// RVA: 0x19DE130 Offset: 0x19DE130 VA: 0x19DE130
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}
