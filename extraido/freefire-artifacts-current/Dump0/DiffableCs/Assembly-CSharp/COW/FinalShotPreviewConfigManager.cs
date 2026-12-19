// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FinalShotPreviewConfigManager : SingletonModule<FinalShotPreviewConfigManager> // TypeDefIndex: 25673
{

	// Fields
	private const uint DefaultFinalShot = 0;
	private Dictionary<uint, Dictionary<uint, FinalShotPreviewConfig>> m_DicFinalShotPreviewConfig; // 0x18

	// Methods

	// RVA: 0x4780234 Offset: 0x4780234 VA: 0x4780234 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x47802C4 Offset: 0x47802C4 VA: 0x47802C4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4780680 Offset: 0x4780680 VA: 0x4780680
	public FinalShotPreviewConfig GetConfigByPreviewTypeAndFinalShotId(FrontendPreviewType type, uint fianlShotId) { }

	// RVA: 0x47807C8 Offset: 0x47807C8 VA: 0x47807C8
	public void .ctor() { }
}
