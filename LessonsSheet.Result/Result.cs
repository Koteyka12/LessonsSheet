using LessonsSheet.Common.Extensions;

namespace LessonsSheet.Results
{
    public class Result
    {
        protected string cDefaultErrorMessage = "Описание произошедшей ошибки не указано.";

        public Result(bool success, string errorMessage = null)
        {
            IsSuccess = success;
            if (!success)
                ErrorMessage = errorMessage.HasValue() ? errorMessage : cDefaultErrorMessage;
        }

        public virtual bool IsSuccess { get; }
        public virtual string ErrorMessage { get; }
    }
}
