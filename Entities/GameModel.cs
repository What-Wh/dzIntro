using System.ComponentModel.DataAnnotations;

namespace dzIntro.Entities
{
    public class GameModel
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        [Required, MaxLength(200)]
        public required string Studio { get; set; }
        [Required, MaxLength(100)]
        public required string Style { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, Studio: {Studio}, Style: {Style}";
        }
    }
}
