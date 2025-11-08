namespace Testing_Programs_6.Models;

public class TestData
{
    public string TestName { get; set; } = string.Empty;
    public double[] Array { get; set; } = System.Array.Empty<double>();
    public double C { get; set; }
}

public class TestResult
{
    public string TestName { get; set; } = string.Empty;
    public StageResult Stage1 { get; set; } = new(); // Все заглушки
    public StageResult Stage2 { get; set; } = new(); // Функция 1 реальная
    public StageResult Stage3 { get; set; } = new(); // Функции 1-2 реальные
    public StageResult Stage4 { get; set; } = new(); // Все реальные (эталонные)
    public StageResult FinalComparison { get; set; } = new(); // Эталонные vs Неэталонные
}

public class StageResult
{
    public string StageName { get; set; } = string.Empty;
    public string[] ExpectedResults { get; set; } = Array.Empty<string>();
    public string[] ActualResults { get; set; } = Array.Empty<string>();
    public bool TestPassed { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class TestViewModel
{
    public List<TestResult> TestResults { get; set; } = new();
    public bool ShowDiagrams { get; set; }
}