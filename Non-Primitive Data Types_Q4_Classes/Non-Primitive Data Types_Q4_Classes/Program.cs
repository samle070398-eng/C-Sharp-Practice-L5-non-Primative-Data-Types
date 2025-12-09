using System;
using System.Collections.Generic;

// Question 1: Player Class
public class Player
{
    // Properties
    public string Name { get; set; }
    public int Level { get; private set; }
    public int HealthPoints { get; private set; }
    public int MaxHealthPoints { get; private set; }
    public int ExperiencePoints { get; private set; }
    public int ManaPoints { get; private set; }
    public int MaxManaPoints { get; private set; }
    private const int ExperienceForNextLevel = 100; // XP needed to level up

    // Constructor
    public Player(string name)
    {
        Name = name ?? "Unknown Hero"; // Handle null name
        Level = 1;
        MaxHealthPoints = 100;
        HealthPoints = MaxHealthPoints;
        MaxManaPoints = 50;
        ManaPoints = MaxManaPoints;
        ExperiencePoints = 0;
    }

    // Method to level up the player
    public void LevelUp()
    {
        if (ExperiencePoints >= ExperienceForNextLevel)
        {
            Level++;
            MaxHealthPoints += 20;
            MaxManaPoints += 10;
            HealthPoints = MaxHealthPoints; // Fully heal on level up
            ManaPoints = MaxManaPoints;
            ExperiencePoints -= ExperienceForNextLevel;
            Console.WriteLine($"{Name} leveled up to level {Level}!");
            Console.WriteLine($"Max HP increased to {MaxHealthPoints}");
            Console.WriteLine($"Max MP increased to {MaxManaPoints}");
        }
        else
        {
            Console.WriteLine($"Not enough XP to level up. Need {ExperienceForNextLevel - ExperiencePoints} more XP.");
        }
    }

    // Method to heal the player
    public void Heal(int healAmount)
    {
        HealthPoints = Math.Min(HealthPoints + healAmount, MaxHealthPoints);
        Console.WriteLine($"{Name} healed for {healAmount} HP. Current HP: {HealthPoints}/{MaxHealthPoints}");
    }

    // Method to restore mana - FIXED: Using private setter properly
    public void RestoreMana(int manaAmount)
    {
        ManaPoints = Math.Min(ManaPoints + manaAmount, MaxManaPoints);
        Console.WriteLine($"{Name} restored {manaAmount} MP. Current MP: {ManaPoints}/{MaxManaPoints}");
    }

    // Method to consume mana - ADDED: For spell casting
    public void ConsumeMana(int manaAmount)
    {
        ManaPoints = Math.Max(ManaPoints - manaAmount, 0);
        Console.WriteLine($"{Name} used {manaAmount} MP. Current MP: {ManaPoints}/{MaxManaPoints}");
    }

    // Method to take damage
    public void TakeDamage(int damage)
    {
        HealthPoints = Math.Max(HealthPoints - damage, 0);
        Console.WriteLine($"{Name} took {damage} damage. Current HP: {HealthPoints}/{MaxHealthPoints}");
        
        if (HealthPoints == 0)
        {
            Console.WriteLine($"{Name} has been defeated!");
        }
    }

    // Method to gain experience points
    public void GainExperience(int xp)
    {
        ExperiencePoints += xp;
        Console.WriteLine($"{Name} gained {xp} XP. Total XP: {ExperiencePoints}");
        
        // Check if player can level up
        while (ExperiencePoints >= ExperienceForNextLevel)
        {
            LevelUp();
        }
    }

    // Method to display player stats
    public void DisplayStats()
    {
        Console.WriteLine($"=== {Name}'s Stats ===");
        Console.WriteLine($"Level: {Level}");
        Console.WriteLine($"HP: {HealthPoints}/{MaxHealthPoints}");
        Console.WriteLine($"MP: {ManaPoints}/{MaxManaPoints}");
        Console.WriteLine($"XP: {ExperiencePoints}/{ExperienceForNextLevel}");
    }
}

