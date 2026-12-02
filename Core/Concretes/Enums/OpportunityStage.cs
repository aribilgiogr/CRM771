using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
    public enum OpportunityStage
    {
        [Display(Name = "Nitelendirme")]
        Qualification = 1,
        
        [Display(Name = "İhtiyaçlar Analizi")]
        NeedsAnalysis = 2,
        
        [Display(Name = "Teklif")]
        Proposal = 3,

        [Display(Name = "Müzakere")]
        Negotiation = 4,

        [Display(Name = "Başarılı Kapatma")]
        ClosedWon = 5,

        [Display(Name = "Başarısız Kapatma")]
        ClosedLost = 6
    }
}
