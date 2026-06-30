namespace LibAsync
open System.IO


module Say =
    let hello name =
        printfn "Hello %s" name

module AsyncFile =
    let processFile name =
        async {
             let! content = File.ReadAllTextAsync(name)
//             let! content = inStream.ReadA(32)
             printfn "%s"  (string(content.ToString))
}