// Question 2: Enemy Class
public class Enemy
{
    // Properties
    public string Name { get; set; }
    public int HealthPoints { get; private set; }
    public int MaxHealthPoints { get; private set; }
    public int AttackPower { get; set; }
    public int Defense { get; set; }
    public int ExperienceReward { get; set; }

    // Constructor
    public Enemy(string name, int maxHP, int attackPower, int defense, int xpReward)
    {
        Name = name ?? "Unknown Enemy"; // Handle null name
        MaxHealthPoints = maxHP;
        HealthPoints = MaxHealthPoints;
        AttackPower = attackPower;
        Defense = defense;
        ExperienceReward = xpReward;
    }

    // Method to calculate damage inflicted by the enemy
    public int CalculateDamage(Player player)
    {
        // Simple damage calculation: attack power minus player's level as defense
        int damage = Math.Max(AttackPower - (player.Level * 2), 1);
        Console.WriteLine($"{Name} attacks for {damage} damage!");
        return damage;
    }

    // Method to update enemy's HP
    public void TakeDamage(int damage)
    {
        // Account for enemy's defense
        int actualDamage = Math.Max(damage - Defense, 1);
        HealthPoints = Math.Max(HealthPoints - actualDamage, 0);
        Console.WriteLine($"{Name} takes {actualDamage} damage. Current HP: {HealthPoints}/{MaxHealthPoints}");
        
        if (HealthPoints == 0)
        {
            Console.WriteLine($"{Name} has been defeated!");
        }
    }

    // Method to check if enemy is alive
    public bool IsAlive()
    {
        return HealthPoints > 0;
    }

    // Method to display enemy stats
    public void DisplayStats()
    {
        Console.WriteLine($"=== {Name} ===");
        Console.WriteLine($"HP: {HealthPoints}/{MaxHealthPoints}");
        Console.WriteLine($"Attack: {AttackPower}");
        Console.WriteLine($"Defense: {Defense}");
        Console.WriteLine($"XP Reward: {ExperienceReward}");
    }
}

// Question 3: Potion Class
public class Potion
{
    // Properties
    public string Name { get; set; }
    public int HealingPower { get; set; }
    public int ManaRestore { get; set; }
    public int Quantity { get; set; }
    public int Price { get; set; }

    // Constructor
    public Potion(string name, int healingPower, int manaRestore, int quantity, int price)
    {
        Name = name ?? "Unknown Potion"; // Handle null name
        HealingPower = healingPower;
        ManaRestore = manaRestore;
        Quantity = quantity;
        Price = price;
    }

    // Method to apply the potion to a player
    public bool Apply(Player player)
    {
        if (Quantity <= 0)
        {
            Console.WriteLine($"No {Name} left in inventory!");
            return false;
        }

        Quantity--;
        
        if (HealingPower > 0)
        {
            player.Heal(HealingPower);
        }
        
        if (ManaRestore > 0)
        {
            player.RestoreMana(ManaRestore);
        }
        
        Console.WriteLine($"Used {Name}. Remaining: {Quantity}");
        return true;
    }

    // Method to display potion info
    public void DisplayInfo()
    {
        Console.WriteLine($"=== {Name} ===");
        if (HealingPower > 0) Console.WriteLine($"Heals: {HealingPower} HP");
        if (ManaRestore > 0) Console.WriteLine($"Restores: {ManaRestore} MP");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Price: {Price} gold");
    }
}

// Question 4: Quest Class
public class Quest
{
    // Properties
    public string Name { get; set; }
    public string Description { get; set; }
    public string Objective { get; set; }
    public int ObjectiveCount { get; set; }
    public int CurrentCount { get; private set; }
    public int RewardGold { get; set; }
    public int RewardExperience { get; set; }
    public QuestStatus Status { get; private set; }
    public string RewardItem { get; set; }

