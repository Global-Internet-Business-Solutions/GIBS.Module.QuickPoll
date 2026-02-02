using Oqtane.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIBS.Module.QuickPoll.Models
{
    [Table("GIBSQuickPollVote")]
    public class PollVote : IAuditable
    {
        [Key]
        public int VoteId { get; set; }
        public int OptionId { get; set; }

        // Nullable for anonymous users
        public int? UserId { get; set; }

        public string IPAddress { get; set; }
        public string Fingerprint { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
