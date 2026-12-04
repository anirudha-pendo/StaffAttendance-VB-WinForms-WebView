Imports System.IO
Imports Microsoft.Web.WebView2.Core

Public Class handbook
    Public Property email As String

    Public Sub New()
        InitializeComponent()
        Pendo.Desktop.WebView2.PendoWebView2.Attach(webViewHandbook, "https://cdn.pendo-dev.pendo-dev.com")
    End Sub

    Private Async Sub handbook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Await webViewHandbook.EnsureCoreWebView2Async()
            webViewHandbook.CoreWebView2.SetVirtualHostNameToFolderMapping("staff.handbook", Path.Combine(Application.StartupPath, "WebContent"), CoreWebView2HostResourceAccessKind.Allow)
            webViewHandbook.CoreWebView2.Navigate("https://staff.handbook/index.html")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cmdback_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdback.Click
        Dim OJ As New homepage
        OJ.email = email
        OJ.Show()
        Me.Close()
    End Sub
End Class
