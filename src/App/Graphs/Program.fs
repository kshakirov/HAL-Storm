// For more information see https://aka.ms/fsharp-console-apps
open LibGraphs

type Edge = {Src: int
             Dst: int}

let graph = [[ {Src= 1; Dst= 2}; {Src= 1; Dst= 5}];
             [{Src= 2; Dst= 1}; {Src= 2; Dst= 3}];
             [{Src= 3; Dst= 2}; {Src= 3; Dst= 4}];
             [{Src= 4; Dst= 3}; {Src= 4; Dst= 5}];
             [{Src= 5; Dst= 1};  {Src= 5; Dst= 4}]]


graph|> List.map(fun edges -> edges |> List.fold(fun acc  e ->  acc + 1 ) 0 )|> printfn "%A "

printfn "Hello from F#"




