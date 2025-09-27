namespace RL.Data.DataModels
{
    public class UserPlanProcedure
    {
        public int ProcedureId { get; set; }
        public int PlanId { get; set; }
        public int UserId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