    public enum QuestStatus
    {
        NotStarted,
        InProgress,
        Completed,
        RewardsClaimed
    }

    // Constructor
    public Quest(string name, string description, string objective, int objectiveCount, 
                 int rewardGold, int rewardExperience, string rewardItem = "")
    {
        Name = name ?? "Unknown Quest"; // Handle null name
        Description = description ?? string.Empty;
        Objective = objective ?? string.Empty;
        ObjectiveCount = objectiveCount;
        CurrentCount = 0;
        RewardGold = rewardGold;
        RewardExperience = rewardExperience;
        RewardItem = rewardItem ?? string.Empty;
        Status = QuestStatus.NotStarted;
    }

    // Method to start the quest
    public void StartQuest()
    {
        if (Status == QuestStatus.NotStarted)
        {
            Status = QuestStatus.InProgress;
            Console.WriteLine($"Quest started: {Name}");
            Console.WriteLine($"Objective: {Objective} ({CurrentCount}/{ObjectiveCount})");
        }
        else
        {
            Console.WriteLine($"Quest '{Name}' is already {Status}.");
        }
    }

    // Method to update quest progress
    public void UpdateProgress(int amount = 1)
    {
        if (Status == QuestStatus.InProgress)
        {
            CurrentCount = Math.Min(CurrentCount + amount, ObjectiveCount);
            Console.WriteLine($"Quest progress: {Objective} ({CurrentCount}/{ObjectiveCount})");
            
            if (CurrentCount >= ObjectiveCount)
            {
                CompleteQuest();
            }
        }
    }

    // Method to complete the quest
    private void CompleteQuest()
    {
        Status = QuestStatus.Completed;
        Console.WriteLine($"Quest completed: {Name}!");
        Console.WriteLine($"Rewards: {RewardGold} gold, {RewardExperience} XP");
        if (!string.IsNullOrEmpty(RewardItem))
        {
            Console.WriteLine($"Special reward: {RewardItem}");
        }
    }

    // Method to claim the reward
    public void ClaimReward(Player player)
    {
        if (Status == QuestStatus.Completed)
        {
            Status = QuestStatus.RewardsClaimed;
            player.GainExperience(RewardExperience);
            Console.WriteLine($"Claimed {RewardGold} gold and {RewardExperience} XP from '{Name}'");
        }
        else if (Status == QuestStatus.RewardsClaimed)
        {
            Console.WriteLine("Rewards already claimed for this quest.");
        }
        else
        {
            Console.WriteLine("Quest not completed yet. Cannot claim rewards.");
        }
    }

    // Method to display quest info
    public void DisplayInfo()
    {
        Console.WriteLine($"=== {Name} ===");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Status: {Status}");
        
        if (Status == QuestStatus.InProgress)
        {
            Console.WriteLine($"Progress: {CurrentCount}/{ObjectiveCount}");
        }
        
        Console.WriteLine($"Rewards: {RewardGold} gold, {RewardExperience} XP");
        if (!string.IsNullOrEmpty(RewardItem))
        {
            Console.WriteLine($"Special item: {RewardItem}");
        }
    }
}

// Question 5: Inventory Class
public class Inventory
{
    // Properties
    public int Capacity { get; set; }
    public List<Potion> Potions { get; private set; }
    public List<string> Items { get; private set; }
    public int Gold { get; set; }

    // Constructor
    public Inventory(int capacity)
    {
        Capacity = capacity;
        Potions = new List<Potion>();
        Items = new List<string>();
        Gold = 0;
    }

    // Method to add an item
    public bool AddItem(string itemName)
    {
        if (itemName == null) return false;
        
        if (Items.Count + Potions.Count < Capacity)
        {
            Items.Add(itemName);
            Console.WriteLine($"Added {itemName} to inventory.");
            return true;
        }
        else
        {
            Console.WriteLine("Inventory is full!");
            return false;
        }
    }

