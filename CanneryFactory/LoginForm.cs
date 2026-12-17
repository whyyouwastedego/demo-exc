using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
namespace CanneryFactory {
 public sealed class LoginForm : Form {
  readonly TextBox login = new TextBox(), password = new TextBox(), answer = new TextBox();
  readonly Label challenge = new Label(); int left, right;
  public LoginForm() {
   Text = "Вход | Консервный завод"; StartPosition = FormStartPosition.CenterScreen;
   FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; ClientSize = new Size(390, 310);
   BackColor = Color.FromArgb(245,247,249);
   Controls.Add(new Label { Text="КОНСЕРВНЫЙ ЗАВОД", Font=new Font("Segoe UI",16,FontStyle.Bold), AutoSize=true, Location=new Point(35,25) });
   AddLabel("Логин",55); login.SetBounds(35,78,320,28); Controls.Add(login);
   AddLabel("Пароль",116); password.SetBounds(35,139,320,28); password.UseSystemPasswordChar=true; Controls.Add(password);
   challenge.SetBounds(35,181,160,28); challenge.Font=new Font("Segoe UI",11,FontStyle.Bold); Controls.Add(challenge);
   answer.SetBounds(205,181,150,28); Controls.Add(answer);
   var btn=new Button { Text="Войти", Bounds=new Rectangle(35,235,320,40), BackColor=Color.FromArgb(35,91,72), ForeColor=Color.White, FlatStyle=FlatStyle.Flat };
   btn.Click+=LoginClick; Controls.Add(btn); NewChallenge(); AcceptButton=btn;
  }
  void AddLabel(string text,int y) { Controls.Add(new Label { Text=text, Location=new Point(35,y), AutoSize=true }); }
  void NewChallenge() { var r=new Random(); left=r.Next(2,10); right=r.Next(1,9); challenge.Text="Проверка: "+left+" + "+right+" = ?"; answer.Clear(); }
  static string Hash(string value) {
   using(var sha=SHA256.Create()) { var bytes=sha.ComputeHash(Encoding.UTF8.GetBytes(value)); var s=new StringBuilder(); foreach(byte x in bytes)s.Append(x.ToString("X2")); return s.ToString(); }
  }
  void LoginClick(object sender,EventArgs e) {
   if(answer.Text.Trim()!=(left+right).ToString()) { MessageBox.Show("Неверный ответ на проверочный пример."); NewChallenge(); return; }
   try {
    DataTable t=Database.Query("SELECT AccountID,PasswordHash,UserRole,IsBlocked FROM dbo.Accounts WHERE Login=@login",Database.P("@login",login.Text.Trim()));
    if(t.Rows.Count==0) { MessageBox.Show("Неверный логин или пароль."); NewChallenge(); return; }
    DataRow row=t.Rows[0]; int id=Convert.ToInt32(row["AccountID"]);
    if(Convert.ToBoolean(row["IsBlocked"])) { MessageBox.Show("Учётная запись заблокирована."); return; }
    if(!String.Equals(Convert.ToString(row["PasswordHash"]),Hash(password.Text),StringComparison.OrdinalIgnoreCase)) {
     Database.Execute("UPDATE dbo.Accounts SET FailedAttempts=FailedAttempts+1, IsBlocked=CASE WHEN FailedAttempts+1>=3 THEN 1 ELSE 0 END WHERE AccountID=@id",Database.P("@id",id));
     MessageBox.Show("Неверный пароль. После трёх ошибок аккаунт блокируется."); NewChallenge(); return;
    }
    Database.Execute("UPDATE dbo.Accounts SET FailedAttempts=0 WHERE AccountID=@id",Database.P("@id",id));
    Hide(); using(var f=new MainForm(Convert.ToString(row["UserRole"]),login.Text.Trim())) f.ShowDialog(); Close();
   } catch(Exception ex) { MessageBox.Show("Не удалось подключиться к CanneryDB. Сначала выполни Database/CanneryDB.sql.\n\n"+ex.Message,"Ошибка БД",MessageBoxButtons.OK,MessageBoxIcon.Error); NewChallenge(); }
  }
 }
}
