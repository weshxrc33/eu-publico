# Fontes externas da análise

- Projeto 3105 no GitHub: https://github.com/YangJiiii/3105
- Guia de patches: https://github.com/YangJiiii/3105/blob/main/docs/PATCH_GUIDE.md
- Codec do pacote: https://github.com/YangJiiii/3105/blob/main/ThreeOneOSFive/helpers/PatchPackageCodec.swift
- Links fornecidos pelo usuário:
  - https://www.mediafire.com/file/wa46zq8fxv92ynk/Info.plist/file
  - https://www.mediafire.com/file/v5dtevus8vygl5e/FreeFire/file
  - https://www.mediafire.com/file/7e9uh1m95ad2soi/global-metadata.dat/file
  - https://www.mediafire.com/file/quaidckqi69ad45/UnityFramework.zip/file

Os downloads iniciais via MediaFire retornaram HTML. As páginas contêm URLs diretas temporárias em hosts download*.mediafire.com; extrair essas URLs antes de analisar os arquivos.

## Ferramentas alternativas encontradas em 2026-12-17

- Il2CppInspectorRedux: https://github.com/LukeFZ/Il2CppInspectorRedux — continuação do Il2CppInspector com suporte a versões novas de metadata.
- Il2CppExtractor: https://github.com/kweatherman/Il2CppExtractor — fork do Il2CppInspector com suporte declarado a metadata v16–v31.
- il2cpp-dumper-rs: https://github.com/rodroidmods/il2cpp-dumper-rs — dumper cross-platform em Rust.
- Il2CppDumper oficial: https://github.com/Perfare/Il2CppDumper — reconheceu metadata v31, mas encontrou erros no UnityFramework atual.
- Il2CppInspector original: https://github.com/djkaty/Il2CppInspector — versão usada não suporta metadata v31.

O patch oficial fornecido pelo usuário foi baixado de:
https://www.mediafire.com/file/fy6pn459zustpcl/Assembly-CSharp-patch-OFICIAL-1.135.3.bytes/file
Ele começa com UnityFS e é um AssetBundle criptografado, ao contrário do payload IFix cru gerado anteriormente.
