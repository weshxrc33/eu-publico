// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyAvatarTransformerBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22530
{

	// Fields
	protected UIModelEmote m_ModelEmote; // 0xB0
	protected UIMaleAvatar m_CurAvatar; // 0xB8
	protected TransformData m_transformData; // 0xC0
	protected CSSharedItemData m_ItemData; // 0xC8
	public UINewDownloadInfoController m_DownloaderCtrl; // 0xD0
	protected UILobbyAvatarTransformerBaseView m_BaseView; // 0xD8

	// Methods

	// RVA: 0x3B48E24 Offset: 0x3B48E24 VA: 0x3B48E24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B48F24 Offset: 0x3B48F24 VA: 0x3B48F24 Slot: 58
	public virtual void Init(uint transformerId) { }

	// RVA: 0x3B490E4 Offset: 0x3B490E4 VA: 0x3B490E4 Slot: 59
	public virtual void SetCurAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x3B4915C Offset: 0x3B4915C VA: 0x3B4915C
	protected void RefreshView() { }

	// RVA: 0x3B49614 Offset: 0x3B49614 VA: 0x3B49614 Slot: 60
	protected virtual void RefreshTransformerSprite() { }

	// RVA: 0x3B498B4 Offset: 0x3B498B4 VA: 0x3B498B4 Slot: 61
	protected virtual void RefreshTransformerVFX() { }

	// RVA: 0x3B499F4 Offset: 0x3B499F4 VA: 0x3B499F4 Slot: 62
	protected virtual EAvatarModelIngameType GetUITransformType() { }

	// RVA: 0x3B49A50 Offset: 0x3B49A50 VA: 0x3B49A50 Slot: 63
	protected virtual void OnTryTransform() { }

	// RVA: 0x3B49CE4 Offset: 0x3B49CE4 VA: 0x3B49CE4 Slot: 64
	protected virtual void BtnTransformClick(int transformerType) { }

	// RVA: 0x3B49FDC Offset: 0x3B49FDC VA: 0x3B49FDC
	private void CloseEmotePanel() { }

	// RVA: 0x3B49C08 Offset: 0x3B49C08 VA: 0x3B49C08
	private bool IsPlayingTransformAnim() { }

	// RVA: 0x3B491F4 Offset: 0x3B491F4 VA: 0x3B491F4
	private void UpdateDownloadStatus() { }

	// RVA: 0x3B4A09C Offset: 0x3B4A09C VA: 0x3B4A09C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B4A188 Offset: 0x3B4A188 VA: 0x3B4A188 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B4A214 Offset: 0x3B4A214 VA: 0x3B4A214
	public void .ctor() { }

	// RVA: 0x3B4A29C Offset: 0x3B4A29C VA: 0x3B4A29C
	public void <>iFixBaseProxy_OnUIInit() { }
}
