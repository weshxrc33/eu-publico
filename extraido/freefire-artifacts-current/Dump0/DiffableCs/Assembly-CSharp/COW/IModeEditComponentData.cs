// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IModeEditComponentData // TypeDefIndex: 25164
{

	// Properties
	public abstract GeneralComponentData GeneralData { get; set; }

	// Methods

	//  Slot: 0
	public abstract GeneralComponentData get_GeneralData();

	//  Slot: 1
	public abstract void set_GeneralData(GeneralComponentData value);

	//  Slot: 2
	public abstract bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData);
}
