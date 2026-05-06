using System;

namespace WordProject.Exceptions
{
    internal abstract class InvalidGuessException : Exception
    {
        protected InvalidGuessException(string message) : base(message)
        {
        }

    }
}