using FluentAssertions;
using Infrastructure.ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Infrastructure
{
    public class CategoryModelTests
    {
        [Fact]
        public void Predict_ShouldReturnUncategorized_WhenNotTrained()
        {
            var model = new CategoryModel();
            model.Predict("STARBUCKS").Should().Be("Uncategorized");
        }

        [Fact]
        public void TrainAndPredict_ShouldPredictReasonableCategory()
        {
            // Create temp training data
            var tmp = Path.GetTempFileName();
            File.WriteAllText(tmp,
    @"Text,Category
STARBUCKS COFFEE,Food & Dining
UBER TRIP,Transportation
NETFLIX,Subscriptions
");

            var model = new CategoryModel();
            model.Train(tmp);

            var pred1 = model.Predict("STARBUCKS LATTE");
            var pred2 = model.Predict("UBER RIDE");
            var pred3 = model.Predict("NETFLIX.COM");

            pred1.Should().Be("Food & Dining");
            pred2.Should().Be("Transportation");
            pred3.Should().Be("Subscriptions");

            File.Delete(tmp);
        }
    }
    }
