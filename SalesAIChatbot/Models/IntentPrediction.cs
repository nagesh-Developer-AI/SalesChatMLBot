using Microsoft.ML.Data;

namespace SalesAIChatbot.Models
{
    public class IntentPrediction
    {
        [ColumnName("PredictedLabel")]
        public string Intent { get; set; }

        public float[] Score { get; set; }
    }
}