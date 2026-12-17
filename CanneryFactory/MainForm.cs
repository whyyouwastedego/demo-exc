using System;
using System.Drawing;
using System.Windows.Forms;
namespace CanneryFactory {
 public sealed class MainForm : Form {
  readonly string role,user; readonly FlowLayoutPanel nav=new FlowLayoutPanel();
  public MainForm(string userRole,string login) {
   role=userRole; user=login; Text="CanneryFactory | Производственный учёт"; StartPosition=FormStartPosition.CenterScreen; WindowState=FormWindowState.Maximized; BackColor=Color.FromArgb(246,248,247);
   var header=new Panel { Dock=DockStyle.Top,Height=82,BackColor=Color.FromArgb(35,91,72) }; Controls.Add(header);
   header.Controls.Add(new Label { Text="КОНСЕРВНЫЙ ЗАВОД",ForeColor=Color.White,Font=new Font("Segoe UI",19,FontStyle.Bold),AutoSize=true,Location=new Point(25,18) });
   header.Controls.Add(new Label { Text="Пользователь: "+user+" | "+role,ForeColor=Color.White,AutoSize=true,Location=new Point(700,32) });
   nav.Dock=DockStyle.Top; nav.Height=160; nav.Padding=new Padding(15); nav.BackColor=Color.White; Controls.Add(nav); nav.BringToFront();
   Add("Продукция","Products"); Add("Поставщики","Suppliers"); Add("Сырьё и материалы","RawMaterials"); Add("Сотрудники","Employees");
   Add("Партии производства","ProductionBatches"); Add("Расход материалов","BatchMaterials"); Add("Клиенты","Customers"); Add("Отгрузки","Shipments");
   if(role=="Администратор") Add("Учётные записи","Accounts");
   Controls.Add(new Label { Text="Выбери раздел, чтобы просмотреть и изменить данные производственного учёта.\nИзменения сохраняются непосредственно в SQL Server.",Font=new Font("Segoe UI",15),AutoSize=true,Location=new Point(35,285) });
  }
  void Add(string title,string table) {
   var b=new Button { Text=title,Tag=table,Width=190,Height=48,Margin=new Padding(6),BackColor=Color.FromArgb(235,241,238),FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",9,FontStyle.Bold) };
   b.Click+=(s,e)=>{ using(var f=new TableForm(table,role)) f.ShowDialog(this); }; nav.Controls.Add(b);
  }
 }
}
