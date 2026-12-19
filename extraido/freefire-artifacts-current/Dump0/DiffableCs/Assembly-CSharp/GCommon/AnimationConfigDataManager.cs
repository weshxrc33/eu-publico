// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class AnimationConfigDataManager : SingletonModule<AnimationConfigDataManager> // TypeDefIndex: 38776
{

	// Fields
	private Dictionary<int, AnimationConfigData> m_AnimConfigDatas; // 0x18
	private Dictionary<long, AnimationBlendConfigData> m_AnimBlendConfigDatas; // 0x20
	private Dictionary<string, AnimationConfigData> m_StateConfigDict; // 0x28
	public Dictionary<string, AnimationConfigData> m_AnimAliasConfigDict; // 0x30

	// Properties
	public Dictionary<int, AnimationConfigData> AnimConfigDatas { get; }

	// Methods

	// RVA: 0x714A9E8 Offset: 0x714A9E8 VA: 0x714A9E8
	public Dictionary<int, AnimationConfigData> get_AnimConfigDatas() { }

	// RVA: 0x714A9F0 Offset: 0x714A9F0 VA: 0x714A9F0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x714AA9C Offset: 0x714AA9C VA: 0x714AA9C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x714AFA4 Offset: 0x714AFA4 VA: 0x714AFA4
	public AnimationBlendConfigData GetAnimBlendConfigData(AnimationID fadeOut, AnimationID fadeIn) { }

	// RVA: 0x714B24C Offset: 0x714B24C VA: 0x714B24C
	public AnimationConfigData GetAnimConfigData(int id) { }

	// RVA: 0x714B2D0 Offset: 0x714B2D0 VA: 0x714B2D0
	public AnimationConfigData GetAnimConfigByState(string stateName) { }

	// RVA: 0x714B354 Offset: 0x714B354 VA: 0x714B354
	public AnimationConfigData GetAnimConfigByAlias(string alias) { }

	// RVA: 0x714B3D8 Offset: 0x714B3D8 VA: 0x714B3D8
	public void .ctor() { }
}
