# Sonic 1 Native — Etapa 1 (base Android)

Este pacote inicia um projeto .NET MAUI para Android e inclui uma primeira rotina de leitura da arte bruta do Sonic em formato Mega Drive 4bpp.

## O que esta etapa faz
- Cria o esqueleto de um app Android `net10.0-android`.
- Inclui os arquivos-fonte de referência e os dados binários selecionados de Sonic 1.
- Decodifica os tiles 8x8 (32 bytes por tile) de `Sonic.unc`.
- Mostra uma tela de diagnóstico do atlas para verificar a leitura dos pixels.

## O que ainda NÃO faz
- Ainda não monta o sprite completo do Sonic: isso exige interpretar `SonicMappings.asm` e a organização/tile index do atlas.
- Ainda não carrega o layout completo de Green Hill, não tem física, colisões, inimigos, áudio ou gameplay.
- O atlas usa uma paleta temporária de diagnóstico; a próxima etapa deve interpretar `SonicPalette.bin` e os mappings para montar os frames corretos.

## Build
Requer .NET 10 SDK com workload MAUI Android instalado e Android SDK/JDK compatíveis.

```bash
dotnet workload install maui-android
dotnet restore
dotnet build -f net10.0-android -c Release
```

## Dados de referência incluídos
`Resources/Raw/` contém arte, paleta, mappings/animações em assembly e dados selecionados de Green Hill Zone.

Consulte `SOURCES-DISCLAIMER.md`: a disassembly declara uso apenas informativo/educacional e proíbe uso comercial. Verifique direitos e permissões antes de distribuir/publicar o projeto ou os dados originais.
