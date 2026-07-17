open System
open System.Runtime.CompilerServices

// 1. Результат парсинга: строго на стеке
[<Struct; IsByRefLike>]
type ParseResult<'T> =
    | Success of remaining: ReadOnlySpan<byte> * value: 'T
    | Failure

// 2. Исправленный интерфейс продолжения: аргументы в скобках через запятую!
type IParserContinuation<'T, 'Result> =
    abstract member Invoke : remaining: ReadOnlySpan<byte> * value: 'T -> ParseResult<'Result>

// 3. Исправленный интерфейс фабрики
type IContinuationFactory<'T, 'Result> =
    abstract member Create : valueFromFirst: 'T -> IParserContinuation<'T, 'Result>




// 4. Сам боевой Bind-комбинатор
[<Struct>]
type CpsBind<'FirstParser, 'Factory, 'T, 'Result> =
    // JIT-компилятор обожает, когда парсеры передаются как поля-структуры
    val FirstParser : 'FirstParser
    val Factory     : 'Factory
    
    new (first, factory) = { FirstParser = first; Factory = factory }
