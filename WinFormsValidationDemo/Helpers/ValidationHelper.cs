using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WinFormsValidationDemo.Helpers
{
    public static class ValidationHelper
    {
        public static IList<ValidationResult> Validate(object obj)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(obj, null, null);

            // Menjalankan semua Data Annotations pada objek
            Validator.TryValidateObject(obj, context, results,
                validateAllProperties: true);

            return results;
        }
    }
}