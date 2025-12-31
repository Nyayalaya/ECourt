using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; protected set; }
        public bool IsValidationFailure { get; protected set; }

        public string? Message { get; protected set; }

        // For general errors
        public List<string> Errors { get; protected set; } = new();

        // For validation errors: Property -> Errors
        public Dictionary<string, string[]> ValidationErrors { get; protected set; }
            = new();
    }
    public class Result<T> : Result
    {
       
        public T? Data { get; private set; }
        /* ---------------- FACTORIES ---------------- */

        public static Result<T> Success(T data, string message = "")
            => new()
            {
                IsSuccess = true,
                Data = data,
                Message = message
            };

        public static Result<T> Failure(string message, List<string>? errors = null)
            => new()
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new()
            };

        public static Result<T> ValidationFailure(
            Dictionary<string, string[]> validationErrors)
            => new()
            {
                IsSuccess = false,
                IsValidationFailure = true,
                ValidationErrors = validationErrors
            };
    }
}
