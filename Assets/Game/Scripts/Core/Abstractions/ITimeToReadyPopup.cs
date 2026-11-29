using System.Collections;
using System.Threading;
using System.Threading.Tasks;

public interface ITimeToReadyPopup : IView
{
    public void Reset();
    public ValueTask CountDownAsync(CancellationToken token);
}