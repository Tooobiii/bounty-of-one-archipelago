from rule_builder.rules import Has


boo_data = {
    ### GENERAL ###
    "characters": [
        "Serra",
        "Nigel",
        "Ollin",
        "Natoko",
        "Roger",
        "R0b3rt",
        "Madlyn",
        "Jody",
        "Ernesto",
        "Sisyphus",
        "Richard",
        "Mitchell"
    ],
    "sheriffs": [
        "Simple Tom",
        "Rex, Cupcake and Brutus",
        "Ruthless Ruth",
        "Crazy Denzel",
        "Undertaker"
    ],
    "deputies": {
        "Green Shadow": 0,
        "Sasuto": 0,
        "Georges": 0,
        "Peperino": 0,
        "Owlface": 0,
        "Red": 0,
        "Sergeant Kurg": 1,
        "Pickhead": 1,
        "Ol Jerry": 1,
        "Gremlin": 1,
        "Dr. Weird": 1,
        "Grambo": 1,
        "Dracubra": 2,
        "Skarbat": 2,
        "Sssash": 2,
        "Overlord Kateesh": 2,
        "Smith": 2,
        "Wesson": 2,
        "Shiny Steve": 0,
        "Diabo": 0,
        "Mike B.": 1,
        "Darth Mole": 1,
    },
    ### LOCATIONS
    "locations_per_character": {
        "Level": ["5", "15", "25", "35"],
        "Bounty": ["$5.000", "$10.000", "$25.000", "$40.000", "$50.000"]
    },
    "locations_per_infamy": [
        "Upgrade",
        "Object"
    ],
    "shop": [
        None
    ],
    "achievements": [
        None
    ],
    ### ITEMS ###
    "unlocks": [
        "characters",
        "sheriffs",
    ],
    "progressive": {
        "Upgrade Rarity": 5,
        "Object Rarity": 4,
        "Shop": 2,
    },
    "objects": [
        "Bronze Loaded Die",
        "Emergency Kit",
        "Ninja Headband",
        "Parting Gift",
        "Silver Loaded Die",
        "Adrenaline",
        "Dirty Nigel",
        "Hawk Eye",
        "Lucky Strike",
        "Mezcal Defiance",
        "Mezcal Mantle",
        "Nitro Suit",
        "Reckless Rush",
        "Soothing Escape",
        "Steam Boots",
        "Magic Shroom",
        "After Image",
        "Drinks on the House",
        "Fanged Arrows",
        "Guidance System",
        "Runing on Fumes",
        "Seismic Dance",
        "Spread Shot",
        "Surprise Attack",
        "Taunt",
        "True Survivor",
        "Binary System",
        "Bloodlust Idol",
        "Bloody Rage",
        "Mezcal Grenade",
        "Espresso Frenzy",
        "Godly Die",
        "Inner Strength",
        "Knife Volley",
        "Last Pull",
        "Machine Learning",
        "Panic Attack",
        "Relentless Momentum",
        "Tumbleweed",
        "Backroll Boulder",
        "Spore Mine",
        "Gemini Cricket",
        "Counterfeit Gold Nugget",
        "Fan of Knives",
        "Fickle Bullets",
        "Sharing is Caring",
        "Swift Bullets"
    ],
    "objects_unlocked_from_start": [
        "Tesla Field",
        "Valiant Heart",
        "Warning Shots",
        "180 No Scope",
        "Bowgun",
        "Gluttony",
        "Hero Landing",
        "Intimidating Reward",
        "Little Friend",
        "Magnetized Horseshoe",
        "Nitro Crit",
        "Onion",
        "Plot Armor",
        "Bullet Storm",
        "Faithfull",
        "Shockwave",
        "Far Sight",
        "Tequila Bottle",
        "Three is the Magic Number",
        "Stage Fright",
        "Big Bertha",
        "Chakra",
        "Corkscrew Bullet",
        "Guided Shots",
        "Pong",
        "Proud Magnet",
        "Spring-Bullets",
        "Thunder Dance",
        "Ethereal Flame",
        "Lucky Belt",
        "Frozen Bouncy Ball",
        "Jackhammer Charges",
        "Bullet Spear",
        "Reckless Abandon",
        "Sisyphus Growth",
        "Lucky Star",
        "Pistorang"
    ],
    "objects_characters": [
        "Golden Loaded Die",
        "Mighty Mezcal Staff",
        "Sheriffken",
        "Dark Revenge",
        "Steamtech Turret",
        "Dancing Daggers",
        "Scrap Gun",
        "Bug Net Gun",
        "Terracotta Cannon",
        "Fungal Blaster"
    ],
    "permanent": [
        "Damage Up",
        "Attack Speed Up",
        "+1 Dash",
        "Health Up",
        "Speed Up",
        "Cooldown Reduction",
        "Area Effect",
        "Crit Chance Up",
        "Crit Damage Up",
        "+1 Bounce",
        "+1 Pierce",
        "Additional Upgrade Choice",
        "Upgrade Die",
        "Object Die",
    ],
    "filler": [
        "Damage Up",
        "Attack Speed Up",
        "+1 Dash",
        "Health Up",
        "Speed Up",
        "Cooldown Reduction",
        "Area Effect Up",
        "Crit Chance Up",
        "Crit Damage Up",
        "+1 Bounce",
        "+1 Pierce",
        "Upgrade Die",
        "Object Die",
        #"20 Gold Nuggets",
        #"Level Up",
        #"Health Refill",
        #"Collect all Coins",
        #"Kill all Enemies"
    ],
    "traps": [
        "Damage Trap",
        "Freezing Trap",
        "Pacifist Trap",
        "Dash Trap"
    ],
}

class Rules:
    def __init__(self):
        self.tom = Has("Sheriff Simple Tom Unlock")
        self.rex = Has("Sheriff Rex, Cupcake and Brutus Unlock")
        self.ruth = Has("Sheriff Ruthless Ruth Unlock") & (self.tom | self.rex)
        self.denzel = Has("Sheriff Crazy Denzel Unlock") & (self.tom | self.rex)
        self.undertaker = Has("Sheriff Undertaker Unlock") & (self.ruth | self.denzel)

        self.phase_one = self.tom | self.rex
        self.phase_two = self.phase_one & (self.ruth | self.denzel)

    def sheriff_rules(self):
        return {
            "Simple Tom": self.tom,
            "Rex, Cupcake and Brutus": self.rex,
            "Ruthless Ruth": self.ruth,
            "Crazy Denzel": self.denzel,
            "Undertaker": self.undertaker,
        }

    def deputy_rules(self):
        return {
            deputy: self.phase_rules().get(phase)
            for deputy, phase in boo_data["deputies"].items()
        }

    def phase_rules(self):
        return {
            0: None,
            1: self.phase_one,
            2: self.phase_two,
        }

    def character_rules(self, character):
        return Has(f"Character {character} Unlock")

    def level_rules(self):
        return {
            "5": None,
            "15": None,
            "25": self.phase_one,
            "35": self.phase_two,
        }

    # TODO Refine
    def bounty_rules(self):
        return {
            "$5.000": None,
            "$10.000": self.phase_one | Has("Progressive Infamy", 3),
            "$25.000": (self.phase_one & Has("Progressive Infamy", 3)) | self.phase_two,
            "$40.000": self.phase_two,
            "$50.000": self.phase_two & (self.undertaker | Has("Progressive Infamy", 3)),
        }