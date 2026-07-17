open System
open System.Runtime.CompilerServices
// ==========================================
// 1. БАЗОВЫЙ ФУНДАМЕНТ (СТРОГИЙ СТЕКОВЫЙ ТИП)
// ==========================================

[<Struct; IsByRefLike>]
type ParseResult<'T> =
    | Success of remaining: ReadOnlySpan<byte> * value: 'T
    | Failure

// ==========================================
// 2. БОЕВЫЕ СТРУКТУРЫ АТОМАРНЫХ ПАРСЕРОВ
// ==========================================

[<Struct>]
type ParserE =
    member inline this.Parse (input: ReadOnlySpan<byte>) : ParseResult<byte> =
        if not input.IsEmpty && input.[0] = uint8 'E' then
            ParseResult.Success(input.Slice(1), uint8 'E')
        else
            ParseResult.Failure

[<Struct>]
type ParserG =
    member inline this.Parse (input: ReadOnlySpan<byte>) : ParseResult<byte> =
        if not input.IsEmpty && input.[0] = uint8 'G' then
            ParseResult.Success(input.Slice(1), uint8 'G')
        else
            ParseResult.Failure

// ==========================================
// 3. СТРУКТУРА-СКЛЕЙЩИК (ЧЕСТНЫЙ BIND БЕЗ ЛЯМБД И ЗАМЫКАНИЙ)
// ==========================================

[<Struct>]
type CpsBind =
    val FirstParser  : ParserG
    val SecondParser : ParserE
    new (first, second) = { FirstParser = first; SecondParser = second }

    // Метод Parse последовательно вызывает шаги. 
    // inline заставит JIT сплавить их в один ассемблерный блок!
    member inline this.Parse (input: ReadOnlySpan<byte>) : ParseResult<byte> =
        // Шаг 1: Запускаем первый парсер
        match this.FirstParser.Parse(input) with
        | ParseResult.Success (remainingFromFirst, valueFromFirst) ->
            // Шаг 2: Если успех, сразу запускаем второй на остатке спана
            this.SecondParser.Parse(remainingFromFirst)
        | ParseResult.Failure -> 
            ParseResult.Failure

// ==========================================
// 4. ТОЧКА ВХОДА И ПРАВИЛЬНЫЙ ТЕСТ
// ==========================================

module Program =
    [<EntryPoint>]
    let main argv =
        // Собираем монолит на стеке
        let parseGE = CpsBind(ParserG(), ParserE())

        // Тестовые буферы сырых байт
        let inputSuccess = "GE"B
        let inputFailure = "GU"B

        // Выстрел 1
        match parseGE.Parse(ReadOnlySpan(inputSuccess)) with
        | ParseResult.Success (rem, value) -> 
            // Печатаем ТОЛЬКО примитивные значения. Сам спан в printfn не суем!
            printfn "Result 1: Success! Value ASCII = %d, Remaining Length = %d" value rem.Length
        | ParseResult.Failure -> 
            printfn "Result 1: Failure"

        // Выстрел 2
        match parseGE.Parse(ReadOnlySpan(inputFailure)) with
        | ParseResult.Success (rem, value) -> 
            printfn "Result 2: Success! Value ASCII = %d, Remaining Length = %d" value rem.Length
        | ParseResult.Failure -> 
            printfn "Result 2: Failure"

        0 // Код выхода OK
