using System.Diagnostics;

Console.WriteLine($"This computer has {Environment.ProcessorCount} processors.");

int requestCount = 200;

Stopwatch watch = Stopwatch.StartNew();
List<Task> blockingRequests = new List<Task>();
for (int number = 1; number <= requestCount; number++)
{
    blockingRequests.Add(Task.Run(() => HandleRequestThatBlocks()));
}
await Task.WhenAll(blockingRequests);
Console.WriteLine($"{requestCount} requests that block: {watch.Elapsed.TotalSeconds:0.0} seconds");

watch.Restart();
List<Task> awaitingRequests = new List<Task>();
for (int number = 1; number <= requestCount; number++)
{
    awaitingRequests.Add(Task.Run(() => HandleRequestThatAwaits()));
}
await Task.WhenAll(awaitingRequests);
Console.WriteLine($"{requestCount} requests that await: {watch.Elapsed.TotalSeconds:0.0} seconds");

void HandleRequestThatBlocks()
{
    Thread.Sleep(1000);
}

async Task HandleRequestThatAwaits()
{
    await Task.Delay(1000);
}
