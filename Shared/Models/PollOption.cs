using Oqtane.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIBS.Module.QuickPoll.Models
{
    [Table("GIBSQuickPollOptions")]
    public class PollOption : IAuditable
    {
        [Key]
        public int OptionId { get; set; }
        public int PollId { get; set; }
        public string OptionText { get; set; }
        public int ViewOrder { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }

        [NotMapped]
        public int VoteCount { get; set; }
    }
}
