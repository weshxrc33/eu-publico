// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDStandAnimState : StateMachineBehaviour // TypeDefIndex: 16872
{

	// Fields
	public UIHDStandAnimState.EHDStandAnimEvent animEvent; // 0x18

	// Methods

	// RVA: 0x1F7A0DC Offset: 0x1F7A0DC VA: 0x1F7A0DC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x1F7A168 Offset: 0x1F7A168 VA: 0x1F7A168 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x1F7A37C Offset: 0x1F7A37C VA: 0x1F7A37C
	public void .ctor() { }

	// RVA: 0x1F7A384 Offset: 0x1F7A384 VA: 0x1F7A384
	public void <>iFixBaseProxy_OnStateEnter(Animator P0, AnimatorStateInfo P1, int P2) { }

	// RVA: 0x1F7A3B8 Offset: 0x1F7A3B8 VA: 0x1F7A3B8
	public void <>iFixBaseProxy_OnStateExit(Animator P0, AnimatorStateInfo P1, int P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHDStandAnimEvent // TypeDefIndex: 16871
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandAnimState.EHDStandAnimEvent GunDoorMove = 0;
	public const UIHDStandAnimState.EHDStandAnimEvent GunDoorOpend = 1;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveToGunDoor = 2;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveFromGunDoor = 3;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveToCarPlat = 4;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveFromCarPlat = 5;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveToIcePlat = 6;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveFromIcePlat = 7;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveToSkyboardPlat = 8;
	public const UIHDStandAnimState.EHDStandAnimEvent MoveFromSkyboardPlat = 9;
}
