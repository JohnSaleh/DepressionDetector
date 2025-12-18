using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DepressionDetector.Models;
using DepressionDetector.Services;

namespace DepressionDetector.Pages
{
    public class IndexModel : PageModel
    {
        private readonly OnnxService _onnxService;

        public IndexModel(OnnxService onnxService)
        {
            _onnxService = onnxService;
        }

        [BindProperty]
        public StudentData InputData { get; set; } = new StudentData();

        public int? PredictionResult { get; set; } = null;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                // Call the prediction service
                PredictionResult = _onnxService.Predict(InputData);
            }
        }
    }
}