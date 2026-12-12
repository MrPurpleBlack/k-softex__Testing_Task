using Grpc.Core;

namespace Loans_Api.Exceptions;

public sealed class NotFoundException : RpcException
{
    public NotFoundException(string message) : base(new Status(StatusCode.NotFound, message))
    {
    }
}

public sealed class InvalidArgumentException : RpcException
{
    public InvalidArgumentException(string message) : base(new Status(StatusCode.InvalidArgument, message))
    {
    }
}
