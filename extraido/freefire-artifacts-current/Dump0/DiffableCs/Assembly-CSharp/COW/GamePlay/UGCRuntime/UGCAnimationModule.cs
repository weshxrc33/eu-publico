// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal class UGCAnimationModule : IUGCModuleAnimation, IUGCModule // TypeDefIndex: 38212
{

	// Fields
	private Dictionary<string, UGCAnimationControllerEntity> ControllerMap; // 0x10
	private Dictionary<string, UGCAnimationStateEntity> StateMap; // 0x18
	private Dictionary<string, UGCAnimationClipEntity> ClipMap; // 0x20
	private UGCRuntime ugcRuntime; // 0x28
	private UGCEntityDataStore dataStore; // 0x30
	private Dictionary<string, UGCAnimationModule.ClientAnimationEntityGroup> customLevelObjectAnimationEntities; // 0x38
	private uint lastTickGameTime; // 0x40

	// Properties
	public UGCEntityDataStore DataStore { get; }

	// Methods

	// RVA: 0x6ECFB60 Offset: 0x6ECFB60 VA: 0x6ECFB60
	public UGCAnimationStateEntity LookupState(string entityID) { }

	// RVA: 0x6ECFC24 Offset: 0x6ECFC24 VA: 0x6ECFC24
	public UGCAnimationClipEntity LookupClip(string entityID) { }

	// RVA: 0x6ECFCE8 Offset: 0x6ECFCE8 VA: 0x6ECFCE8
	public UGCAnimationControllerEntity LookupController(string entityID) { }

	// RVA: 0x6ECFDAC Offset: 0x6ECFDAC VA: 0x6ECFDAC Slot: 5
	public void PlayAnimationController(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ED00D8 Offset: 0x6ED00D8 VA: 0x6ED00D8 Slot: 6
	public void SetAnimationBodyPartWeight(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ED022C Offset: 0x6ED022C VA: 0x6ED022C Slot: 7
	public void StopAnimationState(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ED0344 Offset: 0x6ED0344 VA: 0x6ED0344 Slot: 8
	public void ControlAnimationBodyParts(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ED0660 Offset: 0x6ED0660 VA: 0x6ED0660 Slot: 9
	public void SetAnimationClipSpeed(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ED082C Offset: 0x6ED082C VA: 0x6ED082C Slot: 10
	public void SetAnimationStateLoop(List<FGKOEGNKFBE> msgParams) { }

	// RVA: 0x6ECFFAC Offset: 0x6ECFFAC VA: 0x6ECFFAC
	public UGCAnimationControllerEntity ValidateAnimationController(string entityID) { }

	// RVA: 0x6ED0A2C Offset: 0x6ED0A2C VA: 0x6ED0A2C
	public void AddOrSetAnimationController(string entityID, UGCAnimationControllerEntity acEntity) { }

	// RVA: 0x6ED0B78 Offset: 0x6ED0B78 VA: 0x6ED0B78
	private void OnAddAnimationController(string entityID) { }

	// RVA: 0x6ED0BF4 Offset: 0x6ED0BF4 VA: 0x6ED0BF4
	private void OnRemoveAnimationController(string entityID) { }

	// RVA: 0x6ED0CF0 Offset: 0x6ED0CF0 VA: 0x6ED0CF0
	private void OnAddAnimationState(string entityID) { }

	// RVA: 0x6ED0E0C Offset: 0x6ED0E0C VA: 0x6ED0E0C
	private void OnRemoveAnimationState(string entityID) { }

	// RVA: 0x6ED0EB4 Offset: 0x6ED0EB4 VA: 0x6ED0EB4
	private void OnAddAnimationClip(string entityID) { }

	// RVA: 0x6ED0FD0 Offset: 0x6ED0FD0 VA: 0x6ED0FD0
	private void OnRemoveAnimationClip(string entityID) { }

	// RVA: 0x6ED1078 Offset: 0x6ED1078 VA: 0x6ED1078
	public UGCEntityDataStore get_DataStore() { }

	// RVA: 0x6ED10D8 Offset: 0x6ED10D8 VA: 0x6ED10D8
	public IUGCModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6ED1150 Offset: 0x6ED1150 VA: 0x6ED1150 Slot: 11
	public void Init(object[] args) { }

	// RVA: 0x6ED142C Offset: 0x6ED142C VA: 0x6ED142C Slot: 12
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6ED1490 Offset: 0x6ED1490 VA: 0x6ED1490
	private void OnAddCustomLevelObject(string entityID) { }

	// RVA: 0x6ED21E4 Offset: 0x6ED21E4 VA: 0x6ED21E4
	private void OnRemoveCustomLevelObject(string entityID) { }

	// RVA: 0x6ED22E8 Offset: 0x6ED22E8 VA: 0x6ED22E8
	private void RemoveClientAnimationEntityGroup(UGCAnimationModule.ClientAnimationEntityGroup group) { }

	// RVA: 0x6ED237C Offset: 0x6ED237C VA: 0x6ED237C
	private void RemoveClientAnimationEntity(string entityID) { }

	// RVA: 0x6ED2440 Offset: 0x6ED2440 VA: 0x6ED2440 Slot: 13
	public void Destroy() { }

	// RVA: 0x6ED1BA0 Offset: 0x6ED1BA0 VA: 0x6ED1BA0 Slot: 4
	public UGCLogicEntity CreateAnimationController(string attachEntityID, string animationControllerResUUID) { }

	// RVA: 0x6ED29B8 Offset: 0x6ED29B8 VA: 0x6ED29B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ClientAnimationEntityGroup // TypeDefIndex: 38211
{

	// Fields
	public string ControllerEntityID; // 0x10
	public string StateEntityID; // 0x18
	public string ClipEntityID; // 0x20

	// Methods

	// RVA: 0x6ED29B0 Offset: 0x6ED29B0 VA: 0x6ED29B0
	public void .ctor() { }
}
