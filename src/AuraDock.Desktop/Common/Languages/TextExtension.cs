using System.Windows.Markup;

namespace AuraDock.Desktop.Common.Languages;

// T(...) for XAML: Content="{languages:Text Close}".
[MarkupExtensionReturnType(typeof(string))]
public sealed class TextExtension(string text) : MarkupExtension
{
    public string? Context { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider) => T(text, Context);
}
