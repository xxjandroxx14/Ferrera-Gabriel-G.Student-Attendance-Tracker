Public Class Form1

    ' Store student names
    Dim studentList As New List(Of String) From {
        "Gabriel", "Joseph", "Jemaine", "Daniel", "Vincent"
    }

    ' Dictionary to hold attendance status
    Dim attendanceDict As New Dictionary(Of String, String)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Fill the ListBox with student names
        For Each student In studentList
            lstStudents.Items.Add(student)
            attendanceDict(student) = "Absent" ' Default to Absent
        Next
    End Sub

    Private Sub btnMarkPresent_Click(sender As Object, e As EventArgs) Handles btnMarkPresent.Click
        If lstStudents.SelectedItem IsNot Nothing Then
            Dim name As String = lstStudents.SelectedItem.ToString()
            attendanceDict(name) = "Present"
            MessageBox.Show(name & " marked as Present.")
        Else
            MessageBox.Show("Please select a student.")
        End If
    End Sub

    Private Sub btnMarkAbsent_Click(sender As Object, e As EventArgs) Handles btnMarkAbsent.Click
        If lstStudents.SelectedItem IsNot Nothing Then
            Dim name As String = lstStudents.SelectedItem.ToString()
            attendanceDict(name) = "Absent"
            MessageBox.Show(name & " marked as Absent.")
        Else
            MessageBox.Show("Please select a student.")
        End If
    End Sub

    Private Sub btnShowRecords_Click(sender As Object, e As EventArgs) Handles btnShowRecords.Click
        lstAttendance.Items.Clear()
        ' Use For loop to show attendance records
        For i As Integer = 0 To studentList.Count - 1
            Dim name As String = studentList(i)
            Dim status As String = attendanceDict(name)
            lstAttendance.Items.Add(name & ": " & status)
        Next
    End Sub

End Class
