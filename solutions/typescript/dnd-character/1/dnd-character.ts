import { randomInt } from "crypto";

export class DnDCharacter {

  strength: number;
  dexterity: number; 
  constitution: number;
  intelligence: number;
  wisdom: number;
  charisma: number;
  hitpoints: number;
  
  constructor() {
    this.strength = DnDCharacter.generateAbilityScore();
    this.dexterity = DnDCharacter.generateAbilityScore();
    this.constitution = DnDCharacter.generateAbilityScore();
    this.intelligence = DnDCharacter.generateAbilityScore();
    this.wisdom = DnDCharacter.generateAbilityScore();
    this.charisma = DnDCharacter.generateAbilityScore();

    this.hitpoints = 10 + DnDCharacter.getModifierFor(this.constitution);
  }

  public static generateAbilityScore(): number {
    var rolls: number[] = [];
    
    for (let i = 0; i < 4; i++) {
      rolls[i] = randomInt(1,7);
    }

    var min = Math.min.apply(null, rolls);
    rolls = rolls.filter((e) => {return e != min});

    return rolls.reduce((a, b) => a + b, 0);
  }

  public static getModifierFor(abilityValue: number): number {
    return Math.floor((abilityValue - 10) / 2);
  }
}
