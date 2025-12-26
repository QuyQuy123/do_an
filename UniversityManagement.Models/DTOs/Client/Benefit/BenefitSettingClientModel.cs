using System;


public class BenefitSettingClientModel
    {
        public Guid ProductPackId { get; set; }
        public BenefitClienModel Benefit { get; set; }
    }

    public class BenefitClienModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

