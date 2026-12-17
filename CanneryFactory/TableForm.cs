using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace CanneryFactory {
 internal sealed class TableSpec {
  internal string Name,Title; internal string[] Fields,Labels;
  internal TableSpec(string n,string t,string[] f,string[] l){Name=n;Title=t;Fields=f;Labels=l;}
 }
 public sealed class TableForm : Form {
  static readonly Dictionary<string,TableSpec> Specs=new Dictionary<string,TableSpec> {
   {"Products",new TableSpec("Products","Продукция",new[]{"ProductName","Category","PackageSize","ShelfLifeMonths","SalePrice"},new[]{"Название","Категория","Размер упаковки","Срок хранения (мес.)","Цена"})},
   {"Suppliers",new TableSpec("Suppliers","Поставщики",new[]{"SupplierName","ContactName","Phone","Address"},new[]{"Поставщик","Контактное лицо","Телефон","Адрес"})},
   {"RawMaterials",new TableSpec("RawMaterials","Сырьё и материалы",new[]{"MaterialName","Unit","StockQuantity","MinStock","SupplierID"},new[]{"Наименование","Ед. изм.","Остаток","Минимальный остаток","ID поставщика"})},
   {"Employees",new TableSpec("Employees","Сотрудники",new[]{"FullName","Position","Phone","HireDate"},new[]{"ФИО","Должность","Телефон","Дата приёма (ГГГГ-ММ-ДД)"})},
   {"ProductionBatches",new TableSpec("ProductionBatches","Партии производства",new[]{"ProductID","EmployeeID","ProductionDate","Quantity","BatchStatus"},new[]{"ID продукции","ID сотрудника","Дата производства","Количество","Статус"})},
   {"BatchMaterials",new TableSpec("BatchMaterials","Расход материалов",new[]{"BatchID","MaterialID","AmountUsed"},new[]{"ID партии","ID материала","Расход"})},
   {"Customers",new TableSpec("Customers","Клиенты",new[]{"CustomerName","Phone","Address"},new[]{"Клиент","Телефон","Адрес"})},
   {"Shipments",new TableSpec("Shipments","Отгрузки",new[]{"BatchID","CustomerID","ShipmentDate","Quantity","ShipmentStatus"},new[]{"ID партии","ID клиента","Дата отгрузки","Количество","Статус"})},
   {"Accounts",new TableSpec("Accounts","Учётные записи",new[]{"Login","PasswordHash","UserRole"},new[]{"Логин","SHA-256 пароля","Роль"})}
  };
  readonly TableSpec spec; readonly string role; readonly DataGridView grid=new DataGridView();
  public TableForm(string table,string userRole) {
   spec=Specs[table]; role=userRole; Text=spec.Title; StartPosition=FormStartPosition.CenterParent; Width=1050; Height=600;
   grid.Dock=DockStyle.Fill; grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.AllowUserToDeleteRows=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect=false; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; Controls.Add(grid);
   var panel=new FlowLayoutPanel { Dock=DockStyle.Bottom,Height=62,Padding=new Padding(12) }; Controls.Add(panel);
   var add=Btn("Добавить"); add.Click+=(s,e)=>Edit(null); panel.Controls.Add(add);
   var edit=Btn("Изменить"); edit.Click+=(s,e)=>{if(grid.CurrentRow!=null)Edit(grid.CurrentRow);}; panel.Controls.Add(edit);
   var del=Btn("Удалить"); del.Click+=Delete; panel.Controls.Add(del);
   var refresh=Btn("Обновить"); refresh.Click+=(s,e)=>LoadRows(); panel.Controls.Add(refresh);
   if(table=="Accounts" && role!="Администратор"){add.Enabled=false;edit.Enabled=false;del.Enabled=false;}
   Load+=(s,e)=>LoadRows();
  }
  Button Btn(string t){return new Button{Text=t,Width=150,Height=36,Margin=new Padding(5)};}
  void LoadRows(){try{grid.DataSource=Database.Query("SELECT * FROM dbo.["+spec.Name+"] ORDER BY 1");}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка загрузки");}}
  void Edit(DataGridViewRow row){
   using(var d=new RecordDialog(spec,row)){if(d.ShowDialog(this)!=DialogResult.OK)return;try{
    var ps=new List<SqlParameter>(); string sql;
    if(row==null){string cols=String.Join(",",spec.Fields);string vals=String.Join(",",Array.ConvertAll(spec.Fields,x=>"@"+x));sql="INSERT dbo.["+spec.Name+"] ("+cols+") VALUES ("+vals+")";}
    else {var sets=new List<string>();foreach(string f in spec.Fields)sets.Add("["+f+"]=@"+f);string key=grid.Columns[0].Name;sql="UPDATE dbo.["+spec.Name+"] SET "+String.Join(",",sets)+" WHERE ["+key+"]=@id";ps.Add(Database.P("@id",row.Cells[0].Value));}
    foreach(string f in spec.Fields)ps.Add(Database.P("@"+f,d.Values[f]));Database.Execute(sql,ps.ToArray());LoadRows();
   }catch(Exception ex){MessageBox.Show("Не удалось сохранить запись. Проверь значения и внешние ключи.\n"+ex.Message,"Ошибка сохранения");}}
  }
  void Delete(object s,EventArgs e){if(grid.CurrentRow==null)return;if(MessageBox.Show("Удалить выбранную запись?","Подтверждение",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;try{string key=grid.Columns[0].Name;Database.Execute("DELETE dbo.["+spec.Name+"] WHERE ["+key+"]=@id",Database.P("@id",grid.CurrentRow.Cells[0].Value));LoadRows();}catch(Exception ex){MessageBox.Show("Удаление невозможно: запись может использоваться в связанных таблицах.\n"+ex.Message);}}
 }
 internal sealed class RecordDialog : Form {
  readonly Dictionary<string,TextBox> boxes=new Dictionary<string,TextBox>(); internal Dictionary<string,object> Values=new Dictionary<string,object>();
  internal RecordDialog(TableSpec spec,DataGridViewRow row){
   Text=row==null?"Новая запись":"Изменение записи";StartPosition=FormStartPosition.CenterParent;Width=490;Height=Math.Min(760,155+spec.Fields.Length*58);
   var panel=new Panel{Dock=DockStyle.Fill,AutoScroll=true};Controls.Add(panel);int y=15;
   for(int i=0;i<spec.Fields.Length;i++){string f=spec.Fields[i];panel.Controls.Add(new Label{Text=spec.Labels[i],Location=new Point(18,y+4),Width=160});var box=new TextBox{Name=f,Location=new Point(185,y),Width=265};if(row!=null && row.DataGridView.Columns.Contains(f))box.Text=Convert.ToString(row.Cells[f].Value);boxes.Add(f,box);panel.Controls.Add(box);y+=52;}
   var save=new Button{Text="Сохранить",Location=new Point(185,y+5),Width=120};save.Click+=(s,e)=>{foreach(var kv in boxes)Values[kv.Key]=String.IsNullOrWhiteSpace(kv.Value.Text)?(object)DBNull.Value:kv.Value.Text.Trim();DialogResult=DialogResult.OK;Close();};panel.Controls.Add(save);
   var cancel=new Button{Text="Отмена",Location=new Point(315,y+5),Width=120,DialogResult=DialogResult.Cancel};panel.Controls.Add(cancel);AcceptButton=save;CancelButton=cancel;
  }
 }
}
