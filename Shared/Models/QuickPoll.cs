using Oqtane.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIBS.Module.QuickPoll.Models
{
    [Table("GIBSQuickPoll")]
    public class QuickPoll : IAuditable
    {
        [Key]
        public int PollId { get; set; }
        public int ModuleId { get; set; }
        public string Name { get; set; }
        public string Question { get; set; }
        public bool IsActive { get; set; }
        public bool AllowAnonymous { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }

        // Navigation property
        public List<PollOption> Options { get; set; }
    }
}
