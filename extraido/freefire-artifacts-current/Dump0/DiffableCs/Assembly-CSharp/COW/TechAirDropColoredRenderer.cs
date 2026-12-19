// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TechAirDropColoredRenderer : MonoBehaviour // TypeDefIndex: 32103
{

	// Fields
	[Tooltip("需要染色的 Renderer。不填且未开切特效时，遍历全部子 Renderer。")]
	public Renderer[] Renderers; // 0x20
	[Tooltip("勾选后按 OccupyBefore/OccupyDuring 切特效，不再改材质颜色。FFWS 占领边勾选。")]
	public bool SwitchVfxInsteadOfColor; // 0x28
	[Tooltip("占领前节点（无人在圈 / HasPlayerIn=false）。仅 SwitchVfxInsteadOfColor 勾选时生效。")]
	public GameObject OccupyBefore; // 0x30
	[Tooltip("占领中节点（有人在圈 / HasPlayerIn=true）。仅 SwitchVfxInsteadOfColor 勾选时生效。")]
	public GameObject OccupyDuring; // 0x38
	[Tooltip("占领前颜色，对应 LevelAirDropInteract.ActivatedStateColorArray。数组下标与 Renderers 下标对齐，超出则用第 0 项。长度为 0 或不填则走现网 ActivatedStateColorArray。SwitchVfxInsteadOfColor 勾选时忽略。")]
	[Header("颜色覆盖（不填则用 LevelAirDropInteract 现网色）")]
	public Color[] ActivatedColors; // 0x40
	[Tooltip("占领中颜色，对应 LevelAirDropInteract.CapturedStateColorArray。数组下标与 Renderers 下标对齐，超出则用第 0 项。长度为 0 或不填则走现网 CapturedStateColorArray。SwitchVfxInsteadOfColor 勾选时忽略。")]
	public Color[] CapturedColors; // 0x48

	// Methods

	// RVA: 0x551D480 Offset: 0x551D480 VA: 0x551D480
	public void .ctor() { }
}
