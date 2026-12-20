import json
import os

FILE_NAME = os.path.join(
    os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
    "Data",
    "venues.json"
)


def get_facilities(category):
    print(f"\nEnter {category} facilities (type 'done' when finished):")

    facilities = []

    while True:
        facility = input("> ")

        if facility.lower() == "done":
            break

        if facility.strip():
            facilities.append(facility.strip())

    return facilities


def get_package_details():
    print("\n--- Package Details ---")

    package = {
        "name": input("Package name: "),
        "other-facilities": get_facilities("other"),
        "hall": {
            "cost": float(input("\nHall cost: ")),
            "facilities": get_facilities("hall")
        },
        "catering": {
            "cost": float(input("\nCatering cost per guest: ")),
            "facilities": get_facilities("catering")
        },
        "decor": {
            "cost": float(input("\nDecor cost: ")),
            "facilities": get_facilities("decor")
        },
        "music": {
            "cost": float(input("\nMusic cost: ")),
            "facilities": get_facilities("music")
        }
    }

    return package


def add_venue():
    print("\n========== ADD NEW VENUE ==========")

    venue = {
        "name": input("Venue name: "),
        "capacity": int(input("Guest capacity: ")),
        "packages": []
    }

    package = get_package_details()
    venue["packages"].append(package)

    # Load existing venue data
    if os.path.exists(FILE_NAME):
        with open(FILE_NAME, "r") as file:
            venues = json.load(file)
    else:
        venues = []

    # Add new venue
    venues.append(venue)

    # Save updated data
    with open(FILE_NAME, "w") as file:
        json.dump(venues, file, indent=4)

    print("\nVenue successfully added to venue.json!")


add_venue()
