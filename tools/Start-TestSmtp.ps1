param([int] $Port, [switch] $AcceptAll, [string] $MessageDirectory)
$ErrorActionPreference = 'Stop'
$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, $Port)
$listener.Start()
$firstMessage = -not $AcceptAll
try {
    while ($true) {
        $client = $listener.AcceptTcpClient()
        try {
            $stream = $client.GetStream()
            $reader = [IO.StreamReader]::new($stream)
            $writer = [IO.StreamWriter]::new($stream)
            $writer.NewLine = [string][char]13 + [char]10
            $writer.AutoFlush = $true
            $writer.WriteLine('220 localhost test SMTP')
            while ($null -ne ($line = $reader.ReadLine())) {
                if ($line -eq 'DATA') {
                    $writer.WriteLine('354 End with a dot')
                    $message = [System.Text.StringBuilder]::new()
                    while ($null -ne ($body = $reader.ReadLine()) -and $body -ne '.') {
                        $null = $message.AppendLine($body)
                    }
                    # The temporary failure is meant for the first order email; account emails (welcome, verification, password) are accepted.
                    if ($firstMessage -and $message.ToString() -notmatch '(?i)welcome|verif|password') {
                        $writer.WriteLine('451 Temporary test failure')
                        $firstMessage = $false
                    } else {
                        if ($MessageDirectory) {
                            [IO.File]::WriteAllText((Join-Path $MessageDirectory ([guid]::NewGuid().ToString('N') + '.eml')), $message.ToString())
                        }
                        $writer.WriteLine('250 Accepted')
                    }
                } elseif ($line -eq 'QUIT') {
                    $writer.WriteLine('221 Bye')
                    break
                } else {
                    $writer.WriteLine('250 OK')
                }
            }
        } finally { $client.Dispose() }
    }
} finally { $listener.Stop() }

