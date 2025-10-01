using Microsoft.JSInterop;

namespace Bulkyweb.Services
{
    public static class IJSRuntimeExtensions
    {
        public static async Task ToasterSuccess(this IJSRuntime js, string message)
        {
            await js.InvokeVoidAsync("ShowToastr", "success");
        }

        public static async Task ToasterError(this IJSRuntime js, string message)
        {
            await js.InvokeVoidAsync("ShowToastr", "error");
        }
    }
}
