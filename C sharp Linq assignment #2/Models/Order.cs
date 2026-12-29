namespace C_sharp_Linq_assignment__2.Models
{
	public class Order
	{
		public int OrderID { get; set; }
		public DateTime OrderDate { get; set; }
		public decimal Total { get; set; }
		public override string ToString() => $"{OrderID}: {OrderDate:d} for {Total:C2}";
	}
}