using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MyCSharpProject.Models;

namespace MyCSharpProject.Utilities
{
    /// <summary>
    /// Helper class for validation operations
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Validates a model and returns validation results
        /// </summary>
        /// <typeparam name="T">The type of model to validate</typeparam>
        /// <param name="model">The model to validate</param>
        /// <returns>List of validation errors</returns>
        public static List<string> ValidateModel<T>(T model) where T : class
        {
            var validationResults = new List<string>();
            var validationContext = new ValidationContext(model);
            var validationErrors = new List<ValidationResult>();
            
            if (!Validator.TryValidateObject(model, validationContext, validationErrors, true))
            {
                foreach (var error in validationErrors)
                {
                    validationResults.Add(error.ErrorMessage ?? "Validation error");
                }
            }
            
            return validationResults;
        }
        
        /// <summary>
        /// Validates an ExampleModel with custom validation rules
        /// </summary>
        /// <param name="model">The ExampleModel to validate</param>
        /// <returns>List of validation errors</returns>
        public static List<string> ValidateExampleModel(ExampleModel model)
        {
            var errors = new List<string>();
            
            if (model == null)
            {
                errors.Add("Model cannot be null");
                return errors;
            }
            
            if (model.Id <= 0)
            {
                errors.Add("ID must be greater than 0");
            }
            
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                errors.Add("Name is required");
            }
            else if (model.Name.Length < 2)
            {
                errors.Add("Name must be at least 2 characters long");
            }
            else if (model.Name.Length > 100)
            {
                errors.Add("Name cannot exceed 100 characters");
            }
            
            if (!string.IsNullOrWhiteSpace(model.Description) && model.Description.Length > 500)
            {
                errors.Add("Description cannot exceed 500 characters");
            }
            
            return errors;
        }
        
        /// <summary>
        /// Checks if a string is a valid email address (basic validation)
        /// </summary>
        /// <param name="email">The email to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }
            
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        
        /// <summary>
        /// Checks if a string is a valid phone number (basic validation)
        /// </summary>
        /// <param name="phoneNumber">The phone number to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return false;
            }
            
            // Basic phone number validation - contains only digits, spaces, hyphens, and parentheses
            var cleanNumber = phoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return cleanNumber.Length >= 10 && cleanNumber.All(char.IsDigit);
        }
        
        /// <summary>
        /// Validates a range of numbers
        /// </summary>
        /// <param name="value">The value to validate</param>
        /// <param name="min">Minimum value</param>
        /// <param name="max">Maximum value</param>
        /// <returns>True if within range, false otherwise</returns>
        public static bool IsInRange(int value, int min, int max)
        {
            return value >= min && value <= max;
        }
        
        /// <summary>
        /// Validates a range of decimal numbers
        /// </summary>
        /// <param name="value">The value to validate</param>
        /// <param name="min">Minimum value</param>
        /// <param name="max">Maximum value</param>
        /// <returns>True if within range, false otherwise</returns>
        public static bool IsInRange(decimal value, decimal min, decimal max)
        {
            return value >= min && value <= max;
        }
    }
}
