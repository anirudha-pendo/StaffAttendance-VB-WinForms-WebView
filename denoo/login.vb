Imports System.Collections.Generic
Imports System.Data.OleDb
Imports System.IO
Imports Pendo.Desktop

Public Class login
    Public Property department As String
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\denoo.accdb")
    Dim dr As OleDbDataReader
    Private Sub cmdregister_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdregister.Click
        register.Show()
        Me.Hide()
    End Sub
    Private Sub cmdclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdclose.Click
        Me.Close()
    End Sub

    Private Sub chkpass_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkpasslogin.CheckedChanged
        If chkpasslogin.Checked = True Then
            txtlpassword.UseSystemPasswordChar = True
        ElseIf chkpasslogin.Checked = False Then
            txtlpassword.UseSystemPasswordChar = False
        End If
    End Sub

    Private Sub cmdlogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdlogin.Click
        Dim credentialsMatched As Boolean = False
        Try
            conn.Open()
            Dim cmd As New OleDb.OleDbCommand("select * from users where Email=@email AND password=@password", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@email", txtemail.Text)
            cmd.Parameters.AddWithValue("@password", txtlpassword.Text)
            Dim email As String = ""
            Dim password As String = ""
            dr = cmd.ExecuteReader
            If (dr.Read() = True) Then
                credentialsMatched = True
                email = dr("email")
                password = dr("password")
                Dim administrator As String = dr("Level")
                Dim dep As New OleDb.OleDbCommand("select Department from job where EmailAddress=@email", conn)
                dep.Parameters.Clear()
                dep.Parameters.AddWithValue("@email", txtemail.Text)
                Dim staffdepartment = dep.ExecuteScalar
                department = ""
                If staffdepartment IsNot Nothing AndAlso Not IsDBNull(staffdepartment) Then
                    department = staffdepartment.ToString
                End If
                PendoSdk.Identify(email, visitorMetadata:=New Dictionary(Of String, Object) From {{"email", email}, {"level", administrator}, {"department", department}})
                MsgBox("Login success!", vbInformation)
                'check if user is an admin
                If administrator = "admin" Then
                    'Pendo: an administrator signed in
                    PendoSdk.Track("login_succeeded", New Dictionary(Of String, Object) From {
                        {"user_level", administrator},
                        {"department", department}
                    })
                    Dim adm As New adminpanel
                    adm.email = txtemail.Text
                    adm.Show()
                    Me.Hide()
                Else
                    Dim OBJ As New homepage
                    OBJ.email = txtemail.Text
                    'check if user has details in details table
                    Dim cm As New OleDb.OleDbCommand("select * from details where EmailAddress=@email", conn)
                    cm.Parameters.Clear()
                    cm.Parameters.AddWithValue("@email", txtemail.Text)
                    dr = cm.ExecuteReader
                    Dim hasStaffDetails As Boolean = dr.Read()
                    'Pendo: a staff member signed in, and whether their details are complete
                    PendoSdk.Track("login_succeeded", New Dictionary(Of String, Object) From {
                        {"user_level", administrator},
                        {"department", department},
                        {"has_staff_details", hasStaffDetails}
                    })
                    If (hasStaffDetails = True) Then
                        OBJ.Show()
                        Me.Hide()
                    Else
                        Dim O As New details
                        O.email = txtemail.Text
                        O.Show()
                        Me.Hide()
                    End If
                End If
            Else
                MsgBox("Invalid Credentials!", vbCritical)
                'Pendo: sign-in failed because no account matched the email and password
                PendoSdk.Track("login_failed", New Dictionary(Of String, Object) From {
                    {"failure_reason", "invalid_credentials"}
                })
                conn.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            If Not credentialsMatched Then
                'Pendo: sign-in failed because the credential lookup threw an exception
                PendoSdk.Track("login_failed", New Dictionary(Of String, Object) From {
                    {"failure_reason", "exception"}
                })
            End If
        End Try
    End Sub
End Class
