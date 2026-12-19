// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCollectionTrial : UIBaseModel // TypeDefIndex: 25711
{

	// Fields
	private uint m_TrialCollectionId; // 0x1C
	private uint m_SkinId; // 0x20
	private uint m_ReturnGoPos; // 0x24
	private string m_ReturnSubGoPos; // 0x28
	private FrontendPreviewType m_PreviewType; // 0x30
	private bool m_IsFinishMoveTrial; // 0x34
	private bool m_IsFinalshotTrial; // 0x35

	// Properties
	public bool IsFinishMoveTrial { get; set; }
	public bool IsFinalshotTrial { get; set; }

	// Methods

	// RVA: 0x47A35AC Offset: 0x47A35AC VA: 0x47A35AC
	public void SetTrialCollectionId(uint collectionId, uint gopos, string subgopos, FrontendPreviewType type) { }

	// RVA: 0x47A37C4 Offset: 0x47A37C4 VA: 0x47A37C4
	public bool get_IsFinishMoveTrial() { }

	// RVA: 0x47A381C Offset: 0x47A381C VA: 0x47A381C
	public void set_IsFinishMoveTrial(bool value) { }

	// RVA: 0x47A3884 Offset: 0x47A3884 VA: 0x47A3884
	public bool get_IsFinalshotTrial() { }

	// RVA: 0x47A38DC Offset: 0x47A38DC VA: 0x47A38DC
	public void set_IsFinalshotTrial(bool value) { }

	// RVA: 0x47A3944 Offset: 0x47A3944 VA: 0x47A3944
	public uint GetTrialCollectionId() { }

	// RVA: 0x47A39A4 Offset: 0x47A39A4 VA: 0x47A39A4
	public void SetCurrentWeaponSkinId(uint skinId) { }

	// RVA: 0x47A3A7C Offset: 0x47A3A7C VA: 0x47A3A7C
	public uint GetCurrentTrialSkinId() { }

	// RVA: 0x47A3ADC Offset: 0x47A3ADC VA: 0x47A3ADC
	public FrontendPreviewType GetCurrentPreviewType() { }

	// RVA: 0x47A3B3C Offset: 0x47A3B3C VA: 0x47A3B3C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47A3B9C Offset: 0x47A3B9C VA: 0x47A3B9C
	public void ReturnCollectionTrial() { }

	// RVA: 0x47A3C84 Offset: 0x47A3C84 VA: 0x47A3C84
	public void ClearData() { }

	// RVA: 0x47A3D24 Offset: 0x47A3D24 VA: 0x47A3D24 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47A36E8 Offset: 0x47A36E8 VA: 0x47A36E8
	public bool EnableTrialAddPickUpWeapon() { }

	// RVA: 0x47A3D9C Offset: 0x47A3D9C VA: 0x47A3D9C
	public void .ctor() { }

	// RVA: 0x47A3DA4 Offset: 0x47A3DA4 VA: 0x47A3DA4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
