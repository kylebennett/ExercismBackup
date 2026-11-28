using System;

public static class ErrorHandling
{
    public static void HandleErrorByThrowingException() => throw new Exception();

    public static int? HandleErrorByReturningNullableType(string input) => input == "1" ? 1 : null;
    public static bool HandleErrorWithOutParam(string input, out int result)
    {
        if (input.Equals("1"))
        {
            result = 1;
            return true;
        }

        result = 0;
        return false;
    }

    public static void DisposableResourcesAreDisposedWhenExceptionIsThrown(IDisposable disposableObject)
    {
        disposableObject.Dispose();
        throw new Exception();
    }
}
