namespace ServicioPedidos.Application.Common;

public sealed class DatabaseOperationException(string message, Exception? innerException = null)
    : AppException(message, innerException);
