using Morph.Dialogs;

namespace Morph.Helper
{
    public static class CommandHelper
    {
        public static readonly Dictionary<string, string> Dialogs = new Dictionary<string, string>
        {
            { "/start", nameof(MainDialog) }
        };
    }
}
