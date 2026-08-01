import json
import csv
from datetime import datetime

csv_path = '/Users/goldenfung/Documents/Research/Participant_P000/Session_20260409_171419/trials.csv'
jsonl_path = '/Users/goldenfung/Documents/Research/Participant_P000/Session_20260409_171419/trials.jsonl'

def parse_iso(ts):
    if not ts: return None
    # Remove trailing Z and part of microseconds if needed, handle formats
    return ts.replace('Z', '')

print("Analyzing alignment between CSV and JSONL...")

with open(csv_path, 'r', encoding='utf-8-sig') as f_csv, open(jsonl_path, 'r', encoding='utf-8-sig') as f_jsonl:
    reader = csv.DictReader(f_csv)
    # print(f"CSV Keys: {reader.fieldnames}")
    csv_data = {int(row['TrialID']): row for row in reader if row['TrialID']}
    
    jsonl_data = {}
    for line in f_jsonl:
        data = json.loads(line)
        jsonl_data[data['TrialID']] = data

mismatches = []
all_trials = sorted(list(csv_data.keys()))

for tid in all_trials:
    c = csv_data[tid]
    j = jsonl_data.get(tid)
    
    if not j:
        mismatches.append(f"Trial {tid}: Missing in JSONL")
        continue
    
    # Check start timestamp
    if parse_iso(c['Timestamp_Start']) != parse_iso(j['Timestamp_Start_UtcIso']):
        mismatches.append(f"Trial {tid}: Start timestamp mismatch. CSV: {c['Timestamp_Start']}, JSONL: {j['Timestamp_Start_UtcIso']}")

    # Check click timestamp vs Attempt 1
    if j['Attempts']:
        first_attempt_ts = j['Attempts'][0]['Timestamp_UtcIso']
        if parse_iso(c['Timestamp_Click']) != parse_iso(first_attempt_ts):
            mismatches.append(f"Trial {tid}: Click timestamp mismatch. CSV records {c['Timestamp_Click']}, but JSONL Attempt 1 is {first_attempt_ts}")
            
        # Check outcome alignment
        # JSONL Outcome 1 = HitRealTarget, 2 = HitFakeTarget, 0 = Miss?
        # Let's verify this mapping
        j_last_outcome = j['Attempts'][-1]['Outcome']
        j_last_outcome_str = "Miss" if j_last_outcome == 0 else ("HitRealTarget" if j_last_outcome == 1 else "HitFakeTarget")
        
        # Note: If JSONL shows success=true, the outcome recorded in CSV is usually the successful one.
        if c['Response_Outcome'] != j_last_outcome_str:
            # Maybe it's not the last attempt? Let's check if ANY attempt matches
            outcomes = [("Miss" if a['Outcome'] == 0 else ("HitRealTarget" if a['Outcome'] == 1 else "HitFakeTarget")) for a in j['Attempts']]
            if c['Response_Outcome'] not in outcomes:
                 mismatches.append(f"Trial {tid}: Outcome mismatch. CSV: {c['Response_Outcome']}, JSONL Attempts: {outcomes}")

print(f"Total Trials: {len(all_trials)}")
if not mismatches:
    print("Basic alignment (Start TS and first attempt TS) is correct across all trials.")
else:
    print(f"Found {len(mismatches)} discrepancies:")
    for m in mismatches[:10]:
        print(f"  - {m}")
    if len(mismatches) > 10:
        print(f"  ... and {len(mismatches)-10} more.")

# Check for the multi-attempt scenario logic
print("\nChecking multi-attempt logic:")
multi_attempt_trials = [tid for tid, j in jsonl_data.items() if len(j['Attempts']) > 1]
print(f"Trials with multiple attempts: {len(multi_attempt_trials)}")

for tid in multi_attempt_trials[:5]:
    c = csv_data[tid]
    j = jsonl_data[tid]
    print(f"\nTrial {tid}:")
    print(f"  CSV Click TS: {c['Timestamp_Click']} (Outcome: {c['Response_Outcome']})")
    for i, a in enumerate(j['Attempts']):
        a_outcome = "Miss" if a['Outcome'] == 0 else ("HitRealTarget" if a['Outcome'] == 1 else "HitFakeTarget")
        print(f"  JSONL Attempt {i+1} TS: {a['Timestamp_UtcIso']} (Outcome: {a_outcome})")
