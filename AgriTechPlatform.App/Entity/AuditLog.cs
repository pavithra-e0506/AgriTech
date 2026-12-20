namespace AgriTechPlatform.App.Entity
{
    public class AuditLog
    {
        private int _auditId;
        private string _actionName = string.Empty;
        private string _entityName = string.Empty;
        private int? _recordId;
        private string _performedBy = "System";
        private string _details = string.Empty;
        private DateTime _loggedAt;

        public int AuditId { get => _auditId; set => _auditId = value; }
        public string ActionName { get => _actionName; set => _actionName = value; }
        public string EntityName { get => _entityName; set => _entityName = value; }
        public int? RecordId { get => _recordId; set => _recordId = value; }
        public string PerformedBy { get => _performedBy; set => _performedBy = value; }
        public string Details { get => _details; set => _details = value; }
        public DateTime LoggedAt { get => _loggedAt; set => _loggedAt = value; }

        public AuditLog() { }

        public AuditLog(int auditId, string actionName, string entityName, int? recordId,
            string performedBy, string details, DateTime loggedAt)
        {
            _auditId = auditId;
            _actionName = actionName;
            _entityName = entityName;
            _recordId = recordId;
            _performedBy = performedBy;
            _details = details;
            _loggedAt = loggedAt;
        }
    }
}