using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Salaries Table. [ Developed By Sajjad ]
/// </summary>
public enum SalariesFields
{

	ID, EmployeeCode, CurrentDate, ForMonth, TotalDues, OtherDues, AdvanceDeduction, TotalPaid, Remarks, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Salaries. [ Developed By Sajjad ]
/// </summary>
partial class Salaries
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private int _EmployeeCode;	//INTEGER(10)
	private DateTime _CurrentDate;	//DATE TIME(23)
	private DateTime _ForMonth;	//DATE TIME(23)
	private float _TotalDues;	//FLOAT(53)
	private float _OtherDues;	//FLOAT(53)
	private float _AdvanceDeduction;	//FLOAT(53)
	private float _TotalPaid;	//FLOAT(53)
	private string _Remarks;	//VARCHAR(255)

	#endregion

	#region Constructors

	public Salaries()
	{

		InitilizeVariables();

	}
	public Salaries(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(SalariesFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(SalariesFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["EmployeeCode"] != DBNull.Value)
				_EmployeeCode = int.Parse(Ds.Rows[0]["EmployeeCode"].ToString());
		if (Ds.Rows[0]["CurrentDate"] != DBNull.Value)
				_CurrentDate = DateTime.Parse(Ds.Rows[0]["CurrentDate"].ToString());
		if (Ds.Rows[0]["ForMonth"] != DBNull.Value)
				_ForMonth = DateTime.Parse(Ds.Rows[0]["ForMonth"].ToString());
		if (Ds.Rows[0]["TotalDues"] != DBNull.Value)
				_TotalDues = float.Parse(Ds.Rows[0]["TotalDues"].ToString());
		if (Ds.Rows[0]["OtherDues"] != DBNull.Value)
				_OtherDues = float.Parse(Ds.Rows[0]["OtherDues"].ToString());
		if (Ds.Rows[0]["AdvanceDeduction"] != DBNull.Value)
				_AdvanceDeduction = float.Parse(Ds.Rows[0]["AdvanceDeduction"].ToString());
		if (Ds.Rows[0]["TotalPaid"] != DBNull.Value)
				_TotalPaid = float.Parse(Ds.Rows[0]["TotalPaid"].ToString());
		if (Ds.Rows[0]["Remarks"] != DBNull.Value)
				_Remarks = Ds.Rows[0]["Remarks"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public int EmployeeCode
	{
		get{ return _EmployeeCode; }
		set{ _EmployeeCode = value; }
	 }
	public DateTime CurrentDate
	{
		get{ return _CurrentDate; }
		set{ _CurrentDate = value; }
	}
	public DateTime ForMonth
	{
		get{ return _ForMonth; }
		set{ _ForMonth = value; }
	}
	public float TotalDues
	{
		get{ return _TotalDues; }
		set{ _TotalDues = value; }
	}
	public float OtherDues
	{
		get{ return _OtherDues; }
		set{ _OtherDues = value; }
	}
	public float AdvanceDeduction
	{
		get{ return _AdvanceDeduction; }
		set{ _AdvanceDeduction = value; }
	}
	public float TotalPaid
	{
		get{ return _TotalPaid; }
		set{ _TotalPaid = value; }
	}
	public string Remarks
	{
		get{ return _Remarks.Trim(); }
		set{ _Remarks = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Salaries Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Salaries]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Salaries Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(SalariesFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Salaries] Where ";
			if(SalariesFields.ID == Target )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(SalariesFields.EmployeeCode == Target )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			else if(SalariesFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			else if(SalariesFields.ForMonth == Target )
			{
				SQL += " [ForMonth] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _ForMonth.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ForMonth]");
			}
			else if(SalariesFields.TotalDues == Target )
			{
				SQL += " [TotalDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalDues]");
			}
			else if(SalariesFields.OtherDues == Target )
			{
				SQL += " [OtherDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherDues]");
			}
			else if(SalariesFields.AdvanceDeduction == Target )
			{
				SQL += " [AdvanceDeduction] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _AdvanceDeduction;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _AdvanceDeduction;
				else if(CND.LESS == Con )
					SQL += " < 0" + _AdvanceDeduction;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _AdvanceDeduction;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _AdvanceDeduction;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AdvanceDeduction]");
			}
			else if(SalariesFields.TotalPaid == Target )
			{
				SQL += " [TotalPaid] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalPaid;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalPaid;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalPaid;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalPaid;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalPaid;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalPaid]");
			}
			else if(SalariesFields.Remarks == Target )
			{
				SQL += " [Remarks] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Remarks.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Remarks.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Remarks]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Salaries Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Salaries's Table Columns Only.</param>
	/// <returns></returns>
	public static Salaries[] GetObjects(DataTable dataTable)
	{
		Salaries[] obj = new Salaries[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Salaries();
				obj[i].ID = int.Parse(dataTable.Rows[i][SalariesFields.ID.ToString()].ToString());
				obj[i].EmployeeCode = int.Parse(dataTable.Rows[i][SalariesFields.EmployeeCode.ToString()].ToString());
				obj[i].CurrentDate = DateTime.Parse(dataTable.Rows[i][SalariesFields.CurrentDate.ToString()].ToString());
				obj[i].ForMonth = DateTime.Parse(dataTable.Rows[i][SalariesFields.ForMonth.ToString()].ToString());
				obj[i].TotalDues = float.Parse(dataTable.Rows[i][SalariesFields.TotalDues.ToString()].ToString());
				obj[i].OtherDues = float.Parse(dataTable.Rows[i][SalariesFields.OtherDues.ToString()].ToString());
				obj[i].AdvanceDeduction = float.Parse(dataTable.Rows[i][SalariesFields.AdvanceDeduction.ToString()].ToString());
				obj[i].TotalPaid = float.Parse(dataTable.Rows[i][SalariesFields.TotalPaid.ToString()].ToString());
				obj[i].Remarks = dataTable.Rows[i][SalariesFields.Remarks.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Salaries Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Salaries Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params SalariesFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Salaries] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SalariesFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(SalariesFields.EmployeeCode == Target[i] )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
				 else if(SalariesFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
				 else if(SalariesFields.ForMonth == Target[i] )
				SQL += "[ForMonth] ='" + _ForMonth.Month + "/" + _ForMonth.Day + "/" + _ForMonth.Year + "'";
				 else if(SalariesFields.TotalDues == Target[i] )
				SQL += "[TotalDues] =0" + _TotalDues;
				 else if(SalariesFields.OtherDues == Target[i] )
				SQL += "[OtherDues] =0" + _OtherDues;
				 else if(SalariesFields.AdvanceDeduction == Target[i] )
				SQL += "[AdvanceDeduction] =0" + _AdvanceDeduction;
				 else if(SalariesFields.TotalPaid == Target[i] )
				SQL += "[TotalPaid] =0" + _TotalPaid;
				 else if(SalariesFields.Remarks == Target[i] )
				SQL += "[Remarks] =' " + _Remarks.Trim() + "'";
				else if(SalariesFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(SalariesFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Salaries Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params SalariesFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Salaries] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SalariesFields.Remarks == Target[i] )
					SQL += "[Remarks] Like ' %" + _Remarks.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Salaries Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(SalariesFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(SalariesFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.EmployeeCode == Target )
				SQL = "SELECT Max([EmployeeCode]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.CurrentDate == Target )
				SQL = "SELECT Max([CurrentDate]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.ForMonth == Target )
				SQL = "SELECT Max([ForMonth]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.TotalDues == Target )
				SQL = "SELECT Max([TotalDues]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.OtherDues == Target )
				SQL = "SELECT Max([OtherDues]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.AdvanceDeduction == Target )
				SQL = "SELECT Max([AdvanceDeduction]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.TotalPaid == Target )
				SQL = "SELECT Max([TotalPaid]) AS [Max Value] FROM [Salaries]";
			else if(SalariesFields.Remarks == Target )
				SQL = "SELECT Max([Remarks]) AS [Max Value] FROM [Salaries]";
			DataSet Ds = new DataSet();
			Ds = DBA.ExecuteQuery( SQL );
			if(Ds.Tables[0].Rows.Count > 0 && Ds.Tables[0].Rows[0][0].ToString() != "")
				EffectedRows = int.Parse(Ds.Tables[0].Rows[0][0].ToString());
			else
				EffectedRows = 0;
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Getting Max Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Get Missing Or Next Value From Salaries Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(SalariesFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(SalariesFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Salaries]  ORDER BY [ID]";
			else if(SalariesFields.EmployeeCode == Target )
				SQL = "SELECT [EmployeeCode] AS [Next Value] FROM [Salaries]  ORDER BY [EmployeeCode]";
			else if(SalariesFields.CurrentDate == Target )
				SQL = "SELECT [CurrentDate] AS [Next Value] FROM [Salaries]  ORDER BY [CurrentDate]";
			else if(SalariesFields.ForMonth == Target )
				SQL = "SELECT [ForMonth] AS [Next Value] FROM [Salaries]  ORDER BY [ForMonth]";
			else if(SalariesFields.TotalDues == Target )
				SQL = "SELECT [TotalDues] AS [Next Value] FROM [Salaries]  ORDER BY [TotalDues]";
			else if(SalariesFields.OtherDues == Target )
				SQL = "SELECT [OtherDues] AS [Next Value] FROM [Salaries]  ORDER BY [OtherDues]";
			else if(SalariesFields.AdvanceDeduction == Target )
				SQL = "SELECT [AdvanceDeduction] AS [Next Value] FROM [Salaries]  ORDER BY [AdvanceDeduction]";
			else if(SalariesFields.TotalPaid == Target )
				SQL = "SELECT [TotalPaid] AS [Next Value] FROM [Salaries]  ORDER BY [TotalPaid]";
			else if(SalariesFields.Remarks == Target )
				SQL = "SELECT [Remarks] AS [Next Value] FROM [Salaries]  ORDER BY [Remarks]";
			DataSet Ds = new DataSet();
			Ds = DBA.ExecuteQuery( SQL );
			if (int.Parse(Ds.Tables[0].Rows[0][0].ToString()) != 0)
				return 0;
			else
				for (int i = 1; i < Ds.Tables[0].Rows.Count; i++)
					if (int.Parse(Ds.Tables[0].Rows[i][0].ToString()) != i)
						return i;
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Getting Next Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Set Data Methods

	/// <summary>
	/// Set All Data Fields Of Salaries Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Salaries] Set ";
			SQL += "[EmployeeCode] =0" + _EmployeeCode;
			SQL += ",[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",[ForMonth] ='" + _ForMonth.Month + "/" + _ForMonth.Day + "/" + _ForMonth.Year + "'";
			SQL += ",[TotalDues] =0" + _TotalDues;
			SQL += ",[OtherDues] =0" + _OtherDues;
			SQL += ",[AdvanceDeduction] =0" + _AdvanceDeduction;
			SQL += ",[TotalPaid] =0" + _TotalPaid;
			SQL += ",[Remarks] =' " + _Remarks.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Salaries Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Salaries] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(SalariesFields Target, SalariesFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Salaries] Set ";
			if(SalariesFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(SalariesFields.EmployeeCode == Target )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
			 else if(SalariesFields.CurrentDate == Target )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			 else if(SalariesFields.ForMonth == Target )
				SQL += "[ForMonth] ='" + _ForMonth.Month + "/" + _ForMonth.Day + "/" + _ForMonth.Year + "'";
			 else if(SalariesFields.TotalDues == Target )
				SQL += "[TotalDues] =0" + _TotalDues;
			 else if(SalariesFields.OtherDues == Target )
				SQL += "[OtherDues] =0" + _OtherDues;
			 else if(SalariesFields.AdvanceDeduction == Target )
				SQL += "[AdvanceDeduction] =0" + _AdvanceDeduction;
			 else if(SalariesFields.TotalPaid == Target )
				SQL += "[TotalPaid] =0" + _TotalPaid;
			 else if(SalariesFields.Remarks == Target )
				SQL += "[Remarks] =' " + _Remarks.Trim() + "'";
			SQL += " Where ";
			if(SalariesFields.ID == Source )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(SalariesFields.EmployeeCode == Source )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			else if(SalariesFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			else if(SalariesFields.ForMonth == Target )
			{
				SQL += " [ForMonth] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _ForMonth.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ForMonth]");
			}
			else if(SalariesFields.TotalDues == Source )
			{
				SQL += " [TotalDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalDues]");
			}
			else if(SalariesFields.OtherDues == Source )
			{
				SQL += " [OtherDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherDues]");
			}
			else if(SalariesFields.AdvanceDeduction == Source )
			{
				SQL += " [AdvanceDeduction] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _AdvanceDeduction;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _AdvanceDeduction;
				else if(CND.LESS == Con )
					SQL += " < 0" + _AdvanceDeduction;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _AdvanceDeduction;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _AdvanceDeduction;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AdvanceDeduction]");
			}
			else if(SalariesFields.TotalPaid == Source )
			{
				SQL += " [TotalPaid] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalPaid;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalPaid;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalPaid;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalPaid;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalPaid;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalPaid]");
			}
			else if(SalariesFields.Remarks == Source )
			{
				SQL += " [Remarks] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Remarks.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Remarks.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Remarks]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Salaries Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Salaries Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewSalaries()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(SalariesFields.ID) + 1;
			SQL = "Insert into [Salaries](";
			SQL += " [ID]";
			SQL += ",[EmployeeCode]";
			SQL += ",[CurrentDate]";
			SQL += ",[ForMonth]";
			SQL += ",[TotalDues]";
			SQL += ",[OtherDues]";
			SQL += ",[AdvanceDeduction]";
			SQL += ",[TotalPaid]";
			SQL += ",[Remarks]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",0"+ _EmployeeCode;
			SQL += ",'" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",'" + _ForMonth.Month + "/" + _ForMonth.Day + "/" + _ForMonth.Year + "'";
			SQL += ",0"+ _TotalDues;
			SQL += ",0"+ _OtherDues;
			SQL += ",0"+ _AdvanceDeduction;
			SQL += ",0"+ _TotalPaid;
			SQL += ",' "+ _Remarks.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Salaries Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Salaries Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_EmployeeCode = 0;
		_CurrentDate = DateTime.Now;
		_ForMonth = DateTime.Now;
		_TotalDues = 0;
		_OtherDues = 0;
		_AdvanceDeduction = 0;
		_TotalPaid = 0;
		_Remarks = "";

	}

	/// <summary>
	/// For Delete Record From Salaries Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(SalariesFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Salaries] Where ";
			if(SalariesFields.ID == Target )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(SalariesFields.EmployeeCode == Target )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			else if(SalariesFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			else if(SalariesFields.ForMonth == Target )
			{
				SQL += " [ForMonth] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _ForMonth.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _ForMonth.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ForMonth]");
			}
			else if(SalariesFields.TotalDues == Target )
			{
				SQL += " [TotalDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalDues]");
			}
			else if(SalariesFields.OtherDues == Target )
			{
				SQL += " [OtherDues] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherDues;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherDues;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherDues;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherDues;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherDues;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherDues]");
			}
			else if(SalariesFields.AdvanceDeduction == Target )
			{
				SQL += " [AdvanceDeduction] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _AdvanceDeduction;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _AdvanceDeduction;
				else if(CND.LESS == Con )
					SQL += " < 0" + _AdvanceDeduction;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _AdvanceDeduction;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _AdvanceDeduction;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AdvanceDeduction]");
			}
			else if(SalariesFields.TotalPaid == Target )
			{
				SQL += " [TotalPaid] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TotalPaid;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TotalPaid;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TotalPaid;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TotalPaid;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TotalPaid;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TotalPaid]");
			}
			else if(SalariesFields.Remarks == Target )
			{
				SQL += " [Remarks] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Remarks.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Remarks.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Remarks]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Salaries Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params SalariesFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Salaries] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SalariesFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(SalariesFields.EmployeeCode == Target[i] )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
					else if(SalariesFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
					else if(SalariesFields.ForMonth == Target[i] )
				SQL += "[ForMonth] ='" + _ForMonth.Month + "/" + _ForMonth.Day + "/" + _ForMonth.Year + "'";
					else if(SalariesFields.TotalDues == Target[i] )
				SQL += "[TotalDues] =0" + _TotalDues;
					else if(SalariesFields.OtherDues == Target[i] )
				SQL += "[OtherDues] =0" + _OtherDues;
					else if(SalariesFields.AdvanceDeduction == Target[i] )
				SQL += "[AdvanceDeduction] =0" + _AdvanceDeduction;
					else if(SalariesFields.TotalPaid == Target[i] )
				SQL += "[TotalPaid] =0" + _TotalPaid;
					else if(SalariesFields.Remarks == Target[i] )
				SQL += "[Remarks] =' " + _Remarks.Trim() + "'";
				else if(SalariesFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(SalariesFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Salaries Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}