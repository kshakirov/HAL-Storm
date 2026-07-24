open System
open System.Runtime.CompilerServices
open System.Text
printfn "hello, markov"


// Буфер с честными \r\n разделителями внутри
let testPacket = 
    "GET /api/v1/users?id=42 HTTP/1.1\r\n" +
    "Host: localhost:8080\r\n" +
    "User-Agent: Mozilla/5.0\r\n" +
    "Accept: text/html,application/xhtml+xml\r\n" +
    "Accept-Encoding: gzip, deflate\r\n" +
    "Connection: keep-alive\r\n\r\n" // Суффикс B превращает строку в byte[

//printfn "%s" testPacket
let utf8 = Encoding.UTF8.GetBytes(testPacket);
//printfn "%A" utf8Bytes


//printfn "%A" span.Slice(0)





let printSpan (utf8Bytes: byte[]) =
    let byteArray1 = [| 1uy; 2uy; 3uy |]
    let byteArray2 = [| 1uy; 2uy; 3uy |]
    let b1 = ReadOnlySpan<byte>(byteArray1)
    let b2 = ReadOnlySpan<byte>(byteArray2)
    let isEqual = MemoryExtensions.SequenceEqual(b1,b2)
    if isEqual then printfn "equal" else printfn "not equal"
    // Instantiate ReadOnlySpan directly
    let span = ReadOnlySpan<byte>(utf8Bytes)
    
    for i = 0 to span.Length - 1 do
        printfn "%d" span.[i]

printSpan utf8
