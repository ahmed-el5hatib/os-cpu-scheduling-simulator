using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // The list of algorithms the application offers in the drop-down menu.
    //
    // v1 has FOUR algorithms. To make another version of the app (a different group's four),
    // just change this list. Nothing else in the project needs to change.
    //
    // The two algorithms not included in v1 (to be added later as new Scheduler classes):
    //   - SRTF (Shortest Remaining Time First, preemptive SJF)
    //   - Priority Scheduling (Preemptive)
    public static class AlgorithmCatalog
    {
        public static List<Scheduler> GetAlgorithms()
        {
            List<Scheduler> list = new List<Scheduler>();
            list.Add(new Fcfs());
            list.Add(new Sjf());
            list.Add(new RoundRobin());
            list.Add(new PriorityNonPreemptive());
            return list;
        }
    }
}
