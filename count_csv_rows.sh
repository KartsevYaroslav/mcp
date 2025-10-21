#!/bin/bash

# Script to count rows in master_plan.csv
# Usage: ./count_csv_rows.sh

CSV_FILE="Data/master_plan.csv"

# Check if the CSV file exists
if [ ! -f "$CSV_FILE" ]; then
    echo "Error: CSV file '$CSV_FILE' not found!"
    exit 1
fi

# Count total rows (including header)
total_rows=$(wc -l < "$CSV_FILE")

# Count data rows (excluding header)
data_rows=$((total_rows - 1))

echo "CSV File: $CSV_FILE"
echo "Total rows (including header): $total_rows"
echo "Data rows (excluding header): $data_rows"

# Optional: Show first few lines for verification
echo ""
echo "First 3 lines of the file:"
head -n 3 "$CSV_FILE"