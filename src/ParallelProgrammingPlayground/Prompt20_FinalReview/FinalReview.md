# Parallel Programming Code Quality Review

The examples treat parallel programming as CPU-bound data or work parallelism.
`Parallel.For`, `Parallel.ForEach`, `Parallel.Invoke`, and PLINQ are used only
where the work is independent. `Parallel.ForEachAsync` is reserved for bounded
asynchronous fan-out with cancellation.

Shared state is protected with `Interlocked`, `lock`, `ConcurrentBag<T>`,
preallocated arrays, or thread-local aggregation. The demos avoid correctness
claims based on thread IDs or exact timing, and the tests avoid timing-based
assertions.

Teaching notes:

- Parallelism uses multiple cores to do CPU work at the same time.
- `async`/`await` is about not blocking while waiting for I/O.
- Parallel code has overhead, so sequential code is often better for tiny or
  cheap work.
- Output order is not guaranteed unless the API or query explicitly preserves it.
- In ASP.NET Core, CPU-heavy parallel loops inside requests can reduce server
  throughput. Prefer async I/O for I/O-bound work and background workers for
  heavy CPU-bound jobs.
- Measure before claiming a speedup, and verify correctness before comparing
  performance.
