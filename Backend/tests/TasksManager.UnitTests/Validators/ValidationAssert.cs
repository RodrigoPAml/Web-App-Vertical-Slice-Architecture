using FluentValidation;

namespace TasksManager.UnitTests.Validators
{
    internal static class ValidationAssert
    {
        public static void Valid<T>(IValidator<T> validator, T model)
        {
            var result = validator.Validate(model);
            Assert.True(result.IsValid, string.Join(" | ", result.Errors.Select(e => e.ErrorMessage)));
        }

        /// <summary>The model fails and one of the errors is the expected message.</summary>
        public static void Invalid<T>(IValidator<T> validator, T model, string expectedMessage)
        {
            var result = validator.Validate(model);
            Assert.False(result.IsValid, "Expected the model to be invalid.");
            Assert.Contains(expectedMessage, result.Errors.Select(e => e.ErrorMessage));
        }

        public static void Invalid<T>(IValidator<T> validator, T model)
        {
            Assert.False(validator.Validate(model).IsValid, "Expected the model to be invalid.");
        }
    }
}
