// For more information see https://aka.ms/fsharp-console-apps
open LibGraphs.Tools
open LibGraphs.FileTree


let graph = [[ {Src= 1; Dst= 2}; {Src= 1; Dst= 5}];
             [ {Src= 2; Dst= 3}];
             [ {Src= 3; Dst= 4}];
             [ {Src= 4; Dst= 10}];
             [{Src= 5; Dst= 6};  {Src= 5; Dst= 7}]]


let edges = countEdges graph

printfn "There is %d edges" edges

let lists = walkFromNode graph 1

printfn "%A " lists

let all = reachableNodes graph [] [1]

printfn "%A" all

//printfn "%A"( findFile "/home/kshakirov/Projects/fsharp_coding")

