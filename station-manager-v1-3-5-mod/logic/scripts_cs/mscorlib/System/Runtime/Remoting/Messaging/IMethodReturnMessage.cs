namespace System.Runtime.Remoting.Messaging;

public interface IMethodReturnMessage : IMessage, IMethodMessage
{
	Exception Exception { get; }

	object[] OutArgs { get; }

	object ReturnValue { get; }
}
