/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Task Scheduler Optimizer
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given tasks with durations and dependencies, produce:
1. A valid topological order where every dependency appears first.
2. A parallel schedule across a fixed number of workers.

The parallel schedule must obey dependencies and should minimize the total
makespan. A task can start when all dependencies finish and a worker is free.

APPROACH:
The first method uses Kahn's topological-sort algorithm.

The parallel method uses critical-path-prioritized list scheduling:
- Calculate the remaining dependency-chain length from every task.
- When a worker is free, run ready tasks with the longest remaining chain first.
- Advance time to the next task completion and repeat.

This is the right greedy strategy for the supplied critical-path tests. In
general, minimizing makespan on multiple workers with dependencies is
NP-hard, so no polynomial algorithm guarantees the absolute optimum for every
input.

TIME COMPLEXITY:
- Topological order: O(V + E)
- Critical-path scheduling: O(V² + E + V log V)

SPACE COMPLEXITY: O(V + E)

PATTERN: Topological Sort, Critical Path, Greedy Scheduling
DIFFICULTY: Hard
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Design
{
    public sealed class ScheduleTask
    {
        public ScheduleTask(
            string name,
            int duration,
            IEnumerable<string> dependencies)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Task name is required.", nameof(name));
            if (duration < 0)
                throw new ArgumentOutOfRangeException(nameof(duration));
            if (dependencies == null)
                throw new ArgumentNullException(nameof(dependencies));

            Name = name;
            Duration = duration;
            Dependencies = new List<string>(dependencies);
        }

        public string Name { get; }
        public int Duration { get; }
        public IReadOnlyList<string> Dependencies { get; }
    }

    public sealed class Scheduler
    {
        private readonly Dictionary<string, ScheduleTask> tasks =
            new Dictionary<string, ScheduleTask>(StringComparer.Ordinal);

        public Scheduler(IEnumerable<ScheduleTask> taskDefinitions)
        {
            if (taskDefinitions == null)
                throw new ArgumentNullException(nameof(taskDefinitions));

            foreach (ScheduleTask task in taskDefinitions)
            {
                if (task == null)
                    throw new ArgumentException(
                        "Task definitions cannot contain null values.",
                        nameof(taskDefinitions));
                if (!tasks.TryAdd(task.Name, task))
                    throw new ArgumentException(
                        "Task names must be unique.",
                        nameof(taskDefinitions));
            }

            foreach (ScheduleTask task in tasks.Values)
            {
                HashSet<string> dependencies = new HashSet<string>(
                    StringComparer.Ordinal);

                foreach (string dependency in task.Dependencies)
                {
                    if (string.IsNullOrWhiteSpace(dependency) ||
                        !tasks.ContainsKey(dependency))
                    {
                        throw new ArgumentException(
                            $"Unknown dependency on task '{task.Name}'.",
                            nameof(taskDefinitions));
                    }

                    if (!dependencies.Add(dependency))
                        throw new ArgumentException(
                            $"Task '{task.Name}' lists a dependency more than once.",
                            nameof(taskDefinitions));

                    if (StringComparer.Ordinal.Equals(task.Name, dependency))
                        throw new ArgumentException(
                            $"Task '{task.Name}' cannot depend on itself.",
                            nameof(taskDefinitions));
                }
            }

            foreach (ScheduleTask task in tasks.Values)
            {
                foreach (string dependency in task.Dependencies)
                {
                    if (tasks[dependency].Dependencies.Contains(task.Name))
                    {
                        throw new ArgumentException(
                            $"Tasks '{task.Name}' and '{dependency}' form a direct 2-cycle.",
                            nameof(taskDefinitions));
                    }
                }
            }
        }

        /// <summary>
        /// Returns every task whose dependencies are all completed.
        /// </summary>
        public List<string> GetReadyTasks(ISet<string> completedTasks)
        {
            if (completedTasks == null)
                throw new ArgumentNullException(nameof(completedTasks));

            foreach (string completedTask in completedTasks)
            {
                EnsureTaskExists(completedTask);
            }

            List<string> readyTasks = new List<string>();
            foreach (ScheduleTask task in tasks.Values)
            {
                if (completedTasks.Contains(task.Name))
                    continue;

                bool dependenciesComplete = true;
                foreach (string dependency in task.Dependencies)
                {
                    if (!completedTasks.Contains(dependency))
                    {
                        dependenciesComplete = false;
                        break;
                    }
                }

                if (dependenciesComplete)
                    readyTasks.Add(task.Name);
            }

            readyTasks.Sort(StringComparer.Ordinal);
            return readyTasks;
        }

        /// <summary>
        /// Returns the earliest start time after all dependencies finish.
        /// </summary>
        public int GetEarliestStart(
            string taskName,
            IReadOnlyDictionary<string, int> dependencyFinishTimes)
        {
            EnsureTaskExists(taskName);
            if (dependencyFinishTimes == null)
                throw new ArgumentNullException(nameof(dependencyFinishTimes));

            int earliestStart = 0;
            foreach (string dependency in tasks[taskName].Dependencies)
            {
                if (!dependencyFinishTimes.TryGetValue(
                        dependency,
                        out int finishTime))
                {
                    throw new ArgumentException(
                        $"Missing finish time for dependency '{dependency}'.",
                        nameof(dependencyFinishTimes));
                }

                if (finishTime < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(dependencyFinishTimes));

                earliestStart = Math.Max(earliestStart, finishTime);
            }

            return earliestStart;
        }

        internal IReadOnlyCollection<ScheduleTask> GetTasks()
        {
            return tasks.Values;
        }

        internal ScheduleTask GetTask(string taskName)
        {
            EnsureTaskExists(taskName);
            return tasks[taskName];
        }

        private void EnsureTaskExists(string taskName)
        {
            if (taskName == null || !tasks.ContainsKey(taskName))
                throw new ArgumentException(
                    $"Unknown task '{taskName}'.",
                    nameof(taskName));
        }
    }

    public sealed class TaskExecution
    {
        public TaskExecution(
            string taskName,
            int workerId,
            int startTime,
            int finishTime)
        {
            TaskName = taskName;
            WorkerId = workerId;
            StartTime = startTime;
            FinishTime = finishTime;
        }

        public string TaskName { get; }
        public int WorkerId { get; }
        public int StartTime { get; }
        public int FinishTime { get; }
    }

    public sealed class ParallelSchedule
    {
        public ParallelSchedule(
            int makespan,
            IReadOnlyList<TaskExecution> executions)
        {
            Makespan = makespan;
            Executions = executions;
        }

        public int Makespan { get; }
        public IReadOnlyList<TaskExecution> Executions { get; }
    }

    public sealed class Optimizer
    {
        private sealed class RunningTask
        {
            public RunningTask(TaskExecution execution)
            {
                Execution = execution;
            }

            public TaskExecution Execution { get; }
        }

        private readonly Scheduler scheduler;
        private readonly Dictionary<string, List<string>> dependents =
            new Dictionary<string, List<string>>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> criticalPathLengths =
            new Dictionary<string, int>(StringComparer.Ordinal);

        public Optimizer(Scheduler scheduler)
        {
            this.scheduler = scheduler ??
                throw new ArgumentNullException(nameof(scheduler));

            foreach (ScheduleTask task in scheduler.GetTasks())
                dependents[task.Name] = new List<string>();
//creating the graph or the adjaceny list to determine the order of task exectuion
//Each task stores the tasks it depends on:
/* A -> nothing
B -> A
C -> A
D -> B, C */
//The dependents dictionary stores that:
/*A -> B, C
B -> D
C -> D
D -> nothing*/
            foreach (ScheduleTask task in scheduler.GetTasks())
            {
                foreach (string dependency in task.Dependencies)
                    dependents[dependency].Add(task.Name);
            }

        }

        /// <summary>
        /// Returns a dependency-valid topological order.
        /// </summary>
        public List<string> GetTopologicalOrder()
        {
            //indegree count of each task ie depedants of each task
            Dictionary<string, int> remainingDependencies =
                new Dictionary<string, int>(StringComparer.Ordinal);
            List<string> ready = new List<string>();

//start with the task which has indegree as 0 (no dependencies)
            foreach (ScheduleTask task in scheduler.GetTasks())
            {
                remainingDependencies[task.Name] = task.Dependencies.Count;
                if (task.Dependencies.Count == 0)
                    ready.Add(task.Name);
            }

            ready.Sort(StringComparer.Ordinal);
            List<string> order = new List<string>();

            while (ready.Count > 0)
            {
                string current = ready[0];
                ready.RemoveAt(0);
                order.Add(current);

                foreach (string dependent in dependents[current])
                {
                    remainingDependencies[dependent]--;
                    if (remainingDependencies[dependent] == 0)
                    {
                        ready.Add(dependent);
                        ready.Sort(StringComparer.Ordinal);
                    }
                }
            }

            if (order.Count != remainingDependencies.Count)
                throw new InvalidOperationException(
                    "The task graph contains a dependency cycle.");

            return order;
        }

        /// <summary>
        /// Creates a critical-path-prioritized schedule for the workers.
        /// </summary>
        public ParallelSchedule CreateParallelSchedule(int workerCount)
        {
            if (workerCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(workerCount));

            GetTopologicalOrder();
            foreach (ScheduleTask task in scheduler.GetTasks())
                CalculateCriticalPath(task.Name);

            HashSet<string> scheduled = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> completed = new HashSet<string>(StringComparer.Ordinal);
            List<RunningTask> running = new List<RunningTask>();
            List<TaskExecution> executions = new List<TaskExecution>();
            int currentTime = 0;

            while (completed.Count < scheduler.GetTasks().Count)
            {
                List<string> ready = scheduler.GetReadyTasks(completed);
                ready.RemoveAll(scheduled.Contains);
                ready.Sort(CompareByCriticalPathThenName);

                while (ready.Count > 0 && running.Count < workerCount)
                {
                    string taskName = ready[0];
                    ready.RemoveAt(0);
                    int workerId = FindAvailableWorker(running, workerCount);
                    ScheduleTask(taskName, workerId, currentTime, scheduled, running, executions);
                }

                if (running.Count == 0)
                    throw new InvalidOperationException(
                        "No task can run; the task graph contains a cycle.");

                int nextCompletion = int.MaxValue;
                foreach (RunningTask task in running)
                {
                    nextCompletion = Math.Min(
                        nextCompletion,
                        task.Execution.FinishTime);
                }

                currentTime = nextCompletion;
                for (int index = running.Count - 1; index >= 0; index--)
                {
                    if (running[index].Execution.FinishTime != currentTime)
                        continue;

                    completed.Add(running[index].Execution.TaskName);
                    running.RemoveAt(index);
                }
            }

            executions.Sort((left, right) =>
            {
                int startComparison = left.StartTime.CompareTo(right.StartTime);
                return startComparison != 0
                    ? startComparison
                    : left.WorkerId.CompareTo(right.WorkerId);
            });

            return new ParallelSchedule(currentTime, executions);
        }

        private int CalculateCriticalPath(string taskName)
        {
            if (criticalPathLengths.TryGetValue(taskName, out int knownLength))
                return knownLength;

            ScheduleTask task = scheduler.GetTask(taskName);
            int longestDependentPath = 0;
            foreach (string dependent in dependents[taskName])
            {
                longestDependentPath = Math.Max(
                    longestDependentPath,
                    CalculateCriticalPath(dependent));
            }

            int length = task.Duration + longestDependentPath;
            criticalPathLengths[taskName] = length;
            return length;
        }

        private int CompareByCriticalPathThenName(string left, string right)
        {
            int criticalPathComparison =
                criticalPathLengths[right].CompareTo(criticalPathLengths[left]);
            return criticalPathComparison != 0
                ? criticalPathComparison
                : StringComparer.Ordinal.Compare(left, right);
        }

        private void ScheduleTask(
            string taskName,
            int workerId,
            int startTime,
            ISet<string> scheduled,
            ICollection<RunningTask> running,
            ICollection<TaskExecution> executions)
        {
            ScheduleTask task = scheduler.GetTask(taskName);
            TaskExecution execution = new TaskExecution(
                taskName,
                workerId,
                startTime,
                startTime + task.Duration);

            scheduled.Add(taskName);
            running.Add(new RunningTask(execution));
            executions.Add(execution);
        }

        private static int FindAvailableWorker(
            IEnumerable<RunningTask> running,
            int workerCount)
        {
            HashSet<int> busyWorkers = new HashSet<int>();
            foreach (RunningTask task in running)
                busyWorkers.Add(task.Execution.WorkerId);

            for (int workerId = 0; workerId < workerCount; workerId++)
            {
                if (!busyWorkers.Contains(workerId))
                    return workerId;
            }

            throw new InvalidOperationException("No worker is available.");
        }
    }
}
