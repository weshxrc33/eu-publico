// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCPlotEdit : UIBaseModel, IUGCModule, IUGCEditor<ANOEMAOLMFH> // TypeDefIndex: 27393
{

	// Fields
	public const uint PropID_DialoguesInPlotChanged = 1;
	public const uint PropID_CurSelectPlotChanged = 2;
	public const uint PropID_CurSelectDialogueChanged = 4;
	public const uint PropID_DialogueDisplayDirty = 8;
	public const uint PropID_OptionsInDialogueChanged = 16;
	public const uint PropID_RuntimeDataDirty = 32;
	public const uint PropID_CurSelectOptionChanged = 64;
	public const uint PropID_RequestToEditOption = 128;
	public const uint PropID_OptionDisplayDirty = 256;
	public const uint PropID_CurSelectActorChanged = 512;
	public const uint PropID_CustomActorsChanged = 1024;
	public const uint PropID_PlotsChanged = 2048;
	public const uint PropID_PlotDisplayDirty = 4096;
	public const uint PropID_RequestToEditPlot = 8192;
	public const uint PropID_RequestToEditDialogue = 16384;
	public ILHOPNPLIHN PlotDatas; // 0x20
	private ANOEMAOLMFH m_CurSelectPlot; // 0x28
	public int PlotsLimit; // 0x30
	public int PlotNameLimit; // 0x34
	private OPOPPDBALIF m_CurSelectDialogue; // 0x38
	private GLAEBKCBONP m_CurSelectOption; // 0x40
	public int OptionsLimit; // 0x48
	public static string DefaultActorIcon; // 0x0
	private PFBDBEJNDOL m_CurSelectActor; // 0x50
	public int ActorNameLimit; // 0x58
	public UIModelUGCPlotEdit.PlotRuntimeData RuntimeData; // 0x60
	private UGCLogicEntity m_LocalPlayerEntity; // 0x68

	// Properties
	public ANOEMAOLMFH CurSelectPlot { get; set; }
	public OPOPPDBALIF CurSelectDialogue { get; set; }
	public GLAEBKCBONP CurSelectOption { get; set; }
	public PFBDBEJNDOL CurSelectActor { get; set; }
	public UGCLogicEntity LocalPlayerEntity { get; }

	// Methods

	// RVA: 0x4DA9894 Offset: 0x4DA9894 VA: 0x4DA9894 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DA98F4 Offset: 0x4DA98F4 VA: 0x4DA98F4 Slot: 4
	public override void Init() { }

	// RVA: 0x4DA9A78 Offset: 0x4DA9A78 VA: 0x4DA9A78
	public void LoadPlotDatas() { }

	// RVA: 0x4DAA04C Offset: 0x4DAA04C VA: 0x4DAA04C
	public void SaveData() { }

	// RVA: 0x4DAA788 Offset: 0x4DAA788 VA: 0x4DAA788 Slot: 17
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCResPlotItemData>.LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x4DAA814 Offset: 0x4DAA814 VA: 0x4DAA814 Slot: 18
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCResPlotItemData>.UnloadProject() { }

	// RVA: 0x4DAAC64 Offset: 0x4DAAC64 VA: 0x4DAAC64 Slot: 19
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCResPlotItemData>.Export(out byte[] projectDataBytes, out ANOEMAOLMFH runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x4DAAD08 Offset: 0x4DAAD08 VA: 0x4DAAD08 Slot: 20
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCResPlotItemData>.CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x4DAAD70 Offset: 0x4DAAD70 VA: 0x4DAAD70
	public ANOEMAOLMFH get_CurSelectPlot() { }

	// RVA: 0x4DAAB78 Offset: 0x4DAAB78 VA: 0x4DAAB78
	public void set_CurSelectPlot(ANOEMAOLMFH value) { }

	// RVA: 0x4DAADD0 Offset: 0x4DAADD0 VA: 0x4DAADD0
	public ANOEMAOLMFH GetPlotDataByIndex(int index) { }

	// RVA: 0x4DAAEB0 Offset: 0x4DAAEB0 VA: 0x4DAAEB0
	public ANOEMAOLMFH GetPlotDataById(string id) { }

	// RVA: 0x4DAAFD0 Offset: 0x4DAAFD0 VA: 0x4DAAFD0
	public ANOEMAOLMFH CreateNewPlot() { }

	// RVA: 0x4DAB6B0 Offset: 0x4DAB6B0 VA: 0x4DAB6B0
	public ANOEMAOLMFH CopyPlot(ANOEMAOLMFH plot) { }

	// RVA: 0x4DABAD0 Offset: 0x4DABAD0 VA: 0x4DABAD0
	public void RemovePlot(ANOEMAOLMFH plot) { }

	// RVA: 0x4DAB240 Offset: 0x4DAB240 VA: 0x4DAB240
	private string GetNewPlotName() { }

	// RVA: 0x4DAB908 Offset: 0x4DAB908 VA: 0x4DAB908
	private string GetNewCopyPlotName(string originName) { }

	// RVA: 0x4DABCF0 Offset: 0x4DABCF0 VA: 0x4DABCF0
	public OPOPPDBALIF get_CurSelectDialogue() { }

	// RVA: 0x4DAA9A0 Offset: 0x4DAA9A0 VA: 0x4DAA9A0
	public void set_CurSelectDialogue(OPOPPDBALIF value) { }

	// RVA: 0x4DABD50 Offset: 0x4DABD50 VA: 0x4DABD50
	public void ChangeDialogueIndex(ANOEMAOLMFH plotRoot, int originIndex, int targetIndex) { }

	// RVA: 0x4DAB498 Offset: 0x4DAB498 VA: 0x4DAB498
	public OPOPPDBALIF CreateNewDialogue(ANOEMAOLMFH plotBelongs) { }

	// RVA: 0x4DABF24 Offset: 0x4DABF24 VA: 0x4DABF24
	public void RemoveDialogue(ANOEMAOLMFH plotBelongs, OPOPPDBALIF dialogue) { }

	// RVA: 0x4DAC08C Offset: 0x4DAC08C VA: 0x4DAC08C
	public GLAEBKCBONP get_CurSelectOption() { }

	// RVA: 0x4DAAA8C Offset: 0x4DAAA8C VA: 0x4DAAA8C
	public void set_CurSelectOption(GLAEBKCBONP value) { }

	// RVA: 0x4DAC0EC Offset: 0x4DAC0EC VA: 0x4DAC0EC
	public GLAEBKCBONP AddDialogueOption(OPOPPDBALIF dialogue, ANOEMAOLMFH plotBelongs) { }

	// RVA: 0x4DAC63C Offset: 0x4DAC63C VA: 0x4DAC63C
	public void ChangeOptionIndex(OPOPPDBALIF dialogueRoot, int originIndex, int targetIndex) { }

	// RVA: 0x4DAC870 Offset: 0x4DAC870 VA: 0x4DAC870
	public void RequestToEditOption() { }

	// RVA: 0x4DAC91C Offset: 0x4DAC91C VA: 0x4DAC91C
	public void RemoveOption(OPOPPDBALIF dialogueRoot, GLAEBKCBONP option) { }

	// RVA: 0x4DACB2C Offset: 0x4DACB2C VA: 0x4DACB2C
	public PFBDBEJNDOL get_CurSelectActor() { }

	// RVA: 0x4DAA8B4 Offset: 0x4DAA8B4 VA: 0x4DAA8B4
	public void set_CurSelectActor(PFBDBEJNDOL value) { }

	// RVA: 0x4DACB8C Offset: 0x4DACB8C VA: 0x4DACB8C
	public PFBDBEJNDOL GetActorDataByIndex(int index) { }

	// RVA: 0x4DACC6C Offset: 0x4DACC6C VA: 0x4DACC6C
	public PFBDBEJNDOL GetActorDataById(string id) { }

	// RVA: 0x4DACD8C Offset: 0x4DACD8C VA: 0x4DACD8C
	public PFBDBEJNDOL CreateNewActor() { }

	// RVA: 0x4DAD1D0 Offset: 0x4DAD1D0 VA: 0x4DAD1D0
	public void RemoveActor(PFBDBEJNDOL actor) { }

	// RVA: 0x4DAD584 Offset: 0x4DAD584 VA: 0x4DAD584
	public void SetActorIcon(UISprite iconSprite, OPOPPDBALIF dialogue) { }

	// RVA: 0x4DAD7B8 Offset: 0x4DAD7B8 VA: 0x4DAD7B8
	public string GetActorName(OPOPPDBALIF dialogue) { }

	// RVA: 0x4DACF78 Offset: 0x4DACF78 VA: 0x4DACF78
	private string GetNewActorName() { }

	// RVA: 0x4DAD948 Offset: 0x4DAD948 VA: 0x4DAD948
	public UGCLogicEntity get_LocalPlayerEntity() { }

	// RVA: 0x4DADA64 Offset: 0x4DADA64 VA: 0x4DADA64 Slot: 14
	private void COW.GamePlay.UGCRuntime.IUGCModule.Init(object[] args) { }

	// RVA: 0x4DADAC8 Offset: 0x4DADAC8 VA: 0x4DADAC8 Slot: 15
	private void COW.GamePlay.UGCRuntime.IUGCModule.LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x4DADB2C Offset: 0x4DADB2C VA: 0x4DADB2C Slot: 16
	private void COW.GamePlay.UGCRuntime.IUGCModule.Destroy() { }

	// RVA: 0x4DADB88 Offset: 0x4DADB88 VA: 0x4DADB88
	public void PlayPlotStart(string plotId) { }

	// RVA: 0x4DAE050 Offset: 0x4DAE050 VA: 0x4DAE050
	public void PlayPlotContinue() { }

	// RVA: 0x4DAE16C Offset: 0x4DAE16C VA: 0x4DAE16C
	public void PlayPlotEnd() { }

	// RVA: 0x4DAE3DC Offset: 0x4DAE3DC VA: 0x4DAE3DC
	public void PlayPlotTurnToPlot(string plotId) { }

	// RVA: 0x4DAE658 Offset: 0x4DAE658 VA: 0x4DAE658
	public void PlayPlotTurnToDialogue(int dialogueIndex) { }

	// RVA: 0x4DAE778 Offset: 0x4DAE778 VA: 0x4DAE778
	public void .ctor() { }

	// RVA: 0x4DAE814 Offset: 0x4DAE814 VA: 0x4DAE814
	private static void .cctor() { }

	// RVA: 0x4DAE880 Offset: 0x4DAE880 VA: 0x4DAE880
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlotRuntimeData // TypeDefIndex: 27392
{

	// Fields
	public bool IsPlaying; // 0x10
	public string CurPlotId; // 0x18
	public int CurDialogueIndex; // 0x20
	public int PlayPlotCount; // 0x24
	public int PlayDialogueCount; // 0x28

	// Methods

	// RVA: 0x4DADEE8 Offset: 0x4DADEE8 VA: 0x4DADEE8
	public UGCPlotItem GetPlotDataById(string id) { }

	// RVA: 0x4DAE890 Offset: 0x4DAE890 VA: 0x4DAE890
	public UGCPlotActor GetActorDataById(string id) { }

	// RVA: 0x4DAE80C Offset: 0x4DAE80C VA: 0x4DAE80C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 27390
{

	// Fields
	public UGCPlotItem res; // 0x10

	// Methods

	// RVA: 0x4DAE888 Offset: 0x4DAE888 VA: 0x4DAE888
	public void .ctor() { }

	// RVA: 0x4DAEA00 Offset: 0x4DAEA00 VA: 0x4DAEA00
	internal void <GetPlotDataById>b__0(bool success, UGCPlotItem data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 27391
{

	// Fields
	public UGCPlotActor res; // 0x10

	// Methods

	// RVA: 0x4DAE9F8 Offset: 0x4DAE9F8 VA: 0x4DAE9F8
	public void .ctor() { }

	// RVA: 0x4DAEA14 Offset: 0x4DAEA14 VA: 0x4DAEA14
	internal void <GetActorDataById>b__0(bool success, UGCPlotActor data) { }
}
