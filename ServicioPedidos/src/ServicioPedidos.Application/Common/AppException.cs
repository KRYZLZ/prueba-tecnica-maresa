namespace ServicioPedidos.Application.Common;

public abstract class AppException(string message, Exception? innerException = null)
    : Exception(message, innerException);
