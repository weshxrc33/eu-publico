// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[UsedByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerParameter.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
public class Animator : Behaviour // TypeDefIndex: 43810
{

	// Properties
	public bool isOptimizable { get; }
	public bool isHuman { get; }
	public bool hasRootMotion { get; }
	internal bool isRootPositionOrRotationControlledByCurves { get; }
	public float humanScale { get; }
	public bool isInitialized { get; }
	public Vector3 deltaPosition { get; }
	public Quaternion deltaRotation { get; }
	public Vector3 velocity { get; }
	public Vector3 angularVelocity { get; }
	public Vector3 rootPosition { get; set; }
	public Quaternion rootRotation { get; set; }
	public bool applyRootMotion { get; set; }
	[Obsolete("Animator.linearVelocityBlending is no longer used and has been deprecated.")]
	public bool linearVelocityBlending { get; set; }
	[Obsolete("Animator.animatePhysics has been deprecated. Use Animator.updateMode instead.")]
	public bool animatePhysics { get; set; }
	public AnimatorUpdateMode updateMode { get; set; }
	public bool hasTransformHierarchy { get; }
	internal bool allowConstantClipSamplingOptimization { get; set; }
	public float gravityWeight { get; }
	public Vector3 bodyPosition { get; set; }
	internal Vector3 bodyPositionInternal { get; set; }
	public Quaternion bodyRotation { get; set; }
	internal Quaternion bodyRotationInternal { get; set; }
	public bool stabilizeFeet { get; set; }
	public int layerCount { get; }
	public AnimatorControllerParameter[] parameters { get; }
	public int parameterCount { get; }
	public float feetPivotActive { get; set; }
	public float pivotWeight { get; }
	public Vector3 pivotPosition { get; }
	public bool isMatchingTarget { get; }
	public float speed { get; set; }
	public Vector3 targetPosition { get; }
	public Quaternion targetRotation { get; }
	public Transform avatarRoot { get; }
	public AnimatorCullingMode cullingMode { get; set; }
	public float playbackTime { get; set; }
	public float recorderStartTime { get; set; }
	public float recorderStopTime { get; set; }
	public AnimatorRecorderMode recorderMode { get; }
	public RuntimeAnimatorController runtimeAnimatorController { get; set; }
	public bool hasBoundPlayables { get; }
	public Avatar avatar { get; set; }
	public PlayableGraph playableGraph { get; }
	public bool layersAffectMassCenter { get; set; }
	public float leftFeetBottomHeight { get; }
	public float rightFeetBottomHeight { get; }
	[NativeConditional("UNITY_EDITOR")]
	internal bool supportsOnAnimatorMove { get; }
	public bool logWarnings { get; set; }
	public bool fireEvents { get; set; }
	[Obsolete("keepAnimatorControllerStateOnDisable is deprecated, use keepAnimatorStateOnDisable instead. (UnityUpgradable) -> keepAnimatorStateOnDisable", false)]
	public bool keepAnimatorControllerStateOnDisable { get; set; }
	public bool keepAnimatorStateOnDisable { get; set; }
	public bool writeDefaultValuesOnDisable { get; set; }

	// Methods

	[NativeMethod("IsOptimizable")]
	// RVA: 0x8D1C764 Offset: 0x8D1C764 VA: 0x8D1C764
	public bool get_isOptimizable() { }

	[NativeMethod("IsHuman")]
	// RVA: 0x8D1C7B4 Offset: 0x8D1C7B4 VA: 0x8D1C7B4
	public bool get_isHuman() { }

	[NativeMethod("HasRootMotion")]
	// RVA: 0x8D1C804 Offset: 0x8D1C804 VA: 0x8D1C804
	public bool get_hasRootMotion() { }

	[NativeMethod("IsRootTranslationOrRotationControllerByCurves")]
	// RVA: 0x8D1C854 Offset: 0x8D1C854 VA: 0x8D1C854
	internal bool get_isRootPositionOrRotationControlledByCurves() { }

	// RVA: 0x8D1C8A4 Offset: 0x8D1C8A4 VA: 0x8D1C8A4
	public float get_humanScale() { }

	[NativeMethod("IsInitialized")]
	// RVA: 0x8D1C8F4 Offset: 0x8D1C8F4 VA: 0x8D1C8F4
	public bool get_isInitialized() { }

	// RVA: 0x8D1C944 Offset: 0x8D1C944 VA: 0x8D1C944
	public float GetFloat(string name) { }

	// RVA: 0x8D1CA0C Offset: 0x8D1CA0C VA: 0x8D1CA0C
	public float GetFloat(int id) { }

	// RVA: 0x8D1CAD4 Offset: 0x8D1CAD4 VA: 0x8D1CAD4
	public void SetFloat(string name, float value) { }

	// RVA: 0x8D1CBC4 Offset: 0x8D1CBC4 VA: 0x8D1CBC4
	public void SetFloat(string name, float value, float dampTime, float deltaTime) { }

	// RVA: 0x8D1CCEC Offset: 0x8D1CCEC VA: 0x8D1CCEC
	public void SetFloat(int id, float value) { }

	// RVA: 0x8D1CDDC Offset: 0x8D1CDDC VA: 0x8D1CDDC
	public void SetFloat(int id, float value, float dampTime, float deltaTime) { }

	// RVA: 0x8D1CF04 Offset: 0x8D1CF04 VA: 0x8D1CF04
	public bool GetBool(string name) { }

	// RVA: 0x8D1CFCC Offset: 0x8D1CFCC VA: 0x8D1CFCC
	public bool GetBool(int id) { }

	// RVA: 0x8D1D094 Offset: 0x8D1D094 VA: 0x8D1D094
	public void SetBool(string name, bool value) { }

	// RVA: 0x8D1D16C Offset: 0x8D1D16C VA: 0x8D1D16C
	public void SetBool(int id, bool value) { }

	// RVA: 0x8D1D244 Offset: 0x8D1D244 VA: 0x8D1D244
	public int GetInteger(string name) { }

	// RVA: 0x8D1D30C Offset: 0x8D1D30C VA: 0x8D1D30C
	public int GetInteger(int id) { }

	// RVA: 0x8D1D3D4 Offset: 0x8D1D3D4 VA: 0x8D1D3D4
	public void SetInteger(string name, int value) { }

	// RVA: 0x8D1D4AC Offset: 0x8D1D4AC VA: 0x8D1D4AC
	public void SetInteger(int id, int value) { }

	// RVA: 0x8D1D584 Offset: 0x8D1D584 VA: 0x8D1D584
	public void SetTrigger(string name) { }

