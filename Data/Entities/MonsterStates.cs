namespace D_DWeb.Data.Entities
{
    // These are all the are some of the states from the API for monsters
    public class ArmorClass
    {
        public string Type { get; set; }
        public int Value { get; set; }
    }

    public class Speed
    {
        public string Walk { get; set; }
        public string Burrow { get; set; }
        public string Fly { get; set; }
        public string Swim { get; set; }
    }

    public class Proficiency
    {
        public int Value { get; set; }
        public ProficiencyDetail proficiency { get; set; }
    }

    public class ProficiencyDetail
    {
        public string Index { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class Senses
    {
        public string Blindsight { get; set; }
        public string Darkvision { get; set; }
        public int Passive_Perception { get; set; }
    }

    public class SpecialAbility
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public Usage Usage { get; set; }
    }

    public class Usage
    {
        public string Type { get; set; }
        public int? Times { get; set; }
        public int? Min_Value { get; set; }
        public string Dice { get; set; }
    }

    public class Action
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public int? Attack_Bonus { get; set; }
        public List<Damage> Damage { get; set; }
        public Usage Usage { get; set; }
    }

    public class Damage
    {
        public DamageType Damage_Type { get; set; }
        public string Damage_Dice { get; set; }
    }

    public class DamageType
    {
        public string Name { get; set; }
    }

    public class LegendaryAction
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public List<Damage> Damage { get; set; }
    }
}
