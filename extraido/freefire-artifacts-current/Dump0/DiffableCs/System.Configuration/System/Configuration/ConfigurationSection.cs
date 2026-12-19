// Dll : System.Configuration.dll
// Namespace: System.Configuration
public abstract class ConfigurationSection : ConfigurationElement // TypeDefIndex: 44559
{

	// Methods

	// RVA: 0x8C6801C Offset: 0x8C6801C VA: 0x8C6801C Slot: 8
	protected internal virtual void DeserializeSection(XmlReader reader) { }

	// RVA: 0x8C68058 Offset: 0x8C68058 VA: 0x8C68058 Slot: 5
	protected internal override bool IsModified() { }

	// RVA: 0x8C68094 Offset: 0x8C68094 VA: 0x8C68094 Slot: 7
	protected internal override void ResetModified() { }

	// RVA: 0x8C680D0 Offset: 0x8C680D0 VA: 0x8C680D0 Slot: 9
	protected internal virtual string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode) { }
}
