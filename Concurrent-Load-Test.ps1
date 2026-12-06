$url = "http://localhost:5153/api/reports"

$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(60)

$scenarios = @(1, 5, 10)

foreach ($concurrency in $scenarios) {

    Write-Host "`n-----------------------------------"
    Write-Host "Testing $concurrency concurrent request(s)"
    Write-Host "-----------------------------------"

    $tasks = @()
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()

    for ($i = 1; $i -le $concurrency; $i++) {
        $tasks += $client.GetAsync($url)
    }

    try {
        [System.Threading.Tasks.Task]::WaitAll(
            [System.Threading.Tasks.Task[]]$tasks
        )

        $stopwatch.Stop()

        $successCount = 0

        foreach ($task in $tasks) {
            if ($task.Result.IsSuccessStatusCode) {
                $successCount++
            }

            $task.Result.Dispose()
        }

        Write-Host "Concurrent requests: $concurrency"
        Write-Host "Successful responses: $successCount"
        Write-Host "Total batch time: $($stopwatch.Elapsed.TotalSeconds.ToString('F3')) seconds"
    }
    catch {
        $stopwatch.Stop()
        Write-Host "Test error: $($_.Exception.Message)"
    }
}

$client.Dispose()

$url = "http://localhost:5153/api/reports"

$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(60)

$scenarios = @(1, 5, 10)

foreach ($concurrency in $scenarios) {

    Write-Host "`n-----------------------------------"
    Write-Host "Testing $concurrency concurrent request(s)"
    Write-Host "-----------------------------------"

    $tasks = @()
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()

    for ($i = 1; $i -le $concurrency; $i++) {
        $tasks += $client.GetAsync($url)
    }

    try {
        [System.Threading.Tasks.Task]::WaitAll(
            [System.Threading.Tasks.Task[]]$tasks
        )

        $stopwatch.Stop()

        $successCount = 0

        foreach ($task in $tasks) {
            if ($task.Result.IsSuccessStatusCode) {
                $successCount++
            }

            $task.Result.Dispose()
        }

        Write-Host "Concurrent requests: $concurrency"
        Write-Host "Successful responses: $successCount"
        Write-Host "Total batch time: $($stopwatch.Elapsed.TotalSeconds.ToString('F3')) seconds"
    }
    catch {
        $stopwatch.Stop()
        Write-Host "Test error: $($_.Exception.Message)"
    }
}

$client.Dispose()
