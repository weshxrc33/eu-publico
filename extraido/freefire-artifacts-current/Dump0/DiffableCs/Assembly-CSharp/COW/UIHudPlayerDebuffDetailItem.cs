// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudPlayerDebuffDetailItem : MonoBehaviour // TypeDefIndex: 21787
{

	// Fields
	[Tooltip("0:skill 1:debuff 2:buff 3:gunBuff 4:leftGunBuff")]
	public Color[] Colors; // 0x20
	public UISprite Icon; // 0x28
	public UILabel Name; // 0x30
	public UILabel Desc; // 0x38
	public Vector3 DescDownPos; // 0x40
	public Vector3 DescUpPoc; // 0x4C
	private ulong m_Id; // 0x58
	private PIPCPNCPOKF m_DisplayBuffHUDData; // 0x60

	// Methods

	// RVA: 0x37B5AC8 Offset: 0x37B5AC8 VA: 0x37B5AC8
	public void SetSpeicalBuffData(BuffShowTipsData data, int colorIndex) { }

	[IDTag(0)]
	// RVA: 0x37B5C30 Offset: 0x37B5C30 VA: 0x37B5C30
	public void SetChildBuffData(ResourceID res, string desc, int colorIndex) { }

	// RVA: 0x37B5DF4 Offset: 0x37B5DF4 VA: 0x37B5DF4
	public void SetData(ulong skillID, int colorIndex, OCCCKFDGNDJ debuffType = 1) { }

	// RVA: 0x37B5F10 Offset: 0x37B5F10 VA: 0x37B5F10
	private void SetSkill(ulong id) { }

	// RVA: 0x37B63C4 Offset: 0x37B63C4 VA: 0x37B63C4
	private void SetDebuff(ulong deBuffID, OCCCKFDGNDJ deBuffType) { }

	// RVA: 0x37B6A14 Offset: 0x37B6A14 VA: 0x37B6A14
	private void SetBuff(ulong buffHUDUID) { }

	[IDTag(1)]
	// RVA: 0x37B6C68 Offset: 0x37B6C68 VA: 0x37B6C68
	internal void SetChildBuffData(PIPCPNCPOKF data, int colorIndex) { }

	// RVA: 0x37B6B80 Offset: 0x37B6B80 VA: 0x37B6B80
	internal void RefreshBuffDescription() { }

	// RVA: 0x37B6D0C Offset: 0x37B6D0C VA: 0x37B6D0C
	public int GetContentHeight() { }

	// RVA: 0x37B6DB0 Offset: 0x37B6DB0 VA: 0x37B6DB0
	public void .ctor() { }
}
