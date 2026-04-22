using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    public static class ThreadingDemo
    {
        // ── Part 1: Race condition ────────────────────────────────
        private static int _tradeCount = 0;

        public static void ShowRaceCondition()
        {
            _tradeCount = 0;

            var t1 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    _tradeCount++; // NOT atomic — read, increment, write = 3 steps
            });

            var t2 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    _tradeCount++; // t1 and t2 stepping on each other
            });

            t1.Start();
            t2.Start();
            t1.Join(); // wait for t1 to finish
            t2.Join(); // wait for t2 to finish

            // should be 200,000 — but it won't be
            Console.WriteLine($"[Race condition] Expected: 200,000 | Actual: {_tradeCount}");
        }

        // ── Part 2: Fix with lock ─────────────────────────────────
        private static int _lockedCount = 0;
        private static readonly object _lock = new();

        public static void ShowLockFix()
        {
            _lockedCount = 0;

            var t1 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    lock (_lock) { _lockedCount++; } // only one thread at a time
            });

            var t2 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    lock (_lock) { _lockedCount++; }
            });

            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();

            Console.WriteLine($"[Lock fix]       Expected: 200,000 | Actual: {_lockedCount}");
        }

        // ── Part 3: Fix with Interlocked — faster than lock ───────
        private static int _atomicCount = 0;

        public static void ShowInterlockedFix()
        {
            _atomicCount = 0;

            var t1 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    Interlocked.Increment(ref _atomicCount); // single atomic CPU instruction
            });

            var t2 = new Thread(() =>
            {
                for (int i = 0; i < 100_000; i++)
                    Interlocked.Increment(ref _atomicCount);
            });

            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();

            Console.WriteLine($"[Interlocked]    Expected: 200,000 | Actual: {_atomicCount}");
        }

        // ── Part 4: Thread properties ─────────────────────────────
        public static void ShowThreadProperties()
        {
            var thread = new Thread(() =>
            {
                Console.WriteLine($"  Worker thread ID:         {Thread.CurrentThread.ManagedThreadId}");
                Console.WriteLine($"  Is background:            {Thread.CurrentThread.IsBackground}");
                Console.WriteLine($"  Priority:                 {Thread.CurrentThread.Priority}");
                Console.WriteLine($"  Is ThreadPool thread:     {Thread.CurrentThread.IsThreadPoolThread}");
                Thread.Sleep(100); // simulate work
            });

            thread.Name = "MarketDataWorker";
            thread.IsBackground = true;        // dies when main thread exits
            thread.Priority = ThreadPriority.AboveNormal;

            Console.WriteLine($"Main thread ID: {Thread.CurrentThread.ManagedThreadId}");
            thread.Start();
            thread.Join();
            Console.WriteLine($"Worker done");
        }

        // ── Part 5: ThreadPool ────────────────────────────────────────
        public static void ShowThreadPool()
        {
            Console.WriteLine($"Main thread ID: {Thread.CurrentThread.ManagedThreadId}");

            for (int i = 0; i < 5; i++)
            {
                int taskNumber = i; // capture loop variable
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    Console.WriteLine($"  Work item {taskNumber} → Thread ID: {Thread.CurrentThread.ManagedThreadId} | IsPoolThread: {Thread.CurrentThread.IsThreadPoolThread}");
                    Thread.Sleep(50);
                });
            }

            Thread.Sleep(500); // wait for pool work to finish
            Console.WriteLine("ThreadPool work done");
        }

        // ── Part 6: Task — the modern way ────────────────────────────
        public static async Task ShowTasksAsync()
        {
            Console.WriteLine($"\nMain thread: {Thread.CurrentThread.ManagedThreadId}");

            // Task.Run — schedules CPU work on the ThreadPool
            var task1 = Task.Run(() =>
            {
                Console.WriteLine($"  Task 1 running on thread: {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(100); // simulate CPU work
                return 42;
            });

            // Task<T> — returns a value
            var task2 = Task.Run(() =>
            {
                Console.WriteLine($"  Task 2 running on thread: {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(150);
                return 100;
            });

            // WhenAll — run both simultaneously, wait for both
            var results = await Task.WhenAll(task1, task2);
            Console.WriteLine($"  Results: {results[0]} and {results[1]}");

            // WhenAny — fastest provider wins (smart order routing)
            var feedTasks = new[]
            {
                Task.Run(async () => { await Task.Delay(80);  return "PrimeXM:  1.08510"; }),
                Task.Run(async () => { await Task.Delay(120); return "FXcubic:  1.08511"; }),
                Task.Run(async () => { await Task.Delay(200); return "Integral: 1.08509"; })
            };

            var fastest = await Task.WhenAny(feedTasks);
            Console.WriteLine($"  Fastest feed: {await fastest}");
        }

        // ── Part 7: async/await — thread ID proof ─────────────────────
        public static async Task ShowAsyncAwaitThreads()
        {
            Console.WriteLine($"\n[1] Before first await → Thread: {Thread.CurrentThread.ManagedThreadId}");

            await Task.Delay(100); // release thread — OS handles the wait

            Console.WriteLine($"[2] After first await  → Thread: {Thread.CurrentThread.ManagedThreadId}");

            await Task.Delay(100);

            Console.WriteLine($"[3] After second await → Thread: {Thread.CurrentThread.ManagedThreadId}");
            // [1] [2] [3] may all be different thread IDs
            // but ZERO new threads were created
        }

        // ── Part 8: CancellationToken ─────────────────────────────────
        public static async Task ShowCancellationAsync()
        {
            // timeout after 2 seconds
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));

            try
            {
                Console.WriteLine("\nFetching price with 2 second timeout...");
                await SimulateSlowProviderAsync(cts.Token);
                Console.WriteLine("Price received!");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Request cancelled — provider too slow, moving on");
            }
        }

        private static async Task SimulateSlowProviderAsync(CancellationToken ct)
        {
            // simulates a provider that takes 5 seconds — will be cancelled at 2
            for (int i = 0; i < 50; i++)
            {
                ct.ThrowIfCancellationRequested(); // check at each step
                await Task.Delay(100, ct);         // also pass token to I/O
                Console.WriteLine($"  Still fetching... {(i + 1) * 100}ms");
            }
        }

        // ── Part 9: Deadlock demonstration ───────────────────────────
        public static void ShowDeadlock()
        {
            Console.WriteLine("\n--- Deadlock demo (will hang for 3 seconds) ---");

            // BAD — calling .Result blocks the thread
            // in ASP.NET or UI context this causes a full deadlock
            // in console app it just wastes a thread
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                // simulating the anti-pattern
                var task = SimulateSlowProviderAsync(cts.Token);
                // task.Result; // ← uncomment to see it block
                Console.WriteLine("Never call .Result on async methods — use await instead");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // demo
        public static async Task DemoWithExceptionHandling()
        {
            var cts = new CancellationTokenSource();
            var stopwatch = Stopwatch.StartNew();

            var feedTasks = new[]
            {
                // PrimeXM throws — simulates connection drop
                Task.Run(async () =>
                {
                    await Task.Delay(80, cts.Token);
                    throw new Exception("PrimeXM connection dropped");
                    return "PrimeXM"; // never reached
                }),
                Task.Run(async () => { await Task.Delay(120, cts.Token); return "FXcubic"; }),
                Task.Run(async () => { await Task.Delay(200, cts.Token); return "Integral"; })
            };

            // WhenAny returns the fastest — even if it faulted
            var fastest = await Task.WhenAny(feedTasks);
            cts.Cancel();
            stopwatch.Stop();

            try
            {
                // await rethrows the exception if the task faulted
                var winner = await fastest;
                Console.WriteLine($"Winner: {winner} | Elapsed: {stopwatch.ElapsedMilliseconds}ms");
            }
            catch (Exception ex)
            {
                // PrimeXM won the race but failed — fall back to next fastest
                Console.WriteLine($"Fastest provider failed: {ex.Message}");
                Console.WriteLine("Falling back to next available provider...");

                // find first task that succeeded
                var fallback = feedTasks
                    .Where(t => t.IsCompletedSuccessfully)
                    .OrderBy(t => t.Id)
                    .FirstOrDefault();

                if (fallback != null)
                    Console.WriteLine($"Fallback winner: {await fallback}");
                else
                    Console.WriteLine("All providers failed");
            }
        }
    }
}
