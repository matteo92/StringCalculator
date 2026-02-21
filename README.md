# String Calculator Kata - Retro Console Edition

Questo progetto implementa il String Calculator Kata in .NET 9, seguendo i principi Clean Architecture e SOLID.

## 🕹️ Caratteristiche

- **Stile Retro Gaming Anni '80**: Interfaccia TUI (Text User Interface) con `Spectre.Console`.
- **Doppia Console**:
  - **Console Logica (Server)**: Mostra il ragionamento logico step-by-step e i test passati.
  - **Console Input (Client)**: Permette l'inserimento interattivo dei dati.
- **Dockerizzata**: Utilizza Docker Compose per orchestrare le due finestre.

## 🚀 Come Eseguire (Windows)

Il modo più semplice per vedere le due console in azione è usare lo script PowerShell incluso:

1.  Apri PowerShell nella cartella del progetto.
2.  Esegui lo script:
    ```powershell
    .\Start-Consoles.ps1
    ```
    (Se necessario, sblocca lo script con `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope Process`)

Questo aprirà automaticamente due nuove finestre:
1.  **LOGIC CONSOLE**: Attendi che visualizzi "System Ready".
2.  **INPUT CONSOLE**: Qui puoi inserire i dati.

### Esempi di Input

Nella console di Input, puoi digitare:

- `1,2,3` -> Somma 6
- `1
2,3` -> Somma 6 (Usa `
` per indicare a capo)
- `//[***]//1***2***3` -> Somma 6 (Delimitatori custom)
- `//[*][%]//1*2%3` -> Somma 6 (Delimitatori multipli)

## 🧪 Zero-Allocation Performance Testing

Il progetto include un test di carico specifico per validare la scalabilità del **Logic Core 3000**.

### Payload per Stress Test (`payload_10kb.txt`)

Situato in `tests\StringCalculator.Tests\payload_10kb.txt`, questo file contiene **11.5 KB** di dati (350 ripetizioni del pattern `//[delim1][delimsdfsdfiuguafs2]//`).

- **Perché serve**: Per input superiori a **2000 caratteri**, il `StringCalculator` attiva automaticamente il **Zero-Allocation Span Path**.
- **Cosa dimostra**: L'uso di `ReadOnlyMemory<char>` e `Span<char>` permette di processare stringhe massicce senza caricare eccessivamente la memoria dell'heap (.NET Garbage Collection).
- **Come usarlo**: Può essere caricato in un test di benchmarking o passato direttamente alla console di input per osservare l'attivazione della modalità `[TURBO]` nei log.

## 🏗️ Architettura

- **Core (Domain)**: Contiene la logica pura (`StringCalculator.cs`) e il Logger del Ragionamento (`ReasoningLogger.cs`).
- **Application**: Orchestration (`CalculatorService.cs`).
- **ConsoleApp**: Gestisce sia la modalità Server (API + Visualizzazione Log) che Client (Input).
- **Tests**: Suite di test xUnit completa.

## 🧪 Eseguire i Test

Per eseguire i test unitari inclusi:

```bash
dotnet test
```
