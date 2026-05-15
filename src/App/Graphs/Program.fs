// For more information see https://aka.ms/fsharp-console-apps
open LibGraphs.Tools


let graph = [[ {Src= 1; Dst= 2}; {Src= 1; Dst= 5}];
             [{Src= 2; Dst= 1}; {Src= 2; Dst= 3}];
             [{Src= 3; Dst= 2}; {Src= 3; Dst= 4}];
             [{Src= 4; Dst= 3}; {Src= 4; Dst= 5}];
             [{Src= 5; Dst= 1};  {Src= 5; Dst= 4}]]


let edges = countEdges graph

printfn "There is %d edges" edges




