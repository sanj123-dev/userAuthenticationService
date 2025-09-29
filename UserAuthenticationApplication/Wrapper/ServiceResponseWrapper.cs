using System.Text;

namespace UserAuthenticationApplication.Wrapper;

public class ServiceResponseWrapper<T>
{
    private const string MessageSeparator = "||";
    private readonly StringBuilder _messageBuilder = new();
    public string Message => _messageBuilder.ToString();

    public MessageType? MessageType { get; set; }
    public T? Data { get; set; }

    private void Clear()
    {
        _messageBuilder.Clear();
    }

    public void SetData(T? data)
    {
        Data = data;
    }

    public void SetMessageType(MessageType messageType)
    {
        MessageType = messageType;
    }

    public void SetMessage(string? message)
    {
        Clear();
        AddMessage(message);
    }

    public void AddMessage(string message, bool newLine = true)
    {
        if (_messageBuilder.Length > 0)
        {
            if (newLine)
                _messageBuilder.Append(MessageSeparator);
            else
                _messageBuilder.Append(' ');
        }
        _messageBuilder.Append(message);
    }

    public static ServiceResponseWrapper<T> GetInstance()
    {
        var serviceResponse= new ServiceResponseWrapper<T>();
        if(typeof(T).IsValueType)
            serviceResponse.SetData(default);
        else if(typeof(T) == typeof(string))
            serviceResponse.SetData((T)(object)string.Empty);
        else
        {
            try
            {
                serviceResponse.SetData(Activator.CreateInstance<T>());
            }
            catch
            {
                serviceResponse.SetData(default);
            } 
        }

        serviceResponse.SetMessage(string.Empty);
        return serviceResponse;
    }
}