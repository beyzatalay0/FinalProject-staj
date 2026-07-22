using FluentValidation;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Core.CrossCuttingConcerns.Validation;

public static class ValidationTool
{
   public static void Validate(IValidator validator, object entity)
   {
      var context = new ValidationContext<object>(entity);
      var result = validator.Validate(context);
      if (!result.IsValid)
      {
         var errorMessages = string.Join(
            Environment.NewLine,
            result.Errors.Select(error => error.ErrorMessage)
         );

         throw new ValidationException(errorMessages);
      }
   }
}