	// RVA: 0x8D1D64C Offset: 0x8D1D64C VA: 0x8D1D64C
	public void SetTrigger(int id) { }

	// RVA: 0x8D1D714 Offset: 0x8D1D714 VA: 0x8D1D714
	public void ResetTrigger(string name) { }

	// RVA: 0x8D1D7DC Offset: 0x8D1D7DC VA: 0x8D1D7DC
	public void ResetTrigger(int id) { }

	// RVA: 0x8D1D8A4 Offset: 0x8D1D8A4 VA: 0x8D1D8A4
	public bool IsParameterControlledByCurve(string name) { }

	// RVA: 0x8D1D96C Offset: 0x8D1D96C VA: 0x8D1D96C
	public bool IsParameterControlledByCurve(int id) { }

	// RVA: 0x8D1DA34 Offset: 0x8D1DA34 VA: 0x8D1DA34
	public Vector3 get_deltaPosition() { }

	// RVA: 0x8D1DAFC Offset: 0x8D1DAFC VA: 0x8D1DAFC
	public Quaternion get_deltaRotation() { }

	// RVA: 0x8D1DBC0 Offset: 0x8D1DBC0 VA: 0x8D1DBC0
	public Vector3 get_velocity() { }

	// RVA: 0x8D1DC88 Offset: 0x8D1DC88 VA: 0x8D1DC88
	public Vector3 get_angularVelocity() { }

	[NativeMethod("GetAvatarPosition")]
	// RVA: 0x8D1DD50 Offset: 0x8D1DD50 VA: 0x8D1DD50
	public Vector3 get_rootPosition() { }

	[NativeMethod("SetAvatarPosition")]
	// RVA: 0x8D1DE18 Offset: 0x8D1DE18 VA: 0x8D1DE18
	public void set_rootPosition(Vector3 value) { }

	[NativeMethod("GetAvatarRotation")]
	// RVA: 0x8D1DEF0 Offset: 0x8D1DEF0 VA: 0x8D1DEF0
	public Quaternion get_rootRotation() { }

	[NativeMethod("SetAvatarRotation")]
	// RVA: 0x8D1DFB4 Offset: 0x8D1DFB4 VA: 0x8D1DFB4
	public void set_rootRotation(Quaternion value) { }

	// RVA: 0x8D1E08C Offset: 0x8D1E08C VA: 0x8D1E08C
	public bool get_applyRootMotion() { }

	// RVA: 0x8D1E0DC Offset: 0x8D1E0DC VA: 0x8D1E0DC
	public void set_applyRootMotion(bool value) { }

	// RVA: 0x8D1E140 Offset: 0x8D1E140 VA: 0x8D1E140
	public bool get_linearVelocityBlending() { }

	// RVA: 0x8D1E190 Offset: 0x8D1E190 VA: 0x8D1E190
	public void set_linearVelocityBlending(bool value) { }

	// RVA: 0x8D1E1F4 Offset: 0x8D1E1F4 VA: 0x8D1E1F4
	public bool get_animatePhysics() { }

	// RVA: 0x8D1E2AC Offset: 0x8D1E2AC VA: 0x8D1E2AC
	public void set_animatePhysics(bool value) { }

	// RVA: 0x8D1E25C Offset: 0x8D1E25C VA: 0x8D1E25C
	public AnimatorUpdateMode get_updateMode() { }

	// RVA: 0x8D1E318 Offset: 0x8D1E318 VA: 0x8D1E318
	public void set_updateMode(AnimatorUpdateMode value) { }

	// RVA: 0x8D1E37C Offset: 0x8D1E37C VA: 0x8D1E37C
	public bool get_hasTransformHierarchy() { }

	// RVA: 0x8D1E3CC Offset: 0x8D1E3CC VA: 0x8D1E3CC
	internal bool get_allowConstantClipSamplingOptimization() { }

	// RVA: 0x8D1E41C Offset: 0x8D1E41C VA: 0x8D1E41C
	internal void set_allowConstantClipSamplingOptimization(bool value) { }

	// RVA: 0x8D1E480 Offset: 0x8D1E480 VA: 0x8D1E480
	public float get_gravityWeight() { }

	// RVA: 0x8D1E4D0 Offset: 0x8D1E4D0 VA: 0x8D1E4D0
	public Vector3 get_bodyPosition() { }

	// RVA: 0x8D1E694 Offset: 0x8D1E694 VA: 0x8D1E694
	public void set_bodyPosition(Vector3 value) { }

	[NativeMethod("GetBodyPosition")]
	// RVA: 0x8D1E630 Offset: 0x8D1E630 VA: 0x8D1E630
	internal Vector3 get_bodyPositionInternal() { }

	[NativeMethod("SetBodyPosition")]
	// RVA: 0x8D1E70C Offset: 0x8D1E70C VA: 0x8D1E70C
	internal void set_bodyPositionInternal(Vector3 value) { }

	// RVA: 0x8D1E848 Offset: 0x8D1E848 VA: 0x8D1E848
	public Quaternion get_bodyRotation() { }

	// RVA: 0x8D1E908 Offset: 0x8D1E908 VA: 0x8D1E908
	public void set_bodyRotation(Quaternion value) { }

	[NativeMethod("GetBodyRotation")]
	// RVA: 0x8D1E8A8 Offset: 0x8D1E8A8 VA: 0x8D1E8A8
	internal Quaternion get_bodyRotationInternal() { }

	[NativeMethod("SetBodyRotation")]
	// RVA: 0x8D1E984 Offset: 0x8D1E984 VA: 0x8D1E984
	internal void set_bodyRotationInternal(Quaternion value) { }

	// RVA: 0x8D1EAC0 Offset: 0x8D1EAC0 VA: 0x8D1EAC0
	public Vector3 GetIKPosition(AvatarIKGoal goal) { }

	// RVA: 0x8D1EB34 Offset: 0x8D1EB34 VA: 0x8D1EB34
	private Vector3 GetGoalPosition(AvatarIKGoal goal) { }

