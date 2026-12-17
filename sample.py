import requests
import time
import random

url = "http://localhost:5118/SmartSupportAPI/tickets"

mock_complaints = [
    "The payment checkout button is completely unresponsive on Safari.",
    "Unbelievably fast delivery! Item arrived in pristine condition, thank you.",
    "The data synchronization failed midway and I lost my entire tracking history.",
    "Terrible customer service, nobody replied to my billing dispute for 5 days.",
    "The new UI update looks amazing, clean and very snappy to navigate."
]

emails = ["userA@tcs.com", "userB@gmail.com", "clientC@outlook.com"]

print("🚀 Simulating ticket traffic...")
for i in range(10):
    payload = {
        "customerEmail": random.choice(emails),
        "description": random.choice(mock_complaints)
    }
    response = requests.post(url, json=payload)
    print(f"Logged Ticket {i+1}: Status Code {response.status_code}")
    time.sleep(0.5) # Slight delay