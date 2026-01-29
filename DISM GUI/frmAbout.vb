Public NotInheritable Class FrmAbout
    Private Sub AboutBox1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set the title of the form.
        Dim applicationTitle As String = String.Empty
        Dim productName As String = String.Empty
        Dim versionText As String = String.Empty
        Dim copyrightText As String = String.Empty

        ' Windows 6.1+ (Windows 7 and later)
        If OperatingSystem.IsWindowsVersionAtLeast(6, 1) Then

            If Not String.IsNullOrEmpty(My.Application.Info.Title) Then
                applicationTitle = My.Application.Info.Title
            Else
                applicationTitle = IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
            End If

            productName = My.Application.Info.ProductName
            versionText = $"Version {My.Application.Info.Version}"
            copyrightText = My.Application.Info.Copyright

        Else
            ' Platform-neutral fallback via reflection
            Dim asm As Reflection.Assembly =
                If(Reflection.Assembly.GetEntryAssembly(),
                   Reflection.Assembly.GetExecutingAssembly())

            ' Title
            Dim titleAttr As Reflection.AssemblyTitleAttribute =
                TryCast(Attribute.GetCustomAttribute(asm, GetType(Reflection.AssemblyTitleAttribute)),
                        Reflection.AssemblyTitleAttribute)

            If titleAttr IsNot Nothing AndAlso Not String.IsNullOrEmpty(titleAttr.Title) Then
                applicationTitle = titleAttr.Title
            Else
                Dim asmName = asm.GetName().Name
                applicationTitle = If(asmName IsNot Nothing,
                                       IO.Path.GetFileNameWithoutExtension(asmName),
                                       String.Empty)
            End If

            ' Product
            Dim prodAttr As Reflection.AssemblyProductAttribute =
                TryCast(Attribute.GetCustomAttribute(asm, GetType(Reflection.AssemblyProductAttribute)),
                        Reflection.AssemblyProductAttribute)

            productName = If(prodAttr IsNot Nothing AndAlso Not String.IsNullOrEmpty(prodAttr.Product),
                             prodAttr.Product,
                             applicationTitle)

            ' Version
            Dim ver = asm.GetName().Version
            versionText = If(ver IsNot Nothing, $"Version {ver}", String.Empty)

            ' Copyright
            Dim copyAttr As Reflection.AssemblyCopyrightAttribute =
                TryCast(Attribute.GetCustomAttribute(asm, GetType(Reflection.AssemblyCopyrightAttribute)),
                        Reflection.AssemblyCopyrightAttribute)

            copyrightText = If(copyAttr IsNot Nothing, copyAttr.Copyright, String.Empty)
        End If

        Text = $"About {applicationTitle}"
        LabelProductName.Text = productName
        LabelVersion.Text = versionText
        LabelCopyright.Text = copyrightText
    End Sub

    Private Sub OKButton_Click(sender As Object, e As EventArgs) Handles OKButton.Click
        Close()
    End Sub

    Private Sub LabelProductName_Click(sender As Object, e As EventArgs) Handles LabelProductName.Click
    End Sub

End Class
