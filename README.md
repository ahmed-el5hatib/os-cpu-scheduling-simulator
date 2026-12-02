# CPU Scheduling Algorithms Simulator

A small Windows desktop application (C#, WinForms) that simulates CPU scheduling algorithms.
You choose an algorithm, enter the processes, and the program shows the **Gantt chart**, the
**Completion / Turnaround / Waiting time** of every process, the **averages**, and the **CPU utilization**.

Built for the Operating Systems course project. The code is written to be **simple and easy to read**:
plain C#, one small class per algorithm, comments on every step.

## Algorithms in this version (v1)

| Algorithm | Notes |
|---|---|
| FCFS | First Come First Served |
| SJF (Non-Preemptive) | Shortest burst time first, ties go to the earlier arrival |
| Round Robin | The user enters the **Time Quantum** |
| Priority (Non-Preemptive) | **Smaller number = higher priority** (1 is the highest). Ties go to the earlier arrival |

SRTF and Priority (Preemptive) are not included in this version. See "Adding an algorithm" below.

## Download and run (no installation)

1. Go to the **Releases** page of this repository.
2. Download `CpuSchedulerSimulator.exe` and double click it (Windows 10/11, 64-bit).
   It already contains everything it needs, you do not have to install .NET.

> Windows SmartScreen may warn about an unknown publisher because the file is not code-signed.
> Click "More info" then "Run anyway".

## How to use

1. **Select** the algorithm from the drop-down list.
2. **Enter the processes** in the table: PID, Arrival Time (AT), Burst Time (BT) and Priority
   (the Priority column appears only for Priority scheduling). For Round Robin also enter the **Time Quantum**.
   Use *Add Process*, *Remove Selected* or *Load Example*.
3. Press **Run Simulation**. You get the Gantt chart, CT / TAT / WT for each process,
   the average TAT and WT, and the CPU utilization.

## Formulas

- Turnaround Time (TAT) = Completion Time (CT) - Arrival Time (AT)
- Waiting Time (WT) = TAT - Burst Time (BT)
- Average TAT / WT = sum / number of processes
- CPU Utilization = busy time / total time x 100, where total time runs from the first arrival to the last completion.
  Gaps where no process has arrived yet appear as gray **Idle** blocks in the Gantt chart.

## Project structure

```
src/Core/   The scheduling logic. No user interface code here.
  Process.cs                  One process (input + results)
  ScheduleResult.cs           Gantt slices, averages, CPU utilization
  Scheduler.cs                Base class of every algorithm
  NonPreemptiveScheduler.cs   The shared loop of FCFS, SJF and Priority
  Fcfs.cs  Sjf.cs  PriorityNonPreemptive.cs  RoundRobin.cs
  AlgorithmCatalog.cs         The list of algorithms shown in the app
src/App/    The WinForms window
  MainForm.cs                 Controls and events
  GanttPanel.cs               Draws the Gantt chart
tests/      Unit tests (xUnit) with hand-calculated examples
```

Start reading from `Fcfs.cs`, then `NonPreemptiveScheduler.cs`, then `RoundRobin.cs`.

## Adding an algorithm (SRTF, Priority Preemptive, ...)

1. Create a new class that inherits from `Scheduler` in `src/Core` (copy `RoundRobin.cs` as a starting point).
2. Fill in `Name`, `NeedsPriority`, `NeedsQuantum` and `Run()`.
3. Add one line `list.Add(new YourAlgorithm());` in `AlgorithmCatalog.cs`.

The window picks it up automatically.

## Making a version with a different set of four algorithms

Only `AlgorithmCatalog.cs` decides which algorithms appear in the program.
Edit the list there (keep exactly four), rebuild, and you have another version.
The scheduling code is shared, so a bug fix is made once.

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and Windows.

```
dotnet run --project src/App                 # run the app
dotnet test                                  # run the unit tests
dotnet publish src/App -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -o publish
```
