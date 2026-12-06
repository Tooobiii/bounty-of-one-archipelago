from BaseClasses import Location

from . import items


class BountyOfOneLocation(Location):
    game = "Bounty of One"

class LocationBuilder:
    def __init__(self, data):
        self.next_id = 0
        self.data = data
        self.location_name_to_id = {}

    # Create all possible locations
    def create_location_list(self):
        self.add_sheriff_locations()
        self.add_deputy_locations()
        self.add_character_locations()
        self.add_infamy_locations()
        self.add_achievement_locations()
        self.add_shop_locations()
        return self.location_name_to_id

    # Helper function to add a location to the location list
    def add_location(self, name):
        self.location_name_to_id[name] = self.next_id
        self.next_id += 1

    def add_sheriff_locations(self):
        self.next_id = 910000
        for sheriff in self.data["sheriffs"]:
            for character in self.data["characters"]:
                location_name = f"{character} - Sheriff {sheriff}"
                self.add_location(location_name)

    def add_deputy_locations(self):
        self.next_id = 920000
        for deputy, _ in self.data["deputies"].items():
            location_name = f"Deputy {deputy} Kill"
            self.add_location(location_name)

    def add_character_locations(self):
        self.next_id = 930000
        for character in self.data["characters"]:
            for loc_type, value_list in self.data["locations_per_character"].items():
                for value in value_list:
                    location_name = f"{character} - {loc_type} {value}"
                    self.add_location(location_name)

    def add_infamy_locations(self):
        self.next_id = 940000
        for loc_type in self.data["locations_per_infamy"]:
            for infamy in range(11):
                for count in range(1, 21):
                    location_name = f"Infamy {infamy} - {loc_type} #{count}"
                    self.add_location(location_name)

    def add_achievement_locations(self):
        pass

    def add_shop_locations(self):
        pass



class LocationCreator:
    def __init__(self, world, data):
        self.world = world
        self.data = data

    def create_all_locations(self):
        self.create_locations()
        self.create_completion()

    # Helper function to add a location to the world
    def add_location(self, region, name):
        location_with_id = self.get_location_name_with_id(name)
        region.add_locations(location_with_id, BountyOfOneLocation)

    # Helper function to add a rule to a location
    def add_rule(self, location, rules, identifier=""):
        for key, rule in rules.items():
            if f"{identifier}{key}" in location.name:
                if rule is not None:
                    self.world.set_rule(location, rule)
                break

    # Create actual locations in the world
    def create_locations(self):
        self.create_global_locations()
        self.create_character_locations()
        self.create_infamy_locations()

    def create_global_locations(self):
        region = self.world.get_region("Menu")
        for deputy in self.data["deputies"]:
            self.add_location(region, f"Deputy {deputy} Kill")

    def create_character_locations(self):
        for character in self.world.character_pool:
            region = self.world.get_region(f"Character {character}")

            for sheriff in self.data["sheriffs"]:
                self.add_location(region, f"{character} - Sheriff {sheriff}")
            for level in self.data["locations_per_character"]["Level"]:
                self.add_location(region, f"{character} - Level {level}")
            for bounty in self.data["locations_per_character"]["Bounty"]:
                self.add_location(region, f"{character} - Bounty {bounty}")

    def create_infamy_locations(self):
        for infamy in range(self.world.options.max_infamy_level + 1):
            region = self.world.get_region(f"Infamy {infamy}")

            for upgrade_n in range(1, self.world.options.upgrades_per_infamy + 1):
                self.add_location(region, f"Infamy {infamy} - Upgrade #{upgrade_n}")
            for object_n in range(1, self.world.options.objects_per_infamy + 1):
                self.add_location(region, f"Infamy {infamy} - Object #{object_n}")

    def set_location_rules(self):
        if not self.world.options.sheriff_unlocks:
            return

        for location in self.world.multiworld.get_locations(self.world.player):
            if "Deputy" in location.name:
                self.add_rule(location, self.world.rules.deputy_rules())
            elif "Sheriff" in location.name:
                self.add_rule(location, self.world.rules.sheriff_rules())
            elif "Level" in location.name:
                self.add_rule(location, self.world.rules.level_rules(), identifier="Level ")
            elif "Bounty" in location.name:
                self.add_rule(location, self.world.rules.bounty_rules())

    def create_completion(self):
        infamy_goal = self.world.options.required_infamy_level
        for region in self.world.multiworld.get_regions(self.world.player):
            if f"Infamy {infamy_goal}" in region.name:
                for character in self.world.character_pool:
                    event_name = f"Victory {character}"
                    region.add_event(
                        event_name, "Victory", location_type=BountyOfOneLocation,
                        item_type=items.BountyOfOneItem
                    )
                    event = self.world.get_location(event_name)
                    rule = self.world.rules.character_rules(character)
                    if self.world.options.sheriff_unlocks:
                        rule &= self.world.rules.undertaker

                    self.world.set_rule(event, rule)

    def get_location_names_with_ids(self, location_names):
        return {location_name: self.world.location_name_to_id[location_name] for location_name in location_names}

    def get_location_name_with_id(self, location_name):
        return {location_name: self.world.location_name_to_id[location_name]}