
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


let connectionHandler (clientSocket:Socket)  =  task {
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




[<EntryPoint>]
let main argv =
   
    let myServer = startServer 8080
    myServer.Result
    
    
    0
