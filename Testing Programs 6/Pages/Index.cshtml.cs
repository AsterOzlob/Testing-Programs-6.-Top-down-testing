using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Testing_Programs_6.Models;
using Testing_Programs_6.Services;

namespace Testing_Programs_6.Pages;

public class IndexModel : PageModel
{
    private readonly TopDownTester _tester;

    public IndexModel()
    {
        _tester = new TopDownTester();
    }

    [BindProperty]
    public TestViewModel ViewModel { get; set; } = new TestViewModel();

    public List<TestData> TestCases { get; set; } = new List<TestData>();

    public void OnGet()
    {
        InitializeTestCases();
    }

    public IActionResult OnPost()
    {
        InitializeTestCases();
        ViewModel.TestResults = TestCases
            .Select(testCase => _tester.ExecuteTest(testCase))
            .ToList();
        return Page();
    }

    private void InitializeTestCases()
    {
        TestCases = new List<TestData>
        {
            new TestData { 
                TestName = "Тест 1: Смешанные значения", 
                Array = new double[] { 1.5, -2.3, 4.7, -1.2, 3.8, 5.1 }, 
                C = 3.0 
            },
            new TestData { 
                TestName = "Тест 2: Граничные значения", 
                Array = new double[] { -1.0, 2.5, 3.7, -2.1, 4.8 }, 
                C = 2.0 
            },
            new TestData { 
                TestName = "Тест 3: Без отрицательных", 
                Array = new double[] { 1.2, 3.4, 5.6, 7.8 }, 
                C = 4.0 
            },
            new TestData { 
                TestName = "Тест 4: Все отрицательные", 
                Array = new double[] { -5.0, -3.0, -1.0 }, 
                C = 0.0 
            }
        };
    }
}