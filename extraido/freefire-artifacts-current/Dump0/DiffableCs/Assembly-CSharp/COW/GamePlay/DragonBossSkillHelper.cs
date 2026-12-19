// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class DragonBossSkillHelper : MonoBehaviour // TypeDefIndex: 36829
{

	// Fields
	public DragonBossHeadEffect LeftHeadTypeEffect; // 0x20
	public DragonBossHeadEffect RightHeadTypeEffect; // 0x28
	public GameObject LeftHeadRoot; // 0x30
	public GameObject RightHeadRoot; // 0x38
	public GameObject CombineHeadRoot; // 0x40
	public GameObject WeaknessRoot; // 0x48
	public GameObject LifeRoot; // 0x50
	public Transform LeftHeadSkillTrans; // 0x58
	public Transform RightHeadSkillTrans; // 0x60
	[Header("GS Check Damage Pos")]
	public Vector3 LeftHeadPos; // 0x68
	public Vector3 RightHeadPos; // 0x74
	public Vector3 CombineHeadPos; // 0x80
	public Vector3 WeaknessPos; // 0x8C
	public Vector3 LeftClawPos; // 0x98
	public Vector3 RightClawPos; // 0xA4
	public List<DragonSkillInfo> SkillInfoLst; // 0xB0
	public List<GameObject> LifeCountEffects; // 0xB8

	// Methods

	// RVA: 0x69D4CBC Offset: 0x69D4CBC VA: 0x69D4CBC
	public void InitHead(bool NILNIHFDDMK, int DEOFLGPHNNJ, EGAEEJMOMBK AIMMMNOMGBN = 0, EGAEEJMOMBK MPCJOOOCIAI = 0) { }

	// RVA: 0x69D4DF4 Offset: 0x69D4DF4 VA: 0x69D4DF4
	public void SetHeadType(int CAOIMIBDCPF, EGAEEJMOMBK NHCBLHKCIPO) { }

	// RVA: 0x69D4EA0 Offset: 0x69D4EA0 VA: 0x69D4EA0
	public void ShowLifeOrWeaknessView(bool MDLPGJMGOPD, bool AMMGIJNAKHJ) { }

	// RVA: 0x69D4F2C Offset: 0x69D4F2C VA: 0x69D4F2C
	public void UpdateLifeCntEffect(int NDOPGOJFADM) { }

	// RVA: 0x69D5014 Offset: 0x69D5014 VA: 0x69D5014
	public void OnSkillPhaseEnter(HNKALMBMGOK OFJEOKKKENL, HFNHHJILEMM EEMKBMKGCBG) { }

	// RVA: 0x69D5130 Offset: 0x69D5130 VA: 0x69D5130
	public void OnSkillPhaseExit(HNKALMBMGOK OFJEOKKKENL, HFNHHJILEMM EEMKBMKGCBG) { }

	// RVA: 0x69D524C Offset: 0x69D524C VA: 0x69D524C
	public DragonSkillInfo GetSkillInfo(HFNHHJILEMM NFGODEOKJDM, DBBOAEAJOCA CAOIMIBDCPF) { }

	// RVA: 0x69D5458 Offset: 0x69D5458 VA: 0x69D5458
	public void .ctor() { }
}
