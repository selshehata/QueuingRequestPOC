namespace ServiceA.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    public class UserRequest
    {
        public int AppCode { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public string Service { get; set; }

        public string RequestId { get; set; }
        public string RequestNumber { get; set; }
        public string StatusName { get; set; }
        public int MainStatus { get; set; }
        public string MainStatusName { get; set; }
        public string MainStatusColorClass { get; set; }
        public string DetailsUrl { get; set; }
        public string Notes { get; set; }

        public string RequesterIdentity { get; set; }
        public string RequesterIdentityType { get; set; }
        public int RequesterIdentitySubType { get; set; }

        public DateTime CreatedDate { get; set; }
        public string DelegationId { get; set; }
        public string RequesterName { get; set; }


        public bool IsLicense { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string LicenseCode { get; set; }
        public bool ValidToRenew { get; set; }
        public string RenewLink { get; set; }

    }
}