    // Method to add a potion
    public bool AddPotion(Potion potion, int quantity = 1)
    {
        if (potion == null) return false;
        
        // Check if we already have this potion type
        var existingPotion = Potions.Find(p => p.Name == potion.Name);
        
        if (existingPotion != null)
        {
            existingPotion.Quantity += quantity;
            Console.WriteLine($"Added {quantity} {potion.Name}(s). Total: {existingPotion.Quantity}");
            return true;
        }
        else if (Items.Count + Potions.Count < Capacity)
        {
            potion.Quantity = quantity;
            Potions.Add(potion);
            Console.WriteLine($"Added {potion.Name} to inventory.");
            return true;
        }
        else
        {
            Console.WriteLine("Inventory is full!");
            return false;
        }
    }

    // Method to remove an item
    public bool RemoveItem(string itemName)
    {
        if (itemName == null) return false;
        
        if (Items.Contains(itemName))
        {
            Items.Remove(itemName);
            Console.WriteLine($"Removed {itemName} from inventory.");
            return true;
        }
        else
        {
            Console.WriteLine($"{itemName} not found in inventory.");
            return false;
        }
    }

    // Method to use a potion
    public bool UsePotion(string potionName, Player player)
    {
        if (potionName == null || player == null) return false;
        
        var potion = Potions.Find(p => p.Name == potionName);
        
        if (potion != null)
        {
            bool used = potion.Apply(player);
            
            // Remove potion if quantity is 0
            if (potion.Quantity <= 0)
            {
                Potions.Remove(potion);
            }
            
            return used;
        }
        else
        {
            Console.WriteLine($"{potionName} not found in inventory.");
            return false;
        }
    }

    // Method to check if an item exists
    public bool HasItem(string itemName)
    {
        if (itemName == null) return false;
        return Items.Contains(itemName) || Potions.Exists(p => p.Name == itemName);
    }

    // Method to display inventory
    public void DisplayInventory()
    {
        Console.WriteLine("=== Inventory ===");
        Console.WriteLine($"Capacity: {Items.Count + Potions.Count}/{Capacity}");
        Console.WriteLine($"Gold: {Gold}");
        
        Console.WriteLine("\nItems:");
        if (Items.Count == 0)
        {
            Console.WriteLine("  (No items)");
        }
        else
        {
            foreach (var item in Items)
            {
                Console.WriteLine($"  - {item}");
            }
        }
        
        Console.WriteLine("\nPotions:");
        if (Potions.Count == 0)
        {
            Console.WriteLine("  (No potions)");
        }
        else
        {
            foreach (var potion in Potions)
            {
                Console.WriteLine($"  - {potion.Name}: {potion.Quantity}");
            }
        }
    }
}

// Question 6: Spell Class
public class Spell
{
    // Properties
    public string Name { get; set; }
    public int Damage { get; set; }
    public int HealAmount { get; set; }
    public int ManaCost { get; set; }
    public string Description { get; set; }
    public SpellType Type { get; set; }

    public enum SpellType
    {
        Damage,
        Healing,
        Buff,
        Debuff
    }

    // Constructor
    public Spell(string name, int damage, int healAmount, int manaCost, string description, SpellType type)
    {
        Name = name ?? "Unknown Spell"; // Handle null name
        Damage = damage;
        HealAmount = healAmount;
        ManaCost = manaCost;
        Description = description ?? string.Empty;
        Type = type;
    }

