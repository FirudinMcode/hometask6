namespace Models
{
    public class Assistant : Manager
    {
        public void GetFeedBack(Employee emp)
        {
            if (emp.IsSuccessfull)
            {
                GetPromotion(emp);
            }
        }
    }
}
