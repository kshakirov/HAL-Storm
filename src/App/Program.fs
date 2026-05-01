// For more information see https://aka.ms/fsharp-console-apps
printfn "Working with bits"

let num = 134


let rec  get_parity num  acc :int =
    if num = 0 then acc else
       let acc = (1 &&& num) ^^^ acc
       get_parity (num >>> 1) acc
