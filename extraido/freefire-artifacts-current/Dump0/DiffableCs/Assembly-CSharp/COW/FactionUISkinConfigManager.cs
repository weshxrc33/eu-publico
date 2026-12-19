// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FactionUISkinConfigManager : SingletonModule<FactionUISkinConfigManager> // TypeDefIndex: 24860
{

	// Fields
	private CSVAsyncDataMap<uint, FactionUISkinData> m_FactionUISkinDataDict; // 0x18

	// Methods

	// RVA: 0x4534174 Offset: 0x4534174 VA: 0x4534174 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x453427C Offset: 0x453427C VA: 0x453427C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x453430C Offset: 0x453430C VA: 0x453430C
	public FactionUISkinData GetFactionUISkinData(uint gameMode, uint matchMode) { }

	// RVA: 0x4534510 Offset: 0x4534510 VA: 0x4534510
	public bool ShouldChangeHeadPic(uint gameMode, uint matchMode) { }

	// RVA: 0x45345A8 Offset: 0x45345A8 VA: 0x45345A8
	public bool IsCSPeakFenceConfigured() { }

	// RVA: 0x4534670 Offset: 0x4534670 VA: 0x4534670
	public ResourceID GetCSPeakTeamFenceRes(uint teamIndex) { }

	// RVA: 0x453479C Offset: 0x453479C VA: 0x453479C
	public Color GetColorByStringWithDefault(string colorString, Color defaultColor) { }

	[IDTag(0)]
	// RVA: 0x45348C4 Offset: 0x45348C4 VA: 0x45348C4
	public void SetColorByString(UISprite sprite, string colorString, uint type) { }

	[IDTag(1)]
	// RVA: 0x4534AA8 Offset: 0x4534AA8 VA: 0x4534AA8
	public void SetColorByString(UITexture sprite, string colorString, uint type) { }

	[IDTag(2)]
	// RVA: 0x4534C8C Offset: 0x4534C8C VA: 0x4534C8C
	public void SetColorByString(ParticleSystem particleSystem, string colorString) { }

	// RVA: 0x4534E04 Offset: 0x4534E04 VA: 0x4534E04
	public void .ctor() { }
}
