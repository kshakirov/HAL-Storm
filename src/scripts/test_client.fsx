open System
open System.Net
open System.Net.Sockets
open System.Text
open System.Net.Http

let sendHttpReq (url: string) =
    printfn "Sending .."
    task {
     let client = new HttpClient()
     let! response = client.GetStringAsync(url)
     printfn "Response : %A " response
     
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


//let result = startClient "localhost" 8080
//result.Result
sendHttpReq "http://localhost:8080/test1" |> Async.AwaitTask |> Async.RunSynchronously  
