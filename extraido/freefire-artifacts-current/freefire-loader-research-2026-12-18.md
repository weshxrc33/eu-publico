# Evidências verificadas sobre o loader

- https://github.com/Lixense/ff-ace-anticheat-analysis
  - O README descreve um painel que grava no diretório de dados do Free Fire:
    - `localconfig.json` com `{"testCodePatch":true,"resetGuest":true}`;
    - `Assembly-CSharp-patch.bytes` como hotfix HybridCLR/IFix.
  - O texto afirma que `localconfig.json` com `testCodePatch: true` é uma flag de teste Garena e que o jogo carrega `Assembly-CSharp-patch.bytes` depois disso.
  - Também alerta que isso é detectável/arriscado e não é uma solução segura.

- https://github.com/Tencent/InjectFix/blob/master/Doc/quick_start_en.md
  - InjectFix gera um arquivo `.patch.bytes` e o runtime só o aplica quando `PatchManager.Load(...)` é chamado.
  - A documentação enfatiza que o patch depende de classes pré-processadas e configuração no build original.

- https://github.com/YangJiiii/3105
  - 3105 é um gerenciador de patches de dados/app, com regras para substituição de arquivos, mas não altera automaticamente o binário nativo do app.

Conclusão operacional: `localConfig.json` não deve ser removido sem prova. O valor público usado pela referência é `testCodePatch: true` junto com `resetGuest: true`, e o caminho precisa ser o diretório de dados real do app. A source atual apaga `localConfig.json` depois do menu (`MzRemoveLocalConfig`), mas o problema observado ocorre antes do IFix. A próxima correção deve testar a regra com o JSON completo da referência e confirmar o caminho real do container, sem afirmar que o payload cru é UnityFS.