	// RVA: 0x8D1EC14 Offset: 0x8D1EC14 VA: 0x8D1EC14
	public void SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition) { }

	// RVA: 0x8D1EC9C Offset: 0x8D1EC9C VA: 0x8D1EC9C
	private void SetGoalPosition(AvatarIKGoal goal, Vector3 goalPosition) { }

	// RVA: 0x8D1ED74 Offset: 0x8D1ED74 VA: 0x8D1ED74
	public Quaternion GetIKRotation(AvatarIKGoal goal) { }

	// RVA: 0x8D1EDE4 Offset: 0x8D1EDE4 VA: 0x8D1EDE4
	private Quaternion GetGoalRotation(AvatarIKGoal goal) { }

	// RVA: 0x8D1EEC0 Offset: 0x8D1EEC0 VA: 0x8D1EEC0
	public void SetIKRotation(AvatarIKGoal goal, Quaternion goalRotation) { }

	// RVA: 0x8D1EF4C Offset: 0x8D1EF4C VA: 0x8D1EF4C
	private void SetGoalRotation(AvatarIKGoal goal, Quaternion goalRotation) { }

	// RVA: 0x8D1F024 Offset: 0x8D1F024 VA: 0x8D1F024
	public float GetIKPositionWeight(AvatarIKGoal goal) { }

	// RVA: 0x8D1F090 Offset: 0x8D1F090 VA: 0x8D1F090
	private float GetGoalWeightPosition(AvatarIKGoal goal) { }

	// RVA: 0x8D1F0F4 Offset: 0x8D1F0F4 VA: 0x8D1F0F4
	public void SetIKPositionWeight(AvatarIKGoal goal, float value) { }

	// RVA: 0x8D1F158 Offset: 0x8D1F158 VA: 0x8D1F158
	private void SetGoalWeightPosition(AvatarIKGoal goal, float value) { }

	// RVA: 0x8D1F1D0 Offset: 0x8D1F1D0 VA: 0x8D1F1D0
	public float GetIKRotationWeight(AvatarIKGoal goal) { }

	// RVA: 0x8D1F23C Offset: 0x8D1F23C VA: 0x8D1F23C
	private float GetGoalWeightRotation(AvatarIKGoal goal) { }

	// RVA: 0x8D1F2A0 Offset: 0x8D1F2A0 VA: 0x8D1F2A0
	public void SetIKRotationWeight(AvatarIKGoal goal, float value) { }

	// RVA: 0x8D1F304 Offset: 0x8D1F304 VA: 0x8D1F304
	private void SetGoalWeightRotation(AvatarIKGoal goal, float value) { }

	// RVA: 0x8D1F37C Offset: 0x8D1F37C VA: 0x8D1F37C
	public Vector3 GetIKHintPosition(AvatarIKHint hint) { }

	// RVA: 0x8D1F3F0 Offset: 0x8D1F3F0 VA: 0x8D1F3F0
	private Vector3 GetHintPosition(AvatarIKHint hint) { }

	// RVA: 0x8D1F4D0 Offset: 0x8D1F4D0 VA: 0x8D1F4D0
	public void SetIKHintPosition(AvatarIKHint hint, Vector3 hintPosition) { }

	// RVA: 0x8D1F558 Offset: 0x8D1F558 VA: 0x8D1F558
	private void SetHintPosition(AvatarIKHint hint, Vector3 hintPosition) { }

	// RVA: 0x8D1F630 Offset: 0x8D1F630 VA: 0x8D1F630
	public float GetIKHintPositionWeight(AvatarIKHint hint) { }

	// RVA: 0x8D1F69C Offset: 0x8D1F69C VA: 0x8D1F69C
	private float GetHintWeightPosition(AvatarIKHint hint) { }

	// RVA: 0x8D1F700 Offset: 0x8D1F700 VA: 0x8D1F700
	public void SetIKHintPositionWeight(AvatarIKHint hint, float value) { }

	// RVA: 0x8D1F764 Offset: 0x8D1F764 VA: 0x8D1F764
	private void SetHintWeightPosition(AvatarIKHint hint, float value) { }

	// RVA: 0x8D1F7DC Offset: 0x8D1F7DC VA: 0x8D1F7DC
	public void SetLookAtPosition(Vector3 lookAtPosition) { }

	[NativeMethod("SetLookAtPosition")]
	// RVA: 0x8D1F854 Offset: 0x8D1F854 VA: 0x8D1F854
	private void SetLookAtPositionInternal(Vector3 lookAtPosition) { }

	// RVA: 0x8D1F92C Offset: 0x8D1F92C VA: 0x8D1F92C
	public void SetLookAtWeight(float weight) { }

	// RVA: 0x8D1FA2C Offset: 0x8D1FA2C VA: 0x8D1FA2C
	public void SetLookAtWeight(float weight, float bodyWeight) { }

	// RVA: 0x8D1FA94 Offset: 0x8D1FA94 VA: 0x8D1FA94
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight) { }

	// RVA: 0x8D1FB08 Offset: 0x8D1FB08 VA: 0x8D1FB08
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight) { }

	// RVA: 0x8D1FB80 Offset: 0x8D1FB80 VA: 0x8D1FB80
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight) { }

	[NativeMethod("SetLookAtWeight")]
	// RVA: 0x8D1F990 Offset: 0x8D1F990 VA: 0x8D1F990
	private void SetLookAtWeightInternal(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight) { }

	// RVA: 0x8D1FC04 Offset: 0x8D1FC04 VA: 0x8D1FC04
	public void SetBoneLocalRotation(HumanBodyBones humanBoneId, Quaternion rotation) { }

	[NativeMethod("SetBoneLocalRotation")]
	// RVA: 0x8D1FD0C Offset: 0x8D1FD0C VA: 0x8D1FD0C
	private void SetBoneLocalRotationInternal(int humanBoneId, Quaternion rotation) { }

	// RVA: 0x8D1FDE4 Offset: 0x8D1FDE4 VA: 0x8D1FDE4
	private ScriptableObject GetBehaviour(Type type) { }

	// RVA: -1 Offset: -1
	public T GetBehaviour<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x787A4F4 Offset: 0x787A4F4 VA: 0x787A4F4
	|-Animator.GetBehaviour<object>
	*/

	// RVA: -1 Offset: -1
	private static T[] ConvertStateMachineBehaviour<T>(ScriptableObject[] rawObjects) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x787A360 Offset: 0x787A360 VA: 0x787A360
	|-Animator.ConvertStateMachineBehaviour<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetBehaviours<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x787A680 Offset: 0x787A680 VA: 0x787A680
	|-Animator.GetBehaviours<object>
	*/

	[FreeFunction(Name = "AnimatorBindings::InternalGetBehaviours", HasExplicitThis = true)]
	// RVA: 0x8D1FE48 Offset: 0x8D1FE48 VA: 0x8D1FE48
	internal ScriptableObject[] InternalGetBehaviours(Type type) { }

	// RVA: 0x8D1FEAC Offset: 0x8D1FEAC VA: 0x8D1FEAC
	public StateMachineBehaviour[] GetBehaviours(int fullPathHash, int layerIndex) { }

	[FreeFunction(Name = "AnimatorBindings::InternalGetBehavioursByKey", HasExplicitThis = true)]
	// RVA: 0x8D1FF8C Offset: 0x8D1FF8C VA: 0x8D1FF8C
	internal ScriptableObject[] InternalGetBehavioursByKey(int fullPathHash, int layerIndex, Type type) { }

	// RVA: 0x8D2000C Offset: 0x8D2000C VA: 0x8D2000C
	public bool get_stabilizeFeet() { }

	// RVA: 0x8D2005C Offset: 0x8D2005C VA: 0x8D2005C
	public void set_stabilizeFeet(bool value) { }

	// RVA: 0x8D200C0 Offset: 0x8D200C0 VA: 0x8D200C0
	public int get_layerCount() { }

	// RVA: 0x8D20110 Offset: 0x8D20110 VA: 0x8D20110
	public string GetLayerName(int layerIndex) { }

	// RVA: 0x8D20174 Offset: 0x8D20174 VA: 0x8D20174
	public int GetLayerIndex(string layerName) { }

	// RVA: 0x8D201D8 Offset: 0x8D201D8 VA: 0x8D201D8
	public float GetLayerWeight(int layerIndex) { }

	// RVA: 0x8D2023C Offset: 0x8D2023C VA: 0x8D2023C
	public void SetLayerWeight(int layerIndex, float weight) { }

	// RVA: 0x8D202B4 Offset: 0x8D202B4 VA: 0x8D202B4
	private void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info) { }

	// RVA: 0x8D20334 Offset: 0x8D20334 VA: 0x8D20334
	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) { }

	// RVA: 0x8D203BC Offset: 0x8D203BC VA: 0x8D203BC
	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex) { }

	// RVA: 0x8D20444 Offset: 0x8D20444 VA: 0x8D20444
	private void GetAnimatorTransitionInfo(int layerIndex, out AnimatorTransitionInfo info) { }

	// RVA: 0x8D204B0 Offset: 0x8D204B0 VA: 0x8D204B0
	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex) { }

	// RVA: 0x8D20528 Offset: 0x8D20528 VA: 0x8D20528
	internal int GetAnimatorClipInfoCount(int layerIndex, bool current) { }

	// RVA: 0x8D20594 Offset: 0x8D20594 VA: 0x8D20594
	public int GetCurrentAnimatorClipInfoCount(int layerIndex) { }

	// RVA: 0x8D20600 Offset: 0x8D20600 VA: 0x8D20600
	public int GetNextAnimatorClipInfoCount(int layerIndex) { }

	[FreeFunction(Name = "AnimatorBindings::GetCurrentAnimatorClipInfo", HasExplicitThis = true)]
	// RVA: 0x8D2066C Offset: 0x8D2066C VA: 0x8D2066C
	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex) { }

	[FreeFunction(Name = "AnimatorBindings::GetNextAnimatorClipInfo", HasExplicitThis = true)]
	// RVA: 0x8D206D0 Offset: 0x8D206D0 VA: 0x8D206D0
	public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex) { }

	// RVA: 0x8D20734 Offset: 0x8D20734 VA: 0x8D20734
	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	[FreeFunction(Name = "AnimatorBindings::GetAnimatorClipInfoInternal", HasExplicitThis = true)]
	// RVA: 0x8D207F8 Offset: 0x8D207F8 VA: 0x8D207F8
	private void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, object clips) { }

	// RVA: 0x8D20878 Offset: 0x8D20878 VA: 0x8D20878
	public void GetCurrentAnimatorClipInfoEx(int layerIndex, List<AnimatorClipInfoEx> clips) { }

	[FreeFunction(Name = "AnimatorBindings::GetCurrentAnimatorClipInfoExInternal", HasExplicitThis = true)]
	// RVA: 0x8D20930 Offset: 0x8D20930 VA: 0x8D20930
	private void GetCurrentAnimatorClipInfoExInternal(int layerIndex, object clips) { }

	// RVA: 0x8D2099C Offset: 0x8D2099C VA: 0x8D2099C
	public void GetNextAnimatorClipInfoEx(int layerIndex, List<AnimatorClipInfoEx> clips) { }

	[FreeFunction(Name = "AnimatorBindings::GetNextAnimatorClipInfoExInternal", HasExplicitThis = true)]
	// RVA: 0x8D20A54 Offset: 0x8D20A54 VA: 0x8D20A54
	private void GetNextAnimatorClipInfoExInternal(int layerIndex, object clips) { }

	// RVA: 0x8D20AC0 Offset: 0x8D20AC0 VA: 0x8D20AC0
	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	// RVA: 0x8D20B84 Offset: 0x8D20B84 VA: 0x8D20B84
	public bool IsInTransition(int layerIndex) { }

	[FreeFunction(Name = "AnimatorBindings::GetParameters", HasExplicitThis = true)]
	// RVA: 0x8D20BE8 Offset: 0x8D20BE8 VA: 0x8D20BE8
	public AnimatorControllerParameter[] get_parameters() { }

	// RVA: 0x8D20C38 Offset: 0x8D20C38 VA: 0x8D20C38
	public int get_parameterCount() { }

	[FreeFunction(Name = "AnimatorBindings::GetParameterInternal", HasExplicitThis = true)]
	// RVA: 0x8D20C88 Offset: 0x8D20C88 VA: 0x8D20C88
	private AnimatorControllerParameter GetParameterInternal(int index) { }

	// RVA: 0x8D20CEC Offset: 0x8D20CEC VA: 0x8D20CEC
	public AnimatorControllerParameter GetParameter(int index) { }

	// RVA: 0x8D20DC8 Offset: 0x8D20DC8 VA: 0x8D20DC8
	public float get_feetPivotActive() { }

	// RVA: 0x8D20E18 Offset: 0x8D20E18 VA: 0x8D20E18
	public void set_feetPivotActive(float value) { }

	// RVA: 0x8D20E7C Offset: 0x8D20E7C VA: 0x8D20E7C
	public float get_pivotWeight() { }

	// RVA: 0x8D20ECC Offset: 0x8D20ECC VA: 0x8D20ECC
	public Vector3 get_pivotPosition() { }

	// RVA: 0x8D20F94 Offset: 0x8D20F94 VA: 0x8D20F94
	private void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, int targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch) { }

	// RVA: 0x8D210D0 Offset: 0x8D210D0 VA: 0x8D210D0
	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime) { }

	// RVA: 0x8D2116C Offset: 0x8D2116C VA: 0x8D2116C
	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime) { }

	// RVA: 0x8D21208 Offset: 0x8D21208 VA: 0x8D21208
	public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch) { }

	// RVA: 0x8D212A8 Offset: 0x8D212A8 VA: 0x8D212A8
	public void InterruptMatchTarget() { }

	// RVA: 0x8D21300 Offset: 0x8D21300 VA: 0x8D21300
	public void InterruptMatchTarget(bool completeMatch) { }

	[NativeMethod("IsMatchingTarget")]
	// RVA: 0x8D21364 Offset: 0x8D21364 VA: 0x8D21364
	public bool get_isMatchingTarget() { }

	// RVA: 0x8D213B4 Offset: 0x8D213B4 VA: 0x8D213B4
	public float get_speed() { }

	// RVA: 0x8D21404 Offset: 0x8D21404 VA: 0x8D21404
	public void set_speed(float value) { }

	[Obsolete("ForceStateNormalizedTime is deprecated. Please use Play or CrossFade instead.")]
	// RVA: 0x8D21468 Offset: 0x8D21468 VA: 0x8D21468
	public void ForceStateNormalizedTime(float normalizedTime) { }

	// RVA: 0x8D2155C Offset: 0x8D2155C VA: 0x8D2155C
	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration) { }

	// RVA: 0x8D216AC Offset: 0x8D216AC VA: 0x8D216AC
	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer) { }

	// RVA: 0x8D21764 Offset: 0x8D21764 VA: 0x8D21764
	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset) { }

	// RVA: 0x8D21820 Offset: 0x8D21820 VA: 0x8D21820
	public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime) { }

	// RVA: 0x8D218E8 Offset: 0x8D218E8 VA: 0x8D218E8
	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset) { }

	// RVA: 0x8D21978 Offset: 0x8D21978 VA: 0x8D21978
	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer) { }

	// RVA: 0x8D219EC Offset: 0x8D219EC VA: 0x8D219EC
	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration) { }

	[FreeFunction(Name = "AnimatorBindings::CrossFadeInFixedTime", HasExplicitThis = true)]
	// RVA: 0x8D21610 Offset: 0x8D21610 VA: 0x8D21610
	public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime) { }

	[FreeFunction(Name = "AnimatorBindings::WriteDefaultValues", HasExplicitThis = true)]
	// RVA: 0x8D21A5C Offset: 0x8D21A5C VA: 0x8D21A5C
	public void WriteDefaultValues() { }

	// RVA: 0x8D21AAC Offset: 0x8D21AAC VA: 0x8D21AAC
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset) { }

	// RVA: 0x8D21C30 Offset: 0x8D21C30 VA: 0x8D21C30
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer) { }

	// RVA: 0x8D21CEC Offset: 0x8D21CEC VA: 0x8D21CEC
	public void CrossFade(string stateName, float normalizedTransitionDuration) { }

	// RVA: 0x8D21B68 Offset: 0x8D21B68 VA: 0x8D21B68
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime) { }

	[FreeFunction(Name = "AnimatorBindings::CrossFade", HasExplicitThis = true)]
	// RVA: 0x8D21DA4 Offset: 0x8D21DA4 VA: 0x8D21DA4
	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime) { }

	// RVA: 0x8D21E40 Offset: 0x8D21E40 VA: 0x8D21E40
	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset) { }

	// RVA: 0x8D21ED0 Offset: 0x8D21ED0 VA: 0x8D21ED0
	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer) { }

	// RVA: 0x8D21F48 Offset: 0x8D21F48 VA: 0x8D21F48
	public void CrossFade(int stateHashName, float normalizedTransitionDuration) { }

	// RVA: 0x8D21FBC Offset: 0x8D21FBC VA: 0x8D21FBC
	public void PlayInFixedTime(string stateName, int layer) { }

	// RVA: 0x8D22114 Offset: 0x8D22114 VA: 0x8D22114
	public void PlayInFixedTime(string stateName) { }

	// RVA: 0x8D22064 Offset: 0x8D22064 VA: 0x8D22064
	public void PlayInFixedTime(string stateName, int layer, float fixedTime) { }

	[FreeFunction(Name = "AnimatorBindings::PlayInFixedTime", HasExplicitThis = true)]
	// RVA: 0x8D221B8 Offset: 0x8D221B8 VA: 0x8D221B8
	public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime) { }

	// RVA: 0x8D22238 Offset: 0x8D22238 VA: 0x8D22238
	public void PlayInFixedTime(int stateNameHash, int layer) { }

	// RVA: 0x8D222B4 Offset: 0x8D222B4 VA: 0x8D222B4
	public void PlayInFixedTime(int stateNameHash) { }

	// RVA: 0x8D22314 Offset: 0x8D22314 VA: 0x8D22314
	public void Play(string stateName, int layer) { }

	// RVA: 0x8D2246C Offset: 0x8D2246C VA: 0x8D2246C
	public void Play(string stateName) { }

	// RVA: 0x8D223BC Offset: 0x8D223BC VA: 0x8D223BC
	public void Play(string stateName, int layer, float normalizedTime) { }

	[FreeFunction(Name = "AnimatorBindings::Play", HasExplicitThis = true)]
	// RVA: 0x8D214DC Offset: 0x8D214DC VA: 0x8D214DC
	public void Play(int stateNameHash, int layer, float normalizedTime) { }

	// RVA: 0x8D22510 Offset: 0x8D22510 VA: 0x8D22510
	public void Play(int stateNameHash, int layer) { }

	// RVA: 0x8D2258C Offset: 0x8D2258C VA: 0x8D2258C
	public void Play(int stateNameHash) { }

	// RVA: 0x8D225EC Offset: 0x8D225EC VA: 0x8D225EC
	public void SetTarget(AvatarTarget targetIndex, float targetNormalizedTime) { }

	// RVA: 0x8D22664 Offset: 0x8D22664 VA: 0x8D22664
	public Vector3 get_targetPosition() { }

	// RVA: 0x8D2272C Offset: 0x8D2272C VA: 0x8D2272C
	public Quaternion get_targetRotation() { }

	[EditorBrowsable]
	[Obsolete(_arg1 = , , Ticks = , )]
	// RVA: 0x8D227F0 Offset: 0x8D227F0 VA: 0x8D227F0
	public bool IsControlled(Transform transform) { }

	// RVA: 0x8D227F8 Offset: 0x8D227F8 VA: 0x8D227F8
	internal bool IsBoneTransform(Transform transform) { }

	// RVA: 0x8D2285C Offset: 0x8D2285C VA: 0x8D2285C
	public Transform get_avatarRoot() { }

	// RVA: 0x8D228AC Offset: 0x8D228AC VA: 0x8D228AC
	public Transform GetBoneTransform(HumanBodyBones humanBoneId) { }

	[NativeMethod("GetBoneTransform")]
	// RVA: 0x8D22CC4 Offset: 0x8D22CC4 VA: 0x8D22CC4
	internal Transform GetBoneTransformInternal(int humanBoneId) { }

	// RVA: 0x8D22D28 Offset: 0x8D22D28 VA: 0x8D22D28
	public AnimatorCullingMode get_cullingMode() { }

	// RVA: 0x8D22D78 Offset: 0x8D22D78 VA: 0x8D22D78
	public void set_cullingMode(AnimatorCullingMode value) { }

	// RVA: 0x8D22DDC Offset: 0x8D22DDC VA: 0x8D22DDC
	public void StartPlayback() { }

	// RVA: 0x8D22E2C Offset: 0x8D22E2C VA: 0x8D22E2C
	public void StopPlayback() { }

	// RVA: 0x8D22E7C Offset: 0x8D22E7C VA: 0x8D22E7C
	public float get_playbackTime() { }

	// RVA: 0x8D22ECC Offset: 0x8D22ECC VA: 0x8D22ECC
	public void set_playbackTime(float value) { }

	// RVA: 0x8D22F30 Offset: 0x8D22F30 VA: 0x8D22F30
	public void StartRecording(int frameCount) { }

	// RVA: 0x8D22F94 Offset: 0x8D22F94 VA: 0x8D22F94
	public void StopRecording() { }

	// RVA: 0x8D22FE4 Offset: 0x8D22FE4 VA: 0x8D22FE4
	public float get_recorderStartTime() { }

	// RVA: 0x8D23084 Offset: 0x8D23084 VA: 0x8D23084
	public void set_recorderStartTime(float value) { }

	// RVA: 0x8D23034 Offset: 0x8D23034 VA: 0x8D23034
	private float GetRecorderStartTime() { }

	// RVA: 0x8D23088 Offset: 0x8D23088 VA: 0x8D23088
	public float get_recorderStopTime() { }

	// RVA: 0x8D23128 Offset: 0x8D23128 VA: 0x8D23128
	public void set_recorderStopTime(float value) { }

	// RVA: 0x8D230D8 Offset: 0x8D230D8 VA: 0x8D230D8
	private float GetRecorderStopTime() { }

	// RVA: 0x8D2312C Offset: 0x8D2312C VA: 0x8D2312C
	public AnimatorRecorderMode get_recorderMode() { }

	// RVA: 0x8D2317C Offset: 0x8D2317C VA: 0x8D2317C
	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	// RVA: 0x8D231CC Offset: 0x8D231CC VA: 0x8D231CC
	public void set_runtimeAnimatorController(RuntimeAnimatorController value) { }

	[NativeMethod("HasBoundPlayables")]
	// RVA: 0x8D23230 Offset: 0x8D23230 VA: 0x8D23230
	public bool get_hasBoundPlayables() { }

	// RVA: 0x8D23280 Offset: 0x8D23280 VA: 0x8D23280
	internal void ClearInternalControllerPlayable() { }

	// RVA: 0x8D232D0 Offset: 0x8D232D0 VA: 0x8D232D0
	public bool HasState(int layerIndex, int stateID) { }

	[NativeMethod(Name = "ScriptingStringToCRC32", IsThreadSafe = true)]
	// RVA: 0x8D1C558 Offset: 0x8D1C558 VA: 0x8D1C558
	public static int StringToHash(string name) { }

	// RVA: 0x8D22BD4 Offset: 0x8D22BD4 VA: 0x8D22BD4
	public Avatar get_avatar() { }

	// RVA: 0x8D2333C Offset: 0x8D2333C VA: 0x8D2333C
	public void set_avatar(Avatar value) { }

	// RVA: 0x8D233A0 Offset: 0x8D233A0 VA: 0x8D233A0
	internal string GetStats() { }

	// RVA: 0x8D233F0 Offset: 0x8D233F0 VA: 0x8D233F0
	public PlayableGraph get_playableGraph() { }

	[FreeFunction(Name = "AnimatorBindings::GetCurrentGraph", HasExplicitThis = true)]
	// RVA: 0x8D2344C Offset: 0x8D2344C VA: 0x8D2344C
	private void GetCurrentGraph(ref PlayableGraph graph) { }

	// RVA: 0x8D1E534 Offset: 0x8D1E534 VA: 0x8D1E534
	private void CheckIfInIKPass() { }

	// RVA: 0x8D23500 Offset: 0x8D23500 VA: 0x8D23500
	private bool IsInIKPass() { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatString", HasExplicitThis = true)]
	// RVA: 0x8D1CB4C Offset: 0x8D1CB4C VA: 0x8D1CB4C
	private void SetFloatString(string name, float value) { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatID", HasExplicitThis = true)]
	// RVA: 0x8D1CD64 Offset: 0x8D1CD64 VA: 0x8D1CD64
	private void SetFloatID(int id, float value) { }

	[FreeFunction(Name = "AnimatorBindings::GetFloatString", HasExplicitThis = true)]
	// RVA: 0x8D1C9A8 Offset: 0x8D1C9A8 VA: 0x8D1C9A8
	private float GetFloatString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::GetFloatID", HasExplicitThis = true)]
	// RVA: 0x8D1CA70 Offset: 0x8D1CA70 VA: 0x8D1CA70
	private float GetFloatID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::SetBoolString", HasExplicitThis = true)]
	// RVA: 0x8D1D100 Offset: 0x8D1D100 VA: 0x8D1D100
	private void SetBoolString(string name, bool value) { }

	[FreeFunction(Name = "AnimatorBindings::SetBoolID", HasExplicitThis = true)]
	// RVA: 0x8D1D1D8 Offset: 0x8D1D1D8 VA: 0x8D1D1D8
	private void SetBoolID(int id, bool value) { }

	[FreeFunction(Name = "AnimatorBindings::GetBoolString", HasExplicitThis = true)]
	// RVA: 0x8D1CF68 Offset: 0x8D1CF68 VA: 0x8D1CF68
	private bool GetBoolString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::GetBoolID", HasExplicitThis = true)]
	// RVA: 0x8D1D030 Offset: 0x8D1D030 VA: 0x8D1D030
	private bool GetBoolID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::SetIntegerString", HasExplicitThis = true)]
	// RVA: 0x8D1D440 Offset: 0x8D1D440 VA: 0x8D1D440
	private void SetIntegerString(string name, int value) { }

	[FreeFunction(Name = "AnimatorBindings::SetIntegerID", HasExplicitThis = true)]
	// RVA: 0x8D1D518 Offset: 0x8D1D518 VA: 0x8D1D518
	private void SetIntegerID(int id, int value) { }

	[FreeFunction(Name = "AnimatorBindings::GetIntegerString", HasExplicitThis = true)]
	// RVA: 0x8D1D2A8 Offset: 0x8D1D2A8 VA: 0x8D1D2A8
	private int GetIntegerString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::GetIntegerID", HasExplicitThis = true)]
	// RVA: 0x8D1D370 Offset: 0x8D1D370 VA: 0x8D1D370
	private int GetIntegerID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::SetTriggerString", HasExplicitThis = true)]
	// RVA: 0x8D1D5E8 Offset: 0x8D1D5E8 VA: 0x8D1D5E8
	private void SetTriggerString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::SetTriggerID", HasExplicitThis = true)]
	// RVA: 0x8D1D6B0 Offset: 0x8D1D6B0 VA: 0x8D1D6B0
	private void SetTriggerID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerString", HasExplicitThis = true)]
	// RVA: 0x8D1D778 Offset: 0x8D1D778 VA: 0x8D1D778
	private void ResetTriggerString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerID", HasExplicitThis = true)]
	// RVA: 0x8D1D840 Offset: 0x8D1D840 VA: 0x8D1D840
	private void ResetTriggerID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::IsParameterControlledByCurveString", HasExplicitThis = true)]
	// RVA: 0x8D1D908 Offset: 0x8D1D908 VA: 0x8D1D908
	private bool IsParameterControlledByCurveString(string name) { }

	[FreeFunction(Name = "AnimatorBindings::IsParameterControlledByCurveID", HasExplicitThis = true)]
	// RVA: 0x8D1D9D0 Offset: 0x8D1D9D0 VA: 0x8D1D9D0
	private bool IsParameterControlledByCurveID(int id) { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatStringDamp", HasExplicitThis = true)]
	// RVA: 0x8D1CC58 Offset: 0x8D1CC58 VA: 0x8D1CC58
	private void SetFloatStringDamp(string name, float value, float dampTime, float deltaTime) { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatIDDamp", HasExplicitThis = true)]
	// RVA: 0x8D1CE70 Offset: 0x8D1CE70 VA: 0x8D1CE70
	private void SetFloatIDDamp(int id, float value, float dampTime, float deltaTime) { }

	// RVA: 0x8D23550 Offset: 0x8D23550 VA: 0x8D23550
	public bool get_layersAffectMassCenter() { }

	// RVA: 0x8D235A0 Offset: 0x8D235A0 VA: 0x8D235A0
	public void set_layersAffectMassCenter(bool value) { }

	// RVA: 0x8D23604 Offset: 0x8D23604 VA: 0x8D23604
	public float get_leftFeetBottomHeight() { }

	// RVA: 0x8D23654 Offset: 0x8D23654 VA: 0x8D23654
	public float get_rightFeetBottomHeight() { }

	[NativeMethod("SupportsOnAnimatorMove")]
	// RVA: 0x8D236A4 Offset: 0x8D236A4 VA: 0x8D236A4
	internal bool get_supportsOnAnimatorMove() { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D236F4 Offset: 0x8D236F4 VA: 0x8D236F4
	internal void OnUpdateModeChanged() { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D23744 Offset: 0x8D23744 VA: 0x8D23744
	internal void OnCullingModeChanged() { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D23794 Offset: 0x8D23794 VA: 0x8D23794
	internal void WriteDefaultPose() { }

	[NativeMethod("UpdateWithDelta")]
	// RVA: 0x8D237E4 Offset: 0x8D237E4 VA: 0x8D237E4
	public void Update(float deltaTime) { }

	[NativeMethod("UpdateWithDeltaAsync")]
	// RVA: 0x8D23848 Offset: 0x8D23848 VA: 0x8D23848
	public void UpdateAsync(float deltaTime) { }

	// RVA: 0x8D238AC Offset: 0x8D238AC VA: 0x8D238AC
	public void Rebind() { }

	// RVA: 0x8D23904 Offset: 0x8D23904 VA: 0x8D23904
	private void Rebind(bool writeDefaultValues) { }

	// RVA: 0x8D23968 Offset: 0x8D23968 VA: 0x8D23968
	public void ApplyBuiltinRootMotion() { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D239B8 Offset: 0x8D239B8 VA: 0x8D239B8
	internal void EvaluateController() { }

	// RVA: 0x8D23A10 Offset: 0x8D23A10 VA: 0x8D23A10
	private void EvaluateController(float deltaTime) { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D23A74 Offset: 0x8D23A74 VA: 0x8D23A74
	internal string GetCurrentStateName(int layerIndex) { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D23B4C Offset: 0x8D23B4C VA: 0x8D23B4C
	internal string GetNextStateName(int layerIndex) { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D23AE0 Offset: 0x8D23AE0 VA: 0x8D23AE0
	private string GetAnimatorStateName(int layerIndex, bool current) { }

	// RVA: 0x8D23BB8 Offset: 0x8D23BB8 VA: 0x8D23BB8
	internal string ResolveHash(int hash) { }

	// RVA: 0x8D234B0 Offset: 0x8D234B0 VA: 0x8D234B0
	public bool get_logWarnings() { }

	// RVA: 0x8D23C1C Offset: 0x8D23C1C VA: 0x8D23C1C
	public void set_logWarnings(bool value) { }

	// RVA: 0x8D23C80 Offset: 0x8D23C80 VA: 0x8D23C80
	public bool get_fireEvents() { }

	// RVA: 0x8D23CD0 Offset: 0x8D23CD0 VA: 0x8D23CD0
	public void set_fireEvents(bool value) { }

	// RVA: 0x8D23D34 Offset: 0x8D23D34 VA: 0x8D23D34
	public bool get_keepAnimatorControllerStateOnDisable() { }

	// RVA: 0x8D23DD4 Offset: 0x8D23DD4 VA: 0x8D23DD4
	public void set_keepAnimatorControllerStateOnDisable(bool value) { }

	// RVA: 0x8D23D84 Offset: 0x8D23D84 VA: 0x8D23D84
	public bool get_keepAnimatorStateOnDisable() { }

	// RVA: 0x8D23E38 Offset: 0x8D23E38 VA: 0x8D23E38
	public void set_keepAnimatorStateOnDisable(bool value) { }

	// RVA: 0x8D23E9C Offset: 0x8D23E9C VA: 0x8D23E9C
	public bool get_writeDefaultValuesOnDisable() { }

	// RVA: 0x8D23EEC Offset: 0x8D23EEC VA: 0x8D23EEC
	public void set_writeDefaultValuesOnDisable(bool value) { }

	[Obsolete("GetVector is deprecated.")]
	// RVA: 0x8D23F50 Offset: 0x8D23F50 VA: 0x8D23F50
	public Vector3 GetVector(string name) { }

	[Obsolete("GetVector is deprecated.")]
	// RVA: 0x8D23FA0 Offset: 0x8D23FA0 VA: 0x8D23FA0
	public Vector3 GetVector(int id) { }

	[Obsolete("SetVector is deprecated.")]
	// RVA: 0x8D23FF0 Offset: 0x8D23FF0 VA: 0x8D23FF0
	public void SetVector(string name, Vector3 value) { }

	[Obsolete("SetVector is deprecated.")]
	// RVA: 0x8D23FF4 Offset: 0x8D23FF4 VA: 0x8D23FF4
	public void SetVector(int id, Vector3 value) { }

	[Obsolete("GetQuaternion is deprecated.")]
	// RVA: 0x8D23FF8 Offset: 0x8D23FF8 VA: 0x8D23FF8
	public Quaternion GetQuaternion(string name) { }

	[Obsolete("GetQuaternion is deprecated.")]
	// RVA: 0x8D24048 Offset: 0x8D24048 VA: 0x8D24048
	public Quaternion GetQuaternion(int id) { }

	[Obsolete("SetQuaternion is deprecated.")]
	// RVA: 0x8D24098 Offset: 0x8D24098 VA: 0x8D24098
	public void SetQuaternion(string name, Quaternion value) { }

	[Obsolete("SetQuaternion is deprecated.")]
	// RVA: 0x8D2409C Offset: 0x8D2409C VA: 0x8D2409C
	public void SetQuaternion(int id, Quaternion value) { }

	// RVA: 0x8D240A0 Offset: 0x8D240A0 VA: 0x8D240A0
	public void .ctor() { }

	// RVA: 0x8D1DA98 Offset: 0x8D1DA98 VA: 0x8D1DA98
	private void get_deltaPosition_Injected(out Vector3 ret) { }

	// RVA: 0x8D1DB5C Offset: 0x8D1DB5C VA: 0x8D1DB5C
	private void get_deltaRotation_Injected(out Quaternion ret) { }

	// RVA: 0x8D1DC24 Offset: 0x8D1DC24 VA: 0x8D1DC24
	private void get_velocity_Injected(out Vector3 ret) { }

	// RVA: 0x8D1DCEC Offset: 0x8D1DCEC VA: 0x8D1DCEC
	private void get_angularVelocity_Injected(out Vector3 ret) { }

	// RVA: 0x8D1DDB4 Offset: 0x8D1DDB4 VA: 0x8D1DDB4
	private void get_rootPosition_Injected(out Vector3 ret) { }

	// RVA: 0x8D1DE8C Offset: 0x8D1DE8C VA: 0x8D1DE8C
	private void set_rootPosition_Injected(ref Vector3 value) { }

	// RVA: 0x8D1DF50 Offset: 0x8D1DF50 VA: 0x8D1DF50
	private void get_rootRotation_Injected(out Quaternion ret) { }

	// RVA: 0x8D1E028 Offset: 0x8D1E028 VA: 0x8D1E028
	private void set_rootRotation_Injected(ref Quaternion value) { }

	// RVA: 0x8D1E780 Offset: 0x8D1E780 VA: 0x8D1E780
	private void get_bodyPositionInternal_Injected(out Vector3 ret) { }

	// RVA: 0x8D1E7E4 Offset: 0x8D1E7E4 VA: 0x8D1E7E4
	private void set_bodyPositionInternal_Injected(ref Vector3 value) { }

	// RVA: 0x8D1E9F8 Offset: 0x8D1E9F8 VA: 0x8D1E9F8
	private void get_bodyRotationInternal_Injected(out Quaternion ret) { }

	// RVA: 0x8D1EA5C Offset: 0x8D1EA5C VA: 0x8D1EA5C
	private void set_bodyRotationInternal_Injected(ref Quaternion value) { }

	// RVA: 0x8D1EBA8 Offset: 0x8D1EBA8 VA: 0x8D1EBA8
	private void GetGoalPosition_Injected(AvatarIKGoal goal, out Vector3 ret) { }

	// RVA: 0x8D1ED08 Offset: 0x8D1ED08 VA: 0x8D1ED08
	private void SetGoalPosition_Injected(AvatarIKGoal goal, ref Vector3 goalPosition) { }

	// RVA: 0x8D1EE54 Offset: 0x8D1EE54 VA: 0x8D1EE54
	private void GetGoalRotation_Injected(AvatarIKGoal goal, out Quaternion ret) { }

	// RVA: 0x8D1EFB8 Offset: 0x8D1EFB8 VA: 0x8D1EFB8
	private void SetGoalRotation_Injected(AvatarIKGoal goal, ref Quaternion goalRotation) { }

	// RVA: 0x8D1F464 Offset: 0x8D1F464 VA: 0x8D1F464
	private void GetHintPosition_Injected(AvatarIKHint hint, out Vector3 ret) { }

	// RVA: 0x8D1F5C4 Offset: 0x8D1F5C4 VA: 0x8D1F5C4
	private void SetHintPosition_Injected(AvatarIKHint hint, ref Vector3 hintPosition) { }

	// RVA: 0x8D1F8C8 Offset: 0x8D1F8C8 VA: 0x8D1F8C8
	private void SetLookAtPositionInternal_Injected(ref Vector3 lookAtPosition) { }

	// RVA: 0x8D1FD78 Offset: 0x8D1FD78 VA: 0x8D1FD78
	private void SetBoneLocalRotationInternal_Injected(int humanBoneId, ref Quaternion rotation) { }

	// RVA: 0x8D20F30 Offset: 0x8D20F30 VA: 0x8D20F30
	private void get_pivotPosition_Injected(out Vector3 ret) { }

	// RVA: 0x8D21034 Offset: 0x8D21034 VA: 0x8D21034
	private void MatchTarget_Injected(ref Vector3 matchPosition, ref Quaternion matchRotation, int targetBodyPart, ref MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch) { }

	// RVA: 0x8D226C8 Offset: 0x8D226C8 VA: 0x8D226C8
	private void get_targetPosition_Injected(out Vector3 ret) { }

	// RVA: 0x8D2278C Offset: 0x8D2278C VA: 0x8D2278C
	private void get_targetRotation_Injected(out Quaternion ret) { }
}
