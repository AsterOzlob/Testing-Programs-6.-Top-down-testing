using Testing_Programs_6.Models;

namespace Testing_Programs_6.Services;

public class TopDownTester
{
    private readonly ReferenceArrayProcessor _referenceProcessor;
    private readonly FaultyArrayProcessor _faultyProcessor;
    private readonly AllStubsProcessor _allStubs;
    private readonly StubForFunctions2And3 _stub23;
    private readonly StubForFunction3 _stub3;

    public TopDownTester()
    {
        _referenceProcessor = new ReferenceArrayProcessor();
        _faultyProcessor = new FaultyArrayProcessor();
        _allStubs = new AllStubsProcessor();
        _stub23 = new StubForFunctions2And3();
        _stub3 = new StubForFunction3();
    }

    public TestResult ExecuteTest(TestData testData)
    {
        var result = new TestResult { TestName = testData.TestName };

        // Этап 1: Все функции - заглушки
        result.Stage1 = ExecuteStage(
            "Все функции - заглушки",
            _allStubs.ProcessAllFunctions(testData.Array, testData.C),
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            "Тестирование головного модуля с полными заглушками"
        );

        // Этап 2: Функция 1 реальная, 2-3 заглушки
        result.Stage2 = ExecuteStage(
            "Функция 1 реальная, 2-3 заглушки",
            _stub23.ProcessAllFunctions(testData.Array, testData.C),
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            "Постепенная замена заглушек реальными модулями"
        );

        // Этап 3: Функции 1-2 реальные, 3 заглушка
        result.Stage3 = ExecuteStage(
            "Функции 1-2 реальные, 3 заглушка",
            _stub3.ProcessAllFunctions(testData.Array, testData.C),
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            "Добавление второй реальной функции"
        );

        // Этап 4: Все функции реальные (эталонные)
        result.Stage4 = ExecuteStage(
            "Все функции реальные (эталонные)",
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            "Полная эталонная реализация - самопроверка"
        );

        // Финальное сравнение: Эталонные vs Неэталонные
        result.FinalComparison = ExecuteStage(
            "Эталонные vs Неэталонные",
            _faultyProcessor.ProcessAllFunctions(testData.Array, testData.C),
            _referenceProcessor.ProcessAllFunctions(testData.Array, testData.C),
            "Сравнение корректной и ошибочной реализаций"
        );

        return result;
    }

    private StageResult ExecuteStage(string stageName, string[] actual, string[] expected, string description)
    {
        bool passed = actual[0] == expected[0] &&
                      actual[1] == expected[1] &&
                      actual[2] == expected[2];

        return new StageResult
        {
            StageName = stageName,
            ActualResults = actual,
            ExpectedResults = expected,
            TestPassed = passed,
            Description = description
        };
    }
}