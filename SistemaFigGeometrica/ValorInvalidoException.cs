// classe usada para representar quando acontece um erro no programa

using System;

public class ValorInvalidoException : Exception
{
    public ValorInvalidoException(string message) : base(message)
    {
    }
}