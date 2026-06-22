namespace LibGraphs
open System.IO


module Say =
    let hello name =
        printfn "Hello %s" name
module Tools =
    type Edge = {Src: int
                 Dst: int}

    let countEdges graph =
        let e = graph|> List.map(fun edges -> edges |> List.fold(fun acc  e ->  acc + 1 ) 0 )
                         |> List.fold( fun acc counts ->  acc + counts) 0
        e / 2

    let walkFromNode graph nodeId  =
        graph
        |> List.map(fun edges -> edges |> List.filter(fun ({Src=src;Dst=dst}) -> src = nodeId  ) |>  List.map(fun ({Src=src ; Dst=dst})-> dst))
        |> List.fold(fun acc e ->  List.append e acc) []

    let rec reachableNodes graph  acc  (nodeIds : list<int>) : list<int> =
        printfn " acc %A nodeIds %A" acc nodeIds
        
        match nodeIds with
            | [] -> acc
            | _ -> nodeIds |>  List.map (walkFromNode graph) |>  List.fold(fun acc e ->  List.append e acc) [] |>
                    reachableNodes graph (List.append acc nodeIds)
//        newAcc
                //nodeIds |> List.map( fun l ->  walkFromNode graph l) 
        

        
module FileTree =
    let rec findFile  dirName =

        printfn "Dirname %s \n" dirName
        let dirs = Directory.GetDirectories(dirName)
        //printfn "%A" dirs
        let count = dirs |> Seq.map(fun d -> findFile (Path.Combine(dirName,d)))|> Seq.fold(fun acc f -> f + acc) 100

        let files = Directory.GetFiles(dirName)
        printfn "%A" files
        let countfIles = files        |> Seq.length
        printfn "count is %d" count
        count + countfIles

        
