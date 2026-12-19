// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelVaultTrigger : LevelUGCCustomizeTrigger, OMGMDMOGEMB // TypeDefIndex: 32772
{

	// Fields
	public ClimbingTrigger climbingTrigger; // 0x150
	public Transform climbTarget; // 0x158
	public Transform climbArrow; // 0x160
	public float defualtScale; // 0x168
	public float climbHeightOffset; // 0x16C

	// Properties
	public float Length { get; set; }
	public float Height { get; set; }

	// Methods

	// RVA: 0x5713164 Offset: 0x5713164 VA: 0x5713164
	private void Start() { }

	// RVA: 0x571389C Offset: 0x571389C VA: 0x571389C
	public float get_Length() { }

	// RVA: 0x571397C Offset: 0x571397C VA: 0x571397C
	public void set_Length(float value) { }

	// RVA: 0x5713A70 Offset: 0x5713A70 VA: 0x5713A70
	public float get_Height() { }

	// RVA: 0x5713B64 Offset: 0x5713B64 VA: 0x5713B64
	public void set_Height(float value) { }

	// RVA: 0x5713C6C Offset: 0x5713C6C VA: 0x5713C6C
	public void SetLayer(bool isEditMode) { }

	// RVA: 0x5713D88 Offset: 0x5713D88 VA: 0x5713D88 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x57131CC Offset: 0x57131CC VA: 0x57131CC
	public void RefreshTarget() { }

	// RVA: 0x5713514 Offset: 0x5713514 VA: 0x5713514
	public void RefreshArrow() { }

	// RVA: 0x5713E08 Offset: 0x5713E08 VA: 0x5713E08 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5713E90 Offset: 0x5713E90 VA: 0x5713E90 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5713FC8 Offset: 0x5713FC8 VA: 0x5713FC8
	public void .ctor() { }

	// RVA: 0x5713FE4 Offset: 0x5713FE4 VA: 0x5713FE4
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5713FE8 Offset: 0x5713FE8 VA: 0x5713FE8
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5714070 Offset: 0x5714070 VA: 0x5714070
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
