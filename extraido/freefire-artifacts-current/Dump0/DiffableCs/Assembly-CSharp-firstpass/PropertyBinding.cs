// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Property Binding")]
public class PropertyBinding : MonoBehaviour // TypeDefIndex: 41631
{

	// Fields
	public PropertyReference source; // 0x20
	public PropertyReference target; // 0x28
	public PropertyBinding.Direction direction; // 0x30
	public PropertyBinding.UpdateCondition update; // 0x34
	public bool editMode; // 0x38
	private object mLastValue; // 0x40

	// Methods

	// RVA: 0x14C3EB0 Offset: 0x14C3EB0 VA: 0x14C3EB0
	private void Start() { }

	// RVA: 0x14C41B4 Offset: 0x14C41B4 VA: 0x14C41B4
	private void Update() { }

	// RVA: 0x14C41C8 Offset: 0x14C41C8 VA: 0x14C41C8
	private void LateUpdate() { }

	// RVA: 0x14C41DC Offset: 0x14C41DC VA: 0x14C41DC
	private void FixedUpdate() { }

	// RVA: 0x14C41F0 Offset: 0x14C41F0 VA: 0x14C41F0
	private void OnValidate() { }

	[ContextMenu("Update Now")]
	// RVA: 0x14C3EF0 Offset: 0x14C3EF0 VA: 0x14C3EF0
	public void UpdateTarget() { }

	// RVA: 0x14C4B60 Offset: 0x14C4B60 VA: 0x14C4B60
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum UpdateCondition // TypeDefIndex: 41629
{

	// Fields
	public int value__; // 0x0
	public const PropertyBinding.UpdateCondition OnStart = 0;
	public const PropertyBinding.UpdateCondition OnUpdate = 1;
	public const PropertyBinding.UpdateCondition OnLateUpdate = 2;
	public const PropertyBinding.UpdateCondition OnFixedUpdate = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Direction // TypeDefIndex: 41630
{

	// Fields
	public int value__; // 0x0
	public const PropertyBinding.Direction SourceUpdatesTarget = 0;
	public const PropertyBinding.Direction TargetUpdatesSource = 1;
	public const PropertyBinding.Direction BiDirectional = 2;
}
