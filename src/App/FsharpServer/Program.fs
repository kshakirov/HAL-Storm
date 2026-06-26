// For more information see https://aka.ms/fsharp-console-apps

open System
open System.Net
open System.Net.Sockets
open System.Text

let startServer (port: int) = task {
    // 1. Initialize the listening socket
    let listenEndPoint = IPEndPoint(IPAddress.Any, port)
    let  listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
    
    listener.Bind(listenEndPoint)
    listener.Listen(10)
    printfn "[Server] Listening on port %d..." port

    // 2. Loop indefinitely to accept incoming connections
    while true do
        try
            // Wait for a client to connect asynchronously
            let! clientSocket = listener.AcceptAsync()
            printfn "[Server] Client connected from %O" clientSocket.RemoteEndPoint

            // Handle each client connection in a background task
            let _ = task {
                let  _client = clientSocket
                let buffer = Array.zeroCreate 1024
                let mutable keepRunning = true

                while keepRunning do
                    // Read data from the stream asynchronously
                    let! bytesReceived = clientSocket.ReceiveAsync(Memory<byte>(buffer), SocketFlags.None)
                    
                    if bytesReceived = 0 then
                        // Connection closed by the client gracefully
                        keepRunning <- false
                        printfn "[Server] Client disconnected."
                    else
                        // Decode text and output to console
                        let message = Encoding.UTF8.GetString(buffer, 0, bytesReceived)
                        printfn "[Server] Received: %s" message

                        // Echo response back
                        let responseBytes = Encoding.UTF8.GetBytes($"Echo: {message}")
                        let! _ = clientSocket.SendAsync(ReadOnlyMemory<byte>(responseBytes), SocketFlags.None)
                        ()
            }
            ()
        with ex ->
            printfn "[Server] Error handling connection: %s" ex.Message
}


let startClient (host: string) (port: int) = task {
    // 1. Resolve host and set up endpoint
    let ipHostInfo = Dns.GetHostEntry(host)
    let ipAddress = ipHostInfo.AddressList.[0]
    let remoteEP = IPEndPoint(ipAddress, port)

    // 2. Initialize and connect the socket
    let client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
    printfn "[Client] Connecting to %s:%d..." host port
    let! _ = client.ConnectAsync(remoteEP)
    printfn "[Client] Connected!"

    // 3. Prepare message payload
    let message = "Hello from F# Sockets!"
    let messageBytes = Encoding.UTF8.GetBytes(message)

    // Send payload to the server
    let! bytesSent = client.SendAsync(ReadOnlyMemory<byte>(messageBytes), SocketFlags.None)
    printfn "[Client] Sent %d bytes: '%s'" bytesSent message

    // 4. Await response back from the server
    let buffer = Array.zeroCreate 1024
    let! bytesReceived = client.ReceiveAsync(Memory<byte>(buffer), SocketFlags.None)
    
    let response = Encoding.UTF8.GetString(buffer, 0, bytesReceived)
    printfn "[Client] Received Response: '%s'" response
}


[<EntryPoint>]
let main argv =
    let task1  = task {
          printfn "Начало задачи 1..."

          do! Async.Sleep(4000) // Имитация работы (1 секунда)
          startClient "localhost" 8500
          printfn "Задача 1 завершена."
          return "Результат 1"
    }

    let task2 = task{
         let! r =  startServer 8500
         let r2 = task1
         printfn "Задача 2 завершена"
         return ""
     }


    task2 
    
    0
