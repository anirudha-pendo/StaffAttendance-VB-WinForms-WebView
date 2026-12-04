Imports Pendo.Desktop.WinForms

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_Startup(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.StartupEventArgs) Handles Me.Startup
            PendoWinForms.Initialize("083af590-c214-4119-83d9-2f71ad4e4be7", "https://data.pendo-dev.pendo-dev.com")
        End Sub
    End Class
End Namespace
