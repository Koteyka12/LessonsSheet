using System;

namespace LessonsSheet.Results
{
    public static class ResultFactory
    {
        public static Result SuccessResult()
        {
            return new Result(true);
        }

        public static Result SimpleErrorResult(string message)
        {
            return new Result(false, message);
        }
    }
}
