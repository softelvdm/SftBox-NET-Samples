# SftBox/NET Samples

C# and VB.NET sample projects for **SftBox/NET 3.0**, a Windows Forms combo box for .NET 10 and the .NET Framework whose dropdown list is a multi-column tree.

![The SftBox/NET DemoSample](images/sftbox-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftBox%20NET%203%200?ProductId=3138)** · **[Documentation](https://softelvdm.com/Documentation/SftBox%20NET%203%200)**

## What SftBox/NET does

- Simple, DropDown and DropDownList styles, covering all functions of the Windows Forms ComboBox
- A list with multiple columns, column headers and footers, a hierarchy with expand/collapse buttons, images, check boxes and row numbers
- A DropDownList combo box shows the selected item as the list shows it, with all its columns and images
- Searching as the user types: prefix, exact, auto-complete, contains, or a filter that shows only the matching items with their parent items
- A placeholder text, a Clear button, and a dropdown the user can resize
- Data binding with `DisplayMember` and `ValueMember`, and a `SelectedValue` property that can be bound as a lookup field
- Font lists with each name shown in its own font
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, right-to-left layouts, and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftBox/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | Combo boxes with columns, a hierarchy, font lists, Filter search, a lookup bound to a data source and a Simple style list with check boxes, with options that change the search mode, the dropdown and other properties |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of a DropDown and a DropDownList combo box, and canceling the dropdown in the `DropDownOpening` event |

The documentation's [Samples](https://softelvdm.com/Documentation/SftBox%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftBox/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftBox%20NET%203%200?ProductId=3138); the free trial works. Setup installs the control in `C:\Program Files (x86)\Softelvdm\SftBox NET 3.0\Bin`, where the sample projects look for it.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the control is installed in another folder, set the `SftBoxNETBin` environment variable to its `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftBoxNET` NuGet package that Setup installs, as described in [Using SftBox/NET with .NET 10](https://softelvdm.com/Documentation/SftBox%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftBox/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftBox/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
