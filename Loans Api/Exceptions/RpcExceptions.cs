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

public sealed class AlreadyExistsException : RpcException
{
    public AlreadyExistsException(string message) : base(new Status(StatusCode.AlreadyExists, message))
    {
    }
}

public sealed class InternalException : RpcException
{
    public InternalException(string message) : base(new Status(StatusCode.Internal, message))
    {
    }
}
