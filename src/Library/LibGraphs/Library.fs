namespace LibGraphs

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
        
