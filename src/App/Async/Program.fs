// For more information see https://aka.ms/fsharp-console-apps
open LibAsync.Say
open LibAsync.AsyncFile
printfn "Hello from F#"

hello ""


Async.RunSynchronously(processFile("FsharpCoding.slnx"))

