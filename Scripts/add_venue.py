import json
import os

# Save generated data in the Data folder
BASE_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DATA_DIR = os.path.join(BASE_DIR, "Data")
FILE_PATH = os.path.join(DATA_DIR, "venues.json")

# Sample venue and package data
venues = [
    {
        "name": "Royal Pearl Banquet",
        "capacity": 500,
        "packages": [{
            "name": "Royal Package",
            "other-facilities": ["Parking", "Air Conditioning"],
            "hall": {"cost": 350000, "facilities": ["Stage", "Lighting"]},
            "catering": {"cost": 2200, "facilities": ["Buffet", "Desserts"]},
            "decor": {"cost": 85000, "facilities": ["Floral Decor"]},
            "music": {"cost": 35000, "facilities": ["DJ"]}
        }]
    },
    {
        "name": "The Grand Marquee",
        "capacity": 800,
        "packages": [{
            "name": "Grand Package",
            "other-facilities": ["Parking", "Generator"],
            "hall": {"cost": 500000, "facilities": ["Large Stage"]},
            "catering": {"cost": 2800, "facilities": ["Buffet", "Desserts"]},
            "decor": {"cost": 130000, "facilities": ["Luxury Decor"]},
            "music": {"cost": 50000, "facilities": ["Live Music"]}
        }]
    },
    {
        "name": "Pearl Garden Banquet",
        "capacity": 300,
        "packages": [{
            "name": "Garden Package",
            "other-facilities": ["Parking", "Garden"],
            "hall": {"cost": 220000, "facilities": ["Indoor Hall"]},
            "catering": {"cost": 1600, "facilities": ["Buffet"]},
            "decor": {"cost": 55000, "facilities": ["Garden Decor"]},
            "music": {"cost": 20000, "facilities": ["Sound System"]}
        }]
    },
    {
        "name": "Crystal Palace Events",
        "capacity": 600,
        "packages": [{
            "name": "Crystal Package",
            "other-facilities": ["Parking", "Air Conditioning"],
            "hall": {"cost": 420000, "facilities": ["Stage", "Lighting"]},
            "catering": {"cost": 2500, "facilities": ["Buffet", "Drinks"]},
            "decor": {"cost": 110000, "facilities": ["Premium Decor"]},
            "music": {"cost": 40000, "facilities": ["DJ"]}
        }]
    },
    {
        "name": "Rosewood Community Hall",
        "capacity": 200,
        "packages": [{
            "name": "Rosewood Package",
            "other-facilities": ["Parking"],
            "hall": {"cost": 120000, "facilities": ["Indoor Hall"]},
            "catering": {"cost": 1200, "facilities": ["Basic Buffet"]},
            "decor": {"cost": 30000, "facilities": ["Simple Decor"]},
            "music": {"cost": 12000, "facilities": ["Sound System"]}
        }]
    }
]

# Create Data folder if it doesn't exist
os.makedirs(DATA_DIR, exist_ok=True)

# Generate JSON file
with open(FILE_PATH, "w", encoding="utf-8") as file:
    json.dump(venues, file, indent=4)

print("Sample venue data generated successfully!")
print(f"Number of venues: {len(venues)}")
print(f"Saved to: {FILE_PATH}")