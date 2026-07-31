namespace ServicioPedidos.Application.Common;

public sealed class ExternalServiceException(string message, Exception? innerException = null)
    : AppException(message, innerException);