    // Method to cast the spell - FIXED: Using ConsumeMana instead of direct property access
    public bool Cast(Player caster, Player? target = null, Enemy? enemyTarget = null)
    {
        // Check if caster has enough mana
        if (caster == null)
        {
            Console.WriteLine("Caster cannot be null!");
            return false;
        }
        
        if (caster.ManaPoints < ManaCost)
        {
            Console.WriteLine($"Not enough mana to cast {Name}! Need {ManaCost} MP, have {caster.ManaPoints} MP.");
            return false;
        }

        // Consume mana using the player's method
        caster.ConsumeMana(ManaCost);
        Console.WriteLine($"{caster.Name} casts {Name}! (-{ManaCost} MP)");

        // Apply spell effects based on type
        switch (Type)
        {
            case SpellType.Damage:
                if (enemyTarget != null)
                {
                    enemyTarget.TakeDamage(Damage);
                    Console.WriteLine($"Dealt {Damage} damage to {enemyTarget.Name}!");
                }
                else if (target != null)
                {
                    target.TakeDamage(Damage);
                    Console.WriteLine($"Dealt {Damage} damage to {target.Name}!");
                }
                else
                {
                    Console.WriteLine($"No target for damage spell {Name}!");
                }
                break;
                
            case SpellType.Healing:
                if (target != null)
                {
                    target.Heal(HealAmount);
                }
                else
                {
                    caster.Heal(HealAmount); // Heal self if no target specified
                }
                break;
                
            case SpellType.Buff:
                Console.WriteLine($"{caster.Name} gains a buff from {Name}!");
                // Add buff logic here
                break;
                
            case SpellType.Debuff:
                if (enemyTarget != null)
                {
                    Console.WriteLine($"{enemyTarget.Name} is debuffed by {Name}!");
                    // Add debuff logic here
                }
                break;
        }

        return true;
    }

    // Method to display spell details
    public void DisplayDetails()
    {
        Console.WriteLine($"=== {Name} ===");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Description: {Description}");
        
        if (Damage > 0) Console.WriteLine($"Damage: {Damage}");
        if (HealAmount > 0) Console.WriteLine($"Healing: {HealAmount}");
        
        Console.WriteLine($"Mana Cost: {ManaCost}");
    }
}

// Example usage in Main method
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Game System Demo ===\n");
        
        // Create a player
        Player hero = new Player("Aragorn");
        hero.DisplayStats();
        Console.WriteLine();
        
        // Test player leveling
        hero.GainExperience(120);
        Console.WriteLine();
        hero.DisplayStats();
        Console.WriteLine();
        
        // Create an enemy
        Enemy goblin = new Enemy("Goblin Warrior", 50, 15, 5, 25);
        goblin.DisplayStats();
        Console.WriteLine();
        
        // Test combat
        int damage = goblin.CalculateDamage(hero);
        hero.TakeDamage(damage);
        Console.WriteLine();
        
        goblin.TakeDamage(30);
        Console.WriteLine();
        
        // Create and use potions
        Potion healthPotion = new Potion("Health Potion", 30, 0, 3, 50);
        healthPotion.DisplayInfo();
        Console.WriteLine();
        
        healthPotion.Apply(hero);
        Console.WriteLine();
        
        // Create a quest
        Quest slayQuest = new Quest(
            "Goblin Slayer", 
            "Clear the goblin infestation", 
            "Slay Goblins", 
            5, 
            100, 
            50,
            "Iron Sword"
        );
        
        slayQuest.StartQuest();
        slayQuest.UpdateProgress();
        slayQuest.UpdateProgress(2);
        slayQuest.DisplayInfo();
        Console.WriteLine();
        
        // Create inventory
        Inventory inventory = new Inventory(10);
        inventory.Gold = 500;
        inventory.AddItem("Old Map");
        inventory.AddPotion(healthPotion, 2);
        inventory.DisplayInventory();
        Console.WriteLine();
        
        // Create spells
        Spell fireball = new Spell(
            "Fireball", 
            25, 
            0, 
            15, 
            "Launches a ball of fire at the enemy", 
            Spell.SpellType.Damage
        );
        
        Spell heal = new Spell(
            "Heal", 
            0, 
            20, 
            10, 
            "Restores health to an ally", 
            Spell.SpellType.Healing
        );
        
        fireball.DisplayDetails();
        Console.WriteLine();
        
        // Test spell casting
        fireball.Cast(hero, enemyTarget: goblin);
        Console.WriteLine();
        
        hero.DisplayStats();
    }
}