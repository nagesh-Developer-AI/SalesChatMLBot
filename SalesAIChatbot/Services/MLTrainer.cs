using Microsoft.ML;
using SalesAIChatbot.Models;

namespace SalesAIChatbot.Services
{
    public class MLTrainer
    {
        public static void Train()
        {
            var ml = new MLContext();

            var data = ml.Data.LoadFromTextFile<IntentData>(
                "Dataset/trainingdata.csv",
                separatorChar: ',',
                hasHeader: true
            );

            var pipeline = ml.Transforms.Conversion.MapValueToKey("Label", "Intent")
                .Append(ml.Transforms.Text.FeaturizeText("Features", "Question"))
                .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(data);

            ml.Model.Save(model, data.Schema, "MLModel/model.zip");
        }
    }
